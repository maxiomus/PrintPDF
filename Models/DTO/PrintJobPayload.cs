namespace PrintPDF.Models.DTO
{
    public class PrintJobPayload
    {        
        public string? UserName { get; set; }
        public List<string> OrderTypes { get; set; } = new List<string>();
    }
}
