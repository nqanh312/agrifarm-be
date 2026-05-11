using SharedDomain.Entities.Training;

namespace Service.FarmCultivation.DTOs.Experts
{
    public class AddCertRequest
    {
        public ExpertCertification[] Certificates {  get; set; }
    }
}
