using System.Text;
using OpenAI.Chat;
using ResumeApi.Models;
namespace ResumeApi.Services
{
    public class AzureOpenAIAnswerGenerator : IAnswerGenerator
    {
        private const string Instructions =
        "You answer recruiter questions using ONLY the resume excerpts provided. " +
        "Name each candidate you rely on. If the excerpts do not answer the question, " +
        "say you cannot tell from the resumes. Never invent names, skills or experience.";

        private readonly ChatClient _chatClient;
        public AzureOpenAIAnswerGenerator(ChatClient chatClient)
        {
            _chatClient = chatClient;
        }

        public async Task<string> GenerateAnswerAsync(string question, IReadOnlyList<ResumeExcerpt> excerpts, CancellationToken cancellationToken = default)
        {
            var resumes = new StringBuilder();
            foreach(var excerpt in excerpts)
            {
                resumes.AppendLine($"---candidate: {excerpt.CandidateName} (id: {excerpt.Id})---");
                resumes.AppendLine(excerpt.Text);
                resumes.AppendLine();
            }

            var messages = new List<ChatMessage>
            {
                new SystemChatMessage(Instructions),
                new UserChatMessage($"questions{question} \n\n Resumes{resumes}")
            };

            var completion = await _chatClient.CompleteChatAsync(messages, cancellationToken: cancellationToken);
            return completion.Value.Content[0].Text;

        }
    }
}
