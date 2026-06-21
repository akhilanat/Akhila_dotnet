using HotelStay.Api.DTOs;
using HotelStay.Api.Enums;
using HotelStay.Api.Interfaces;
using HotelStay.Api.Models;

namespace HotelStay.Api.Providers;

public class BudgetNestsProvider : IHotelProvider
{
    public Task<List<HotelRoom>> SearchAsync(SearchRequestDto request)
    {
        var nights = (request.CheckOut - request.CheckIn).Days;

        var rooms = new List<HotelRoom>
        {
            new HotelRoom
            {
                Provider = "BudgetNests",
                RoomId = "BN-201",
                Destination = request.Destination,
                RoomType = RoomType.Standard,
                PerNightRate = 3000,
                TotalPrice = 3000 * nights,
                CancellationPolicy = CancellationPolicy.Flexible24Hrs,
                Amenities = new List<string>(),
                StarRating = 3
            },
            new HotelRoom
            {
                Provider = "BudgetNests",
                RoomId = "BN-202",
                Destination = request.Destination,
                RoomType = RoomType.Suite,
                PerNightRate = 7000,
                TotalPrice = 7000 * nights,
                CancellationPolicy = CancellationPolicy.NonRefundable,
                Amenities = new List<string>(),
                StarRating = 3
            }
        };

        if (request.RoomType.HasValue)
            rooms = rooms.Where(x => x.RoomType == request.RoomType.Value).ToList();

        return Task.FromResult(rooms);
    }
}