namespace KindergartenApi.Models
{
    public class CheckoutRequest
    {
        public decimal Amount { get; set; }
        public string KindergartenName { get; set; } = "Kindergarten Subscription";
        public string ChildName { get; set; } = "Child";
        public string ParentId { get; set; } = string.Empty;
        public string StripeSecretKey { get; set; } = string.Empty;
        public string? SuccessUrl { get; set; }
        public string? CancelUrl { get; set; }
    }
}
