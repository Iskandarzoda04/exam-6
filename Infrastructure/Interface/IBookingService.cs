using Domain;
using Infrastructure.Dtos. Booking;
namespace Infrastructure.Interface;

public interface IBookingService
{
     Task<List<Booking>> GetAllAsync();
    Task<List<Booking>> GetByCompanyIdAsync(int companyId);
    Task<Booking> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateBookingDto createBookingDto);
    Task<int> UpdateAsync(int id, UpdateBookingDto  updateBookingDto);
    Task<int> DeleteAsync(int id);
    Task<List<Booking>> GetBookingsByDateAsync(DateTime date);
    Task<BookingStatisticsDto> GetStatisticsAsync();

}
