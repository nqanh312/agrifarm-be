namespace Service.FarmCultivation.DTOs.Activities.Materials
{
    public class MaterialRequest
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public double UseValue { get; set; }
        public string Unit { get; set; }
    }
}
