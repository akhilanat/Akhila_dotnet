namespace HotelStay.Api.ProviderModels;

public class BudgetNestResponse
{
    public string room_id { get; set; } = "";
    public string room_type { get; set; } = "";
    public decimal rate { get; set; }
    public string cancellation_policy { get; set; } = "";
    public bool available { get; set; }
}