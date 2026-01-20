
namespace PrintPDF.Services
{
    public class PrintBackgroundServiceFactory
    {
        private readonly PrintJobTracker _tracker;
        private readonly PdfService _pdfService;
        private readonly ILogger<PrintBackgroundService> _logger;

        public PrintBackgroundServiceFactory(PrintJobTracker tracker, PdfService pdfService, ILogger<PrintBackgroundService> logger)
        {
            _tracker = tracker;
            _logger = logger;
            _pdfService = pdfService;
        }

        public PrintBackgroundService Create(List<string> orderTypes)
        {
            return new PrintBackgroundService(_tracker, _pdfService, _logger, orderTypes);
        }
    }
}
