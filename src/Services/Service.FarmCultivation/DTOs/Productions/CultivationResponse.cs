using Service.FarmCultivation.DTOs.Seasons;
using SharedApplication.Pagination;

namespace Service.FarmCultivation.DTOs.Productions
{
    public class CultivationResponse
    {
        public SeasonResponse Season { get; set; }
        public PagedList<ProductionResponse> Productions { get; set; }
        
    }
}
