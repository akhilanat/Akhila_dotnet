using HotelStay.Api.Enums;

namespace HotelStay.Api.Validators;

public static class DocumentValidator
{
    private static readonly List<string> DomesticCities =
    [
        "Hyderabad",
        "Bangalore"
    ];

    private static readonly List<string> InternationalCities =
    [
        "Dubai",
        "London",
        "Singapore"
    ];

    public static (bool IsValid, string Message) Validate(
        string destination,
        DocumentType documentType)
    {
        if (DomesticCities.Contains(destination, StringComparer.OrdinalIgnoreCase))
        {
            if (documentType != DocumentType.NationalId)
                return (false, "Domestic travel requires National ID");
        }

        if (InternationalCities.Contains(destination, StringComparer.OrdinalIgnoreCase))
        {
            if (documentType != DocumentType.Passport)
                return (false, "International travel requires Passport");
        }

        return (true, "");
    }
}