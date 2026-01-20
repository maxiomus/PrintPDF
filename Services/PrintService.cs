using PrintPDF.Models.DTO;

namespace PrintPDF.Services
{
    public class PrintService
    {
        private readonly PrintBackgroundServiceFactory _backgroundServiceFactory;
        private readonly PrintJobTracker _tracker;
        private readonly ILogger<PrintService> _logger;

        public PrintService(PrintBackgroundServiceFactory backgroundServiceFactory, PrintJobTracker tracker, ILogger<PrintService> logger)
        {
            _backgroundServiceFactory = backgroundServiceFactory;
            _tracker = tracker;
            _logger = logger;
        }

        //public async Task StartPrintJobAsync(string jobId, List<string> orderTypes)
        public async Task StartPrintJobAsync(JobParemeters jobParams)
        {            
            try
            {  
                _tracker.AddJob(jobParams.JobId, "Queued");
                var backgroundService = _backgroundServiceFactory.Create(jobParams.OrderTypes);
                await backgroundService.PrintDocumentAsync(jobParams); // Call PrintBackgroundService here
                _tracker.UpdateJob(jobParams.JobId, "Completed");
            }
            catch (Exception ex)
            {
                _tracker.UpdateJob(jobParams.JobId, $"Error: {ex.Message}");
                _logger.LogError($"Error occurred while printing: {ex.Message}");
            }
        }
    }

}
