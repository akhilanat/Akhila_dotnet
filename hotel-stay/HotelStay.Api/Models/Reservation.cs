using HotelStay.Api.Enums;

namespace HotelStay.Api.Models;

public class Reservation
{
    public string ReferenceNumber { get; set; } = string.Empty;
    public string GuestName { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public DocumentType DocumentType { get; set; }
    public string DocumentNumber { get; set; } = string.Empty;
    public HotelRoom Room { get; set; } = new();
}