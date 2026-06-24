namespace LogBookApi.Models
{
    public class StudentAttachments
    {
        public int FileId { get; set; }
        public int StudentId { get; set; }
        public string? FileName { get; set; }
        public string? Path { get; set; }
    }
}
