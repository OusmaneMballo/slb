using AutoMapper;

using Slb.Prism.RO.Service.Fuse.WebApi.DTOs;
using Slb.Prism.RO.Service.Fuse.WebApi.Models;

using Plugin = Slb.Prism.RO.Service.Fuse.WebApi.Models.Plugin;

namespace Slb.Prism.RO.Service.Fuse.WebApi;

public class FuseMappingProfile : Profile
{
    public FuseMappingProfile()
    {
        CreateMap<UserPreferenceCreate, UserPreference>();
        CreateMap<UserPreferenceEdit, UserPreference>();

        CreateMap<Plugin, PluginRegistration>();
        CreateMap<Plugin, DTOs.Plugin>();
        CreateMap<PluginRegistrationCreate, Plugin>()
            .ForMember(dest => dest.PluginType, opt => opt.MapFrom(src => WellKnownPluginTypes.Plugin));

        CreateMap<PluginRegistrationEdit, Plugin>();

        CreateMap<BuildCreate, Build>();
        CreateMap<BuildEdit, Build>();
        CreateMap<ApprovalCreate, Approval>();

        CreateMap<Plugin, DTOs.PluginPack>();
        CreateMap<PluginPackRegistrationCreate, Plugin>()
            .ForMember(dest => dest.PluginType, opt => opt.MapFrom(src => WellKnownPluginTypes.PluginPack));

        CreateMap<PluginPackRegistrationEdit, Plugin>();

        CreateMap<PluginPackBuildCreate, Build>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Version));
    }

    //To use in unit tests
    public static IMapper Initialize()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<FuseMappingProfile>();
        });

        return config.CreateMapper();
    }
}
