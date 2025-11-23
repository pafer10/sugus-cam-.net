using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SugusCam.Api.Commands.UploadFrame;
using SugusCam.Api.Queries.GetLatestFrame;

namespace SugusCam.Api.Controllers
{
    [Route("frames")]
    [ApiController]
    public class SugusCamController : ControllerBase
    {
        private readonly UploadFrameCommandHandler _command = new();
        private readonly GetLatestQueryHandler _query = new();

        [HttpPost]
        public async Task<IActionResult> UploadFrame()
        {
            using var ms = new MemoryStream();
            await Request.Body.CopyToAsync(ms);
            var bytes = ms.ToArray();

            _command.Handle(new UploadFrameCommand(bytes));

            return Ok();
        }

        [HttpGet("latest")]
        public IActionResult GetLatestFrame()
        {
            var frame = _query.Handle(new GetLatestFrameQuery());
            if (frame == null)
            {
                return NotFound();
            }
            return File(frame, "image/jpeg");
        }
    }
}
