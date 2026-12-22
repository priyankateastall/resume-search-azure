using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ResumeApi.Models;
using ResumeApi.Services;

namespace ResumeApi.Controllers
{
    //[Route("api/[controller]")]
    [Route("resumes")]
    [ApiController]
    public class ResumesController : ControllerBase
    {
        private readonly IResumeStorage _resumeStorage;
        private readonly ICandidateRepository _candidateRepository;

        public ResumesController(IResumeStorage resumeStorage, ICandidateRepository candidateRepository)
        {
            _resumeStorage = resumeStorage;
            _candidateRepository = candidateRepository;
        }

        [HttpPost]
        public async Task<IActionResult> upload(IFormFile formFile, [FromForm] string candidateName, [FromForm] string skills, CancellationToken cancellationToken)
        {
            using var stream = formFile.OpenReadStream();
            var key = await _resumeStorage.SaveAsync(stream, formFile.FileName, formFile.ContentType, cancellationToken);

            var candidate = new Candidate
            {
                Id = key,
                CandidateName = candidateName,
                FileName = formFile.FileName,
                ContentType = formFile.ContentType,                
                Skills = skills.Split(',',StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList(),
                UploadedAt = DateTime.UtcNow
            };
            System.Diagnostics.Debug.WriteLine(Newtonsoft.Json.JsonConvert.SerializeObject(candidate));
            await _candidateRepository.CreatAsync(candidate, cancellationToken);
            return Ok(new { key });

        }
        [HttpGet("{key}")]
        public async Task<IActionResult> Get(string key, CancellationToken cancellationToken)
        {

            var resume = await _resumeStorage.GetAsync(key, cancellationToken);

            if (resume is null)
            {
                return NotFound();
            }
            return File(resume.Content, resume.ContentType, resume.FileName);
        }
    }
}
