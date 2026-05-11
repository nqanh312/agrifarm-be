using Service.FarmCultivation.DTOs.Seasons;

namespace Service.FarmCultivation.DTOs.Productions
{
    public class ProductionResponse
    {
        public Guid Id { get; set; }
        public ProductMinResponse Product { get; set; }
        public string Unit { get; set; }
        public double Output { get; set; }
        public SeedVM SeedRef { get; set; }
        public SeasonResponse Season { get; set; }
        public LandVM Land { get; set; }
    }
}
