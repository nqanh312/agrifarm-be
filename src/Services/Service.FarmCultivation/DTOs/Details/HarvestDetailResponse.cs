using Service.FarmCultivation.DTOs.FarmProducts;

namespace Service.FarmCultivation.DTOs.Details
{
    public class HarvestDetailResponse
    {
        public Guid Id { get; set; }
        public double Total { get; set; }
        public string Unit { get; set; }
        public DateTime? HarvestDate { get; set; }
        
        public FarmProductResponse Product { get; set; }
        public LandVM Land {  get; set; }
    }
}
