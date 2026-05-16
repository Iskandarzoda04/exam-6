using Dapper;
using Domain;
using Infrastructure.Data;
using Microsoft.Extensions.Logging;
using Infrastructure.Dtos.Booking;
using Infrastructure.Interface;

namespace Infrastructure.Service;

public class BookingService : IBookingService
{
    private readonly DataContext _context;
    private readonly ILogger<BookingService> _logger;

    public BookingService(DataContext context, ILogger<BookingService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<Booking>> GetAllAsync()
    {
        try
        {
            _logger.LogInformation("Getting all bookings");

            using var conn = _context.GetConnection();

            var sql = "select * from bookings";

            var rm = (await conn.QueryAsync<Booking>(sql)).ToList();

            return rm;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all bookings");
            throw;
        }
    }

    public async Task<List<Booking>> GetByCompanyIdAsync(int companyId)
    {
        try
        {
            _logger.LogInformation("Getting bookings by companyId={CompanyId}", companyId);

            if (companyId <= 0)
            {
                 _logger.LogWarning("Invalid companyId={CompanyId}", companyId);  
            }
               

            using var conn = _context.GetConnection();

            var sql = "select * from bookings where company_id=@companyId";

            var rm =(await conn.QueryAsync<Booking>(sql, new { companyId })).ToList();

            return rm;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting bookings by companyId={CompanyId}", companyId);
            throw;
        }
    }

    public async Task<Booking> GetByIdAsync(int id)
    {
        try
        {
            _logger.LogInformation("Getting booking id={Id}", id);

            using var conn = _context.GetConnection();

            var sql = "select * from bookings where id=@id";

            var rm = await conn.QueryFirstOrDefaultAsync<Booking>(sql, new { id });

            return rm;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting booking id={Id}", id);
            throw;
        }
    }

    public async Task<int> CreateAsync(CreateBookingDto dto)
    {
        try
        {
            _logger.LogInformation("Creating booking");

            if (dto == null)
                throw new Exception("Booking cannot be null");

            using var conn = _context.GetConnection();

            var sql = @"
                insert into bookings(company_id, room_id, start_date, end_date, status)
                values (@CompanyId, @RoomId, @StartDate, @EndDate, @Status)
                returning id;
            ";

            var id = await conn.ExecuteScalarAsync<int>(sql, dto);

            _logger.LogInformation("Booking created id={Id}", id);

            return id;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating booking");
            throw;
        }
    }

    public async Task<int> UpdateAsync(int id, UpdateBookingDto updateBookingDto)
    {
        try
        {
            _logger.LogInformation("Updating booking id={Id}", id);

            using var conn = _context.GetConnection();

            var sql = @"
                update bookings
                set start_date=@StartDate,
                    end_date=@EndDate,
                    status=@Status
                where id=@Id;";

            var rm = await conn.ExecuteAsync(sql, new
            {
              updateBookingDto.StartTime,
              updateBookingDto.EndTime,
              updateBookingDto.Status
            });

            if (rm == 0)
            {
                _logger.LogWarning("Booking not found id={Id}", id);

            }
                
            return rm;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating booking id={Id}", id);
            throw;
        }
    }


    public async Task<int> DeleteAsync(int id)
    {
        try
        {
            _logger.LogWarning("Deleting booking id={Id}", id);

            using var conn = _context.GetConnection();

            var sql = "delete from bookings where id=@id";

            var rm = await conn.ExecuteAsync(sql, new { id });

            if (rm == 0)
            {
                  _logger.LogWarning("Booking not found id={Id}", id);

            }

              
            return rm;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting booking id={Id}", id);
            throw;
        }
    }

 public async Task<List<Booking>> GetBookingsByDateAsync(DateTime date)
{
    try
    {
     
        using var conn = _context.GetConnection();

        var sql = @" select * from bookings
            where booking_date = @date;";

        var bk = (await conn.QueryAsync<Booking>(sql, new {date})).ToList();

        return bk;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error getting bookings by date");
        throw;
    }
}

    
 public async Task<BookingStatisticsDto> GetStatisticsAsync()
    {
        
        try
        {

          using var conn = _context.GetConnection();

          var  sql = @"select count(*) as TotalBookings,
                  sum(total_price) as TotalAmount;
                 count(company_id) as TotalCompanies from bookings";

            _logger.LogInformation("Fetching booking statistics");


            var bk = await conn.QueryFirstAsync<BookingStatisticsDto>(sql);
            return bk;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching booking statistics");
            throw;
        }
    }
}