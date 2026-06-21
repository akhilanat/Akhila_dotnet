using HotelStay.Api.Enums;

namespace HotelStay.Api.ProviderModels;

public class PremierStayResponse
{
    public string RoomId { get; set; } = "";
    public RoomType RoomType { get; set; }
    public decimal Rate { get; set; }
    public string CancellationPolicy { get; set; } = "";
    public List<string> Amenities { get; set; } = new();
    public int StarRating { get; set; }
}