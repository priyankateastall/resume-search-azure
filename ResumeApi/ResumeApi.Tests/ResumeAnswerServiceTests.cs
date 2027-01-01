using System;
using System.Collections.Generic;
using System.Text;
using ResumeApi.Models;
using ResumeApi.Services;

namespace ResumeApi.Tests
{
    [TestFixture]
    public class ResumeAnswerServiceTests
    {
        [Test]
        public async Task NoMatches_ReturnsNoResultsMessage_AndDoesNotCallModel()
        {
            var generator = new FakeAnswerGenerator();
            var service = new ResumeAnswerService(
                new FakeCandidateSearchService(), new FakeResumeStorage(), generator, new FakeQueryExpander());

            var response = await service.ResumeAnswerAsync("Does anyone know Kafka?");

            Assert.That(response.Answer, Is.EqualTo("No matching resumes were found for that question."));
            Assert.That(response.Sources, Is.Empty);
            Assert.That(generator.CallCount, Is.EqualTo(0));
        }
        [Test]
        public async Task Matches_ReturnsModelAnswer_AndCandidateName()
        {
            var search = new FakeCandidateSearchService
            {
                Results = new List<Candidate> { new Candidate { Id = "k1", CandidateName = "Omkar" } }
            };
            var storage = new FakeResumeStorage();
            storage.Texts["k1"] = "Name: Omkar\nSkills: Azure Service Bus";
            var generator = new FakeAnswerGenerator { Reply = "Omkar has worked with Azure Service Bus." };
            var service = new ResumeAnswerService(search, storage, generator, new FakeQueryExpander());

            var response = await service.ResumeAnswerAsync("Who has used message queues?");

            Assert.That(response.Answer, Is.EqualTo("Omkar has worked with Azure Service Bus."));
            Assert.That(response.Sources, Is.EqualTo(new[] { "Omkar" }));
            Assert.That(generator.CallCount, Is.EqualTo(1));
        }
        [Test]
        public async Task DuplicateRecords_ListSourceNameOnce()
        {
            var search = new FakeCandidateSearchService
            {
                Results = new List<Candidate>
            {
                new Candidate { Id = "k1", CandidateName = "Amaira" },
                new Candidate { Id = "k2", CandidateName = "Amaira" }
            }
            };
            var storage = new FakeResumeStorage();
            storage.Texts["k1"] = "Name: Amaira\nSkills: Painting";
            storage.Texts["k2"] = "Name: Amaira\nSkills: Painting";
            var service = new ResumeAnswerService(search, storage, new FakeAnswerGenerator(), new FakeQueryExpander());

            var response = await service.ResumeAnswerAsync("Who paints?");

            Assert.That(response.Sources, Is.EqualTo(new[] { "Amaira" }));
        }
    }
}
