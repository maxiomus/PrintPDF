using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Drawing.Printing;

using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PrintPDF.Models.DTO;

/*
using iText.Kernel.Pdf;
using iText.Layout.Element;
using iText.Kernel.Geom;
using iText.Layout;
using iText.Pdfa;
using iText.IO.Image;
*/

//using iText.StyledXmlParser.Jsoup.Nodes;

namespace PrintPDF.Services
{    
    public class PrintBackgroundService : BackgroundService
    {
        private readonly PrintJobTracker _tracker;
        private readonly PdfService _pdfservice;
        private readonly ILogger<PrintBackgroundService> _logger;
        
        private readonly TimeSpan _scheduleTime1 = new TimeSpan(8, 15, 0); // Set at specific time
        private readonly TimeSpan _scheduleTime2 = new TimeSpan(11, 15, 0); // Set at specific time

        // Parameters for order types
        private readonly List<string> _orderTypes;

        public PrintBackgroundService(PrintJobTracker tracker, PdfService pdfservice, ILogger<PrintBackgroundService> logger, List<string> orderTypes)
        {
            _tracker = tracker;
            _logger = logger;
            _pdfservice = pdfservice;
            _orderTypes = orderTypes;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Print Background Service Started.");
                                    
            while (!stoppingToken.IsCancellationRequested)
            {                
                // Get next scheduled time for both the schedules
                DateTime nextRun1 = GetNextRunTime(_scheduleTime1);
                DateTime nextRun2 = GetNextRunTime(_scheduleTime2);

                // Get the earliest of the two next run times
                DateTime nextRun = nextRun1 < nextRun2 ? nextRun1 : nextRun2;

                // Calculate the wait time until the next scheduled time
                TimeSpan waitTime = nextRun - DateTime.Now;

                //DateTime now = DateTime.Now;
                //DateTime nextRun = GetNextRunTime(_scheduleTime);
                //TimeSpan waitTime = nextRun - DateTime.Now;

                _logger.LogInformation($"Next execution at: {nextRun}");

                // Wait until schedule time
                await Task.Delay(waitTime, stoppingToken); 

                if (!stoppingToken.IsCancellationRequested)
                {
                    string jobId = Guid.NewGuid().ToString();
                    JobParemeters jobParams = new JobParemeters()
                    {
                        JobId = jobId,
                        OrderTypes = _orderTypes
                    };

                    _logger.LogInformation("Job executed at {time}", DateTimeOffset.Now);
                    
                    _tracker.AddJob(jobId, "Queued");
                    _ = Task.Run(() => PrintDocumentAsync(jobParams));

                }                                   
            }            
        }

        public async Task PrintDocumentAsync(JobParemeters jobParams)
        {
            try
            {                
                /*
                using (MemoryStream pdfStream = new MemoryStream())
                {
                    //_pdfservice.GeneratePdf(jobId);

                    //pdfStream.Position = 0;                        
                    // 🔄 Process the print asynchronously
                    //File.WriteAllBytes($"C:\\GeneratedPDFs\\print_{pdfId}.pdf", pdfStream.ToArray()); // Save for debug                                                
                    //_tracker.UpdateJob(jobId, $"Printing... {i * 20}% completed");
                    //await Task.Delay(1000); // Simulate print delay
                }
                */
                await _pdfservice.GeneratePdf(jobParams);

                _tracker.UpdateJob(jobParams.JobId, "Printing Completed");

                _logger.LogInformation($"✅ Print Job {jobParams.JobId} Completed.");


            }
            catch (Exception ex)
            {
                _tracker.UpdateJob(jobParams.JobId, $"Error: {ex.Message}");
                _logger.LogError($"❌ Print Job {jobParams.JobId} Failed: {ex.Message}");
            }
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Background Service is stopping.");
            await base.StopAsync(cancellationToken);
        }
        private DateTime GetNextRunTime(TimeSpan scheduledTime)
        {
            DateTime todayRun = DateTime.Now.Date + scheduledTime;
            return DateTime.Now < todayRun ? todayRun : todayRun.AddDays(1); // ✅ If past today's time, schedule for tomorrow
            //return DateTime.Now < todayRun ? todayRun : DateTime.Now.AddMinutes(2);
        }
                
    }

   

}
