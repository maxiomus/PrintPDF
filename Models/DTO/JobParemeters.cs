namespace PrintPDF.Models.DTO
{
    public class JobParemeters
    {
        public string JobId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public int ProcessId { get; set; } = 0;
        public List<string> OrderTypes { get; set; } = new List<string>();
    }
}
