using HotelStay.Api.Enums;

namespace HotelStay.Api.DTOs;

public class ReservationResponseDto
{
    public string ReferenceNumber { get; set; } = "";
    public string GuestName { get; set; } = "";
    public string Provider { get; set; } = "";
    public decimal TotalPrice { get; set; }
    public CancellationPolicy CancellationPolicy { get; set; }
}