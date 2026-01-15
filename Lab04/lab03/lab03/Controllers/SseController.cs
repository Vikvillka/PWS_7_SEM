using lab03.Services;
using Microsoft.AspNetCore.Mvc;

namespace lab03.Controllers
{
    [ApiController]
    [Route("events")]
    public class SseController : ControllerBase
    {
        private readonly ISseService _sseService;

        public SseController(ISseService sseService)
        {
            _sseService = sseService;
        }

        [HttpGet]
        public async Task Get()
        {
            Response.Headers.Append("Content-Type", "text/event-stream");
            Response.Headers.Append("Connection", "keep-alive");

            var reader = _sseService.Subscribe();

            try
            {
                await foreach (var message in reader.ReadAllAsync())
                {
                    if (HttpContext.RequestAborted.IsCancellationRequested)
                        break;

                    await Response.WriteAsync($"event: {message.Event}\n");
                    await Response.WriteAsync($"data: {message.Data}\n\n");
                    await Response.Body.FlushAsync();
                }
            }
            finally
            {
                _sseService.Unsubscribe(reader);
            }
        }
    }
}