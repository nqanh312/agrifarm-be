namespace Service.FarmCultivation.DTOs.Seasons
{
    public class SeasonResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public DateTime StartIn { get; set; }
        public DateTime EndIn { get; set; }
    }
}
