using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ResumeApi.Services;

namespace ResumeApi.Controllers
{
    [Route("candidates")]
    [ApiController]
    public class CandidatesController : ControllerBase
    {
        private readonly ICandidateRepository _candidateRepository;
        public CandidatesController(ICandidateRepository candidateRepository)
        {
            _candidateRepository = candidateRepository;
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id, CancellationToken cancellationToken)
        {
            var candidate = await _candidateRepository.GetIdByAsync(id, cancellationToken);

            if (candidate is null)
            {
                return NotFound();
            }
            return Ok(candidate);
        }
        [HttpGet]
        public async Task<IActionResult> GetSkills( [FromQuery] string skill, CancellationToken cancellationToken)
        {
            if(string.IsNullOrWhiteSpace(skill))
            {
                return BadRequest("Query parameter 'skill' is required.");
            }

            var candidate = await _candidateRepository.GetSkillsByAsync(skill, cancellationToken);

            if (candidate is null)
            {
                return NotFound();
            }
            return Ok(candidate);
        }
    }
}
