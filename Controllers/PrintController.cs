using System;
using System.IO;
using System.Net.NetworkInformation;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
//using Newtonsoft.Json.Linq;

using PrintPDF.Services;
using PrintPDF.Models.DTO;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PrintPDF.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PrintController : ControllerBase
    {
        private readonly PrintService _printService;
        private readonly PrintJobTracker _tracker;
        private readonly ILogger<PrintController> _logger;

        public PrintController(PrintService printService, PrintJobTracker tracker, ILogger<PrintController> logger)
        {
            _printService = printService;
            _tracker = tracker;
            _logger = logger;
        }

        // GET: api/<ValuesController>
        [HttpPost("start")]
        public async Task<IActionResult> StartPrintJob([FromBody] PrintJobPayload payload)
        {             
            try
            {
                List<string> orderTypes = payload.OrderTypes;
                string userName = payload.UserName;
                                                                
                if (orderTypes == null || orderTypes.Count == 0)
                {
                    return BadRequest(new { message = "No print options provided." }); // Return proper JSON for BadRequest
                }

                string jobId = Guid.NewGuid().ToString();
                JobParemeters jobParams = new JobParemeters()
                {
                    JobId = jobId,
                    OrderTypes = orderTypes,
                    UserName = userName
                };                
                
                _tracker.AddJob(jobId, "Queued");
                _= Task.Run(() => _printService.StartPrintJobAsync(jobParams));

                return Ok(new { jobId, statusUrl = $"/api/print/status/{jobId}", progressUrl = $"/api/print/progress/{jobId}" });
            }
            catch (Exception ex)
            {
                // Log the exception in the server-side logs                
                _logger.LogError($"Error occurred: {ex.Message}");
                // Return a proper JSON response for the error
                return StatusCode(500, new { message = "Internal Server Error", detail = ex.Message });
            }
            
        }

        [HttpGet("status/{jobId}")]
        public IActionResult GetPrintStatus(string jobId)
        {
            string status = _tracker.GetJobStatus(jobId);
            return Ok(new { jobId, status });
        }

        [HttpGet("progress/{jobId}")]
        public async Task GetPrintProgress(string jobId)
        {
            // Set headers for SSE
            Response.ContentType = "text/event-stream";
            Response.Headers.Append("Cache-Control", "no-cache");
            Response.Headers.Append("Connection", "keep-alive");

            var response = Response.BodyWriter.AsStream();

            var tcs = new TaskCompletionSource();

            void SendUpdate(string status)
            {
                byte[] data = System.Text.Encoding.UTF8.GetBytes($"data: {status}\n\n");
                response.WriteAsync(data, 0, data.Length);
                response.Flush();

                if (status.Contains("Completed") || status.Contains("Error"))
                    tcs.TrySetResult();
            }

            _tracker.SubscribeToJob(jobId, SendUpdate);

            await tcs.Task;
        }        
    }
}
