using System.ComponentModel.DataAnnotations;

namespace KindergartenApi.Models
{
    public class Kindergarten
    {
        [Key]
        public string Id { get; set; } = "k_" + Guid.NewGuid().ToString().Substring(0, 8);
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string Region { get; set; } = string.Empty;
        [Required]
        public string Address { get; set; } = string.Empty;
        [Required]
        public string SubscriptionPlan { get; set; } = "Basic"; // Basic, Standard, Premium
        public string PhotoUrl { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ActivitiesJson { get; set; } = "[]";
        [Required]
        public string OwnerId { get; set; } = string.Empty;
        public double? Lat { get; set; }
        public double? Lng { get; set; }
    }

    public class ScheduleItem
    {
        [Key]
        public string Id { get; set; } = "s_" + Guid.NewGuid().ToString().Substring(0, 8);
        [Required]
        public string KindergartenId { get; set; } = string.Empty;
        public string? ChildId { get; set; }
        public string? Date { get; set; }
        [Required]
        public string Day { get; set; } = "Monday";
        [Required]
        public string TimeSlot { get; set; } = string.Empty;
        [Required]
        public string ActivityName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        [Required]
        public string TeacherName { get; set; } = string.Empty;
    }

    public class PaymentTransaction
    {
        [Key]
        public string Id { get; set; } = "p_" + Guid.NewGuid().ToString().Substring(0, 8);
        [Required]
        public string ParentId { get; set; } = string.Empty;
        [Required]
        public string ChildName { get; set; } = string.Empty;
        [Required]
        public string KindergartenName { get; set; } = string.Empty;
        [Required]
        public decimal Amount { get; set; }
        [Required]
        public string Date { get; set; } = DateTime.UtcNow.ToString("yyyy-MM-dd");
        [Required]
        public string Status { get; set; } = "Paid";
        [Required]
        public string StripePaymentId { get; set; } = string.Empty;
    }
}
