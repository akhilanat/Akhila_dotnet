using HotelStay.Api.DTOs;
using HotelStay.Api.Enums;
using HotelStay.Api.Interfaces;
using HotelStay.Api.Models;

namespace HotelStay.Api.Providers;

public class PremierStaysProvider : IHotelProvider
{
    public Task<List<HotelRoom>> SearchAsync(SearchRequestDto request)
    {
        var nights = (request.CheckOut - request.CheckIn).Days;

        var rooms = new List<HotelRoom>
        {
            new HotelRoom
            {
                Provider = "PremierStays",
                RoomId = "PS-101",
                Destination = request.Destination,
                RoomType = RoomType.Standard,
                PerNightRate = 5000,
                TotalPrice = 5000 * nights,
                CancellationPolicy = CancellationPolicy.FreeCancellation48Hrs,
                Amenities = new List<string>{"Wifi","Breakfast"},
                StarRating = 5
            },
            new HotelRoom
            {
                Provider = "PremierStays",
                RoomId = "PS-102",
                Destination = request.Destination,
                RoomType = RoomType.Deluxe,
                PerNightRate = 8000,
                TotalPrice = 8000 * nights,
                CancellationPolicy = CancellationPolicy.NonRefundable,
                Amenities = new List<string>{"Wifi","Pool"},
                StarRating = 4
            }
        };

        if (request.RoomType.HasValue)
            rooms = rooms.Where(x => x.RoomType == request.RoomType.Value).ToList();

        return Task.FromResult(rooms);
    }
}