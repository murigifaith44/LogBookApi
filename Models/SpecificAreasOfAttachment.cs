namespace LogBookApi.Models
{
    public class SpecificAreasOfAttachment
    {
        public int SpecificAreaId { get; set; }
        public string? SpecificAreaName { get; set; }
        public int MainAreaId { get; set; }
        public int MaxScore { get; set; }
        public int TotalScore { get; set; }
    }
}
