namespace HR.Domain.Entities
{
    public class Contract
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string ContractType { get; set; } = "Full-Time";
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Terms { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        public virtual Employee? Employee { get; set; }
    }
}
