using Application.Dtos;
using AutoMapper;

public class BookingProfile : Profile
{
    public BookingProfile()
    {
        var defaultRecycledMaterials = new Dictionary<Material, int>
        {
            [Material.tin] = 0,
            [Material.aluminium] = 0,
            [Material.glass] = 0,
        };
        // Used in booking repository
        CreateMap<LocationRequest, Location>();
        CreateMap<ScheduleRequest, Schedule>();
        CreateMap<RecyclingRequest, Recycling>()
        .ForMember(dest => dest.RecycledMaterials,
        opt => opt.MapFrom(src => src.RecycledMaterialsList));

        CreateMap<Booking, BookingView>()
        .ForMember(dest => dest.BookingId, opt => opt.MapFrom(src => src.Id));
        CreateMap<Location, LocationView>();
        CreateMap<Schedule, ScheduleView>();
        CreateMap<Recycling, RecyclingView>()
        .ForMember(dest => dest.BookingId,
        opt => opt.MapFrom(src => src.Id))
        .ForMember(dest => dest.RecycledMaterials,
        opt => opt.MapFrom(src =>
        src.RecycledMaterials == null || src.RecycledMaterials.Count() == 0 ? defaultRecycledMaterials :
        src.RecycledMaterials.ToDictionary(x => x.Material, x => x.Quantity)));
    }
}