using HotelStay.Api.DTOs;
using HotelStay.Api.Models;

namespace HotelStay.Api.Interfaces;

public interface IHotelProvider
{
    Task<List<HotelRoom>> SearchAsync(SearchRequestDto request);
}