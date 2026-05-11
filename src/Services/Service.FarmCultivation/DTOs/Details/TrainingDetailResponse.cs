using Service.FarmCultivation.DTOs.Experts;

namespace Service.FarmCultivation.DTOs.Details
{
    public class TrainingDetailResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public ExpertResponse Expert { get; set; }
    }
}
