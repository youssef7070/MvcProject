namespace MvcProject.Models
{
    public class Plan
    {

        public int Id { get; set; }

        public DateTime CreatedAt { get; set; }

        public  DateTime? Update { get; set; }

        public string Name { get; set; } = null!;

        public int DurationInDays { get; set; } 

        public decimal Price { get; set; } 

        public bool IsActive { get; set; }
        public required string Description { get;  set; }
    }
}
