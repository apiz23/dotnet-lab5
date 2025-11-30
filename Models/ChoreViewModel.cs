namespace Lab5.Models
{
    public class ChoreViewModel
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTime DueDate { get; set; }
        public string? Status { get; set; }  // Make sure this exists
    }
}