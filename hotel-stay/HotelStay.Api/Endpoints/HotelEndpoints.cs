using HotelStay.Api.DTOs;
using HotelStay.Api.Enums;
using HotelStay.Api.Interfaces;
using HotelStay.Api.Models;
using HotelStay.Api.Services;
using HotelStay.Api.Validators;

namespace HotelStay.Api.Endpoints;

public static class HotelEndpoints
{
    public static void MapHotelEndpoints(this WebApplication app)
    {
        app.MapGet("/hotels/search",
        async (
            string destination,
            DateTime checkIn,
            DateTime checkOut,
            RoomType? roomType,
            IHotelSearchService service) =>
        {
            if (string.IsNullOrWhiteSpace(destination))
                return Results.BadRequest("Destination required");

            if (checkOut <= checkIn)
                return Results.BadRequest("CheckOut must be after CheckIn");

            var request = new SearchRequestDto
            {
                Destination = destination,
                CheckIn = checkIn,
                CheckOut = checkOut,
                RoomType = roomType
            };

            var result = await service.SearchAsync(request);
            return Results.Ok(result);
        });

        app.MapPost("/hotels/reserve",
        (ReserveRoomDto dto) =>
        {
            var validation = DocumentValidator.Validate(
                dto.Destination,
                dto.DocumentType);

            if (!validation.IsValid)
                return Results.UnprocessableEntity(validation.Message);

            var room = new HotelRoom
            {
                Provider = dto.RoomId.StartsWith("PS")
                    ? "PremierStays"
                    : "BudgetNests",
                RoomId = dto.RoomId,
                TotalPrice = 15000,
                CancellationPolicy = CancellationPolicy.FreeCancellation48Hrs
            };

            var reservation = new Reservation
            {
                ReferenceNumber = $"REF-{Guid.NewGuid().ToString()[..8]}",
                GuestName = dto.GuestName,
                Destination = dto.Destination,
                DocumentType = dto.DocumentType,
                DocumentNumber = dto.DocumentNumber,
                Room = room
            };

            ReservationStore.Reservations.Add(reservation);

            return Results.Ok(new ReservationResponseDto
            {
                ReferenceNumber = reservation.ReferenceNumber,
                GuestName = reservation.GuestName,
                Provider = reservation.Room.Provider,
                TotalPrice = reservation.Room.TotalPrice,
                CancellationPolicy = reservation.Room.CancellationPolicy
            });
        });

        app.MapGet("/hotels/reservation/{reference}",
        (string reference) =>
        {
            var reservation = ReservationStore.Reservations
                .FirstOrDefault(x => x.ReferenceNumber == reference);

            if (reservation == null)
                return Results.NotFound();

            return Results.Ok(reservation);
        });
    }
}