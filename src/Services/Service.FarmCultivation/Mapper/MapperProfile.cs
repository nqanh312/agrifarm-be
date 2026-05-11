using AutoMapper;
using Service.FarmCultivation.DTOs;
using Service.FarmCultivation.DTOs.Activities;
using Service.FarmCultivation.DTOs.Details;
using Service.FarmCultivation.DTOs.Seasons;
using SharedDomain.Entities.FarmComponents;
using SharedDomain.Entities.Schedules;
using SharedDomain.Entities.Schedules.Additions;
using SharedDomain.Entities.Schedules.Cultivations;
using SharedDomain.Entities.Users;
using SharedDomain.Defaults.Converters;
using Service.FarmCultivation.DTOs.Activities.Participants;
using Service.FarmCultivation.DTOs.Experts;
using SharedDomain.Entities.Training;
using Service.FarmCultivation.DTOs.FarmProducts;
using Service.FarmCultivation.DTOs.Productions;

namespace Service.FarmCultivation.Mapper
{
    public class MapperProfile: Profile
    {
        public MapperProfile() { 
            CreateMap<SeasonCreateRequest, CultivationSeason>().ReverseMap();
            CreateMap<SeasonEditRequest, CultivationSeason>().ReverseMap();
            CreateMap<CultivationSeason, SeasonResponse>().ReverseMap();
            CreateMap<CultivationSeason, SeasonDetailResponse>().ReverseMap();

            CreateMap<SeedVM, FarmSeed>().ReverseMap();
            

            CreateMap<FarmProduct, FarmProductResponse>().ReverseMap();
            CreateMap<FarmProduct, ProductMinResponse>().ReverseMap();
            
            CreateMap<ProductionRequest, ProductionDetail>().ReverseMap();
            CreateMap<ProductionDetail, ProductionFullResponse>().ReverseMap();
            CreateMap<ProductionDetail, ProductionResponse>()
                .ForMember(des => des.Output, o => o.MapFrom(s => s.TotalQuantity))
                .ReverseMap();

            CreateMap<ActivityCreateRequest, Activity>().ReverseMap();
            CreateMap<Activity, ActivityResponse>().ReverseMap();

            CreateMap<AdditionOfActivity, AdditionResponse>().ReverseMap();


            CreateMap<CultivationSeason, SeasonResponse>().ReverseMap();
            CreateMap<FarmSoil, LandVM>().ReverseMap();

            CreateMap<MinimalUserInfo, ParticipantResponse>().ReverseMap();

            /*CreateMap<ActivityMaterial, UsingDetailResponse>()
                .ForMember(des => des.UseValue, o => o.MapFrom(s => $"{s.UseValue} ({s.Unit})"))
                .ReverseMap();*/
            CreateMap<BaseComponent, ComponentResponse>()
                .ForMember(des => des.Type, o => o.MapFrom(s => s.GetStringType()))
                .ReverseMap();


            CreateMap<ExpertRequest, ExpertInfo>().ReverseMap();
            CreateMap<ExpertInfo, ExpertResponse>().ReverseMap();
            CreateMap<ExpertInfo, FullExpertResponse>().ReverseMap();

            CreateMap<TrainingDetail, TrainingDetailResponse>().ReverseMap();
            CreateMap<TreatmentDetail, TreatmentDetailResponse>().ReverseMap();

        }
    }
}
