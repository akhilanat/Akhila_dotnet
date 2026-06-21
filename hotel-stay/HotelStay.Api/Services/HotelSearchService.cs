using HotelStay.Api.DTOs;
using HotelStay.Api.Interfaces;
using HotelStay.Api.Models;

namespace HotelStay.Api.Services;

public class HotelSearchService : IHotelSearchService
{
    private readonly IEnumerable<IHotelProvider> _providers;

    public HotelSearchService(IEnumerable<IHotelProvider> providers)
    {
        _providers = providers;
    }

    public async Task<List<HotelRoom>> SearchAsync(SearchRequestDto request)
    {
        var allRooms = new List<HotelRoom>();

        foreach (var provider in _providers)
        {
            var rooms = await provider.SearchAsync(request);
            allRooms.AddRange(rooms);
        }

        return allRooms.OrderBy(x => x.TotalPrice).ToList();
    }
}