namespace Service.FarmSite.DTOs.Farms
{
    public class SiteEditRequest
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? AvatarImg { get; set; }
        public string? LogoImg { get; set; }
    }
}
