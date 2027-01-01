using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ResumeApi.Models;
using ResumeApi.Services;

namespace ResumeApi.Controllers
{
    [Route("ask")]
    [ApiController]
    public class AskController : ControllerBase
    {
        private readonly IResumeAnswerService _answers;

        public AskController(IResumeAnswerService answers)
        {
            _answers = answers;
        }

        [HttpPost]
        public async Task<IActionResult> Ask([FromBody] AskRequest request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Question))
            {
                return BadRequest("Question is required.");
            }

            var response = await _answers.ResumeAnswerAsync(request.Question, cancellationToken);
            return Ok(response);
        }
    }
}
