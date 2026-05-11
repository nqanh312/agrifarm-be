using SharedDomain.Entities.FarmComponents;

namespace Service.FarmSite.DTOs.Farms
{
    public class SitePayLoadRequest
    {
        // public string Name { get; set; }
        // public string? Description { get; set; }
        //  public string? AvatarImg { get; set; }

        public IFormFile? AvatarUploadImg { get; set; }
        // public string? LogoImg { get; set; }

        //   public List<PositionPoint>? Positions { get; set; }
    }
}
