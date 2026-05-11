namespace Service.FarmSite.DTOs.Farms
{
    public class NotifyDistanceRequest
    {
        public double Distance {  get; set; }
        public string? Unit { get; set; } = "km";
    }
}
