using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ResumeApi.Services;

namespace ResumeApi.Controllers
{
    [Route("search")]
    [ApiController]
    public class SearchController : ControllerBase
    {
        private readonly ICandidateSearchService _candidateSearchService;
        public SearchController(ICandidateSearchService candidateSearchService)
        {
            _candidateSearchService = candidateSearchService;
        }
        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] string q, [FromQuery] int top = 10, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(q))
            {
                return BadRequest("Query parameter 'q' is required.");
            }

            top = Math.Clamp(top, 1, 50);

            var candidates = await _candidateSearchService.SearchAsync(q, top, cancellationToken);
            return Ok(candidates);
        }
    }
}
