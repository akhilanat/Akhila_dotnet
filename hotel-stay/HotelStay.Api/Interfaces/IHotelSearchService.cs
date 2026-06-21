using HotelStay.Api.DTOs;
using HotelStay.Api.Models;

namespace HotelStay.Api.Interfaces;

public interface IHotelSearchService
{
    Task<List<HotelRoom>> SearchAsync(SearchRequestDto request);
}