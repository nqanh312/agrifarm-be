namespace Service.FarmCultivation.DTOs.Productions
{
    public class HarvestRequest
    {
        public Guid ActivityId { get; set; }
        public double? Output { get; set; } = 0;
        public string Unit { get; set; }
    }
}
