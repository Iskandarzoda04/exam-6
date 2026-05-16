using Domain;
using Infrastructure.Dtos.Room;
namespace Infrastructure.Interface;

public interface IRoomService
{
    Task<List<Room>> GetAllAsync();
    Task<Room?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateRoomDto createRoomDto);
    Task<int> UpdateAsync(int id, UpdateRoomDto updateRoomDto);
    Task<int> DeleteAsync(int id); 
}
