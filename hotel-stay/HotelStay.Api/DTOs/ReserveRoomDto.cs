using HotelStay.Api.Enums;

namespace HotelStay.Api.DTOs;

public class ReserveRoomDto
{
    public string GuestName { get; set; } = string.Empty;
    public string RoomId { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public DocumentType DocumentType { get; set; }
    public string DocumentNumber { get; set; } = string.Empty;
}