using HotelStay.Api.Enums;

namespace HotelStay.Api.Models;

public class HotelRoom
{
    public string Provider { get; set; } = string.Empty;
    public string RoomId { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public RoomType RoomType { get; set; }
    public decimal PerNightRate { get; set; }
    public decimal TotalPrice { get; set; }
    public CancellationPolicy CancellationPolicy { get; set; }
    public List<string> Amenities { get; set; } = new();
    public int StarRating { get; set; }
}