namespace Service.FarmSite.DTOs.Subscriptions
{
    public class SubscriptionRenewRequest
    {
        public decimal Price { get; set; }
        public Guid SolutionId { get; set; }
        public DateTime StartIn { get; set; }
        public DateTime EndIn { get; set; }
    }
}
