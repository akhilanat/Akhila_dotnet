using HotelStay.Api.Models;

namespace HotelStay.Api.Services;

public static class ReservationStore
{
    public static List<Reservation> Reservations { get; } = new();
}