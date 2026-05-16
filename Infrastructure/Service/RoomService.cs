using Dapper;
using Domain;
using Infrastructure.Data;
using Microsoft.Extensions.Logging;
using Infrastructure.Dtos.Room;
using Infrastructure.Interface;

namespace Infrastructure.Service;

public class RoomService : IRoomService
{
    private readonly DataContext _context;
    private readonly ILogger<RoomService> _logger;

    public RoomService(DataContext context, ILogger<RoomService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<int> CreateAsync(CreateRoomDto createRoomDto)
    {
        try
        {
            _logger.LogInformation("Creating room {Name}", createRoomDto.Name);

            if (createRoomDto == null)
            {
                _logger.LogWarning("Room data is null");
            }
                

            if (string.IsNullOrWhiteSpace(createRoomDto.Name))
            {
                 _logger.LogWarning("Room name is required");
            }
               

            if (createRoomDto.Capacity <= 0)
            {
                _logger.LogWarning("Room capacity must be greater than 0");
            }
                
            using var conn = _context.GetConnection();

            var sql = @"
                insert into rooms(name, capacity, price_per_day)
                values (@Name, @Capacity, @PricePerDay)";

            var rm = await conn.ExecuteScalarAsync<int>(sql, createRoomDto);

            _logger.LogInformation("Room created successfully id={Id}",rm);

            return rm;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating room");
            throw;
        }
    }

    public async Task<List<Room>> GetAllAsync()
    {
        try
        {
            _logger.LogInformation("Getting all rooms");

            using var conn = _context.GetConnection();

            var sql = "select * from rooms";

            var rm = (await conn.QueryAsync<Room>(sql)).ToList();

            return rm;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting rooms");
            throw;
        }
    }

    public async Task<Room?> GetByIdAsync(int id)
    {
        try
        {
            _logger.LogInformation("Getting room id={Id}", id);

            if (id <= 0)
                _logger.LogWarning("Invalid room id={Id}", id);

            using var conn = _context.GetConnection();

            var sql = "select * from rooms where id=@id";

            var rm = await conn.QueryFirstOrDefaultAsync<Room>(sql, new { id });

            return rm;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting room id={Id}", id);
            throw;
        }
    }

    public async Task<int> UpdateAsync(int id, UpdateRoomDto updateRoomDto)
    {
        try
        {
            _logger.LogInformation("Updating room id={Id}", id);

            if (updateRoomDto == null)
            {
               _logger.LogWarning("Room data is null");
 
            }
                
            if (string.IsNullOrWhiteSpace(updateRoomDto.Name))
            {
                _logger.LogWarning("Room name is required");
            }
                

            if (updateRoomDto.Capacity <= 0)
            {
              _logger.LogWarning("Room capacity must be greater than 0"); 
            }
                

            using var conn = _context.GetConnection();

            var sql = @"
                update rooms
                set name=@Name,
                    capacity=@Capacity,
                    price_per_day=@PricePerDay
                where id=@Id;";

            var rm = await conn.ExecuteAsync(sql, new
            {
                Id = id,
                updateRoomDto.Name,
                updateRoomDto.Capacity,
                updateRoomDto.PricePerDay
            });

            if (rm == 0)
            {
                 _logger.LogWarning("Room not found id={Id}", id);
            }
               
            _logger.LogInformation("Room updated id={Id}", id);

            return rm;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating room id={Id}", id);
            throw;
        }
    }

    public async Task<int> DeleteAsync(int id)
    {
        try
        {
            _logger.LogWarning("Deleting room id={Id}", id);

            if (id <= 0)
            {
                 _logger.LogWarning("Invalid room id={Id}", id);

            }
               
            using var conn = _context.GetConnection();

            var sql = "delete from rooms where id=@id";

            var rm = await conn.ExecuteAsync(sql, new { id });

            if (rm == 0)
            {
                _logger.LogWarning("Room not found id={Id}", id);
 
            }
               
            _logger.LogInformation("Room deleted id={Id}", id);

            return rm;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting room id={Id}", id);
            throw;
        }
    }
}