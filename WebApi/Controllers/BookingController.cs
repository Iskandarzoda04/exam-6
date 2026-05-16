using Microsoft.AspNetCore.Mvc;
using Infrastructure.Dtos.Booking;
using Infrastructure.Interface;
using Domain;

namespace WebApi.Controller;


[ApiController]
[Route("api/bookings")]
public class BookingController 
{
    private readonly IBookingService _service;

    public BookingController(IBookingService service)
    {
        _service = service;
    }
    [HttpGet]
    public async Task<List<Booking>> GetAll()
    {
        return await _service.GetAllAsync();
    }

   
    [HttpGet("company/{companyId}")]
    public async Task<List<Booking>> GetByCompanyId(int companyId)
    {
        return await _service.GetByCompanyIdAsync(companyId);
    }

    [HttpGet("{id}")]
    public async Task<Booking> GetById(int id)
    {
        return await _service.GetByIdAsync(id);
    }

    [HttpGet("bookings/{daily}")]
    public async Task<List<Booking>> GetBookingsByDateAsync(DateTime date)
    {
        return await _service.GetBookingsByDateAsync(date);
    }

    [HttpGet("statistics")]
public async Task<ActionResult<BookingStatisticsDto>> GetStatistics()
{
    return  await _service.GetStatisticsAsync();

}

    [HttpPost]
    public async Task<int> Create(CreateBookingDto dto)
    {
        return await _service.CreateAsync(dto);
    }

    [HttpPut("{id}")]
    public async Task<int> Update(int id, UpdateBookingDto updateBookingDto)
    {
        return await _service.UpdateAsync(id, updateBookingDto);
    }

    [HttpDelete("{id}")]
    public async Task<int> Delete(int id)
    {
        return await _service.DeleteAsync(id);
    }
}