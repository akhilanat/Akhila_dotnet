using HotelStay.Api.Enums;

namespace HotelStay.Api.DTOs;

public class SearchRequestDto
{
    public string Destination { get; set; } = string.Empty;
    public DateTime CheckIn { get; set; }
    public DateTime CheckOut { get; set; }
    public RoomType? RoomType { get; set; }
}