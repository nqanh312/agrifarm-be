namespace Service.FarmCultivation.DTOs.Additions
{
    public class AssessmentActionCreateRequest
    {
        public Guid CheckListId { get; set; }
        public bool? IsRequired { get; set; } = false;
    }
}
