namespace Service.FarmSite.DTOs.Subscriptions
{
    public class SubscriptionResponse
    {
        public Guid Id { get; set; }
        public decimal Price { get; set; }
        public Guid SolutionId { get; set; }
        public DateTime StartIn { get; set; }
        public DateTime EndIn { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
