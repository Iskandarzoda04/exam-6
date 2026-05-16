using Microsoft.AspNetCore.Mvc;
using Infrastructure.Interface;
using Infrastructure.Dtos.Room;
using Domain;

namespace WebApi.Controllers;

[ApiController]
[Route("api/rooms")]
public class RoomController 
{
    private readonly IRoomService _service;

    public RoomController(IRoomService service)
    {
        _service = service;
    }

  
    [HttpGet]
    public async Task<List<Room>> GetAll()
    {
        return await _service.GetAllAsync();
    }

   
    [HttpGet("{id}")]
    public async Task<Room?> GetById(int id)
    {
        return await _service.GetByIdAsync(id);
    }

  
    [HttpPost]
    public async Task<int> Create(CreateRoomDto createRoomDto)
    {
        return await _service.CreateAsync(createRoomDto);
    }

   
    [HttpPut("{id}")]
    public async Task<int> Update(int id, UpdateRoomDto updateRoomDto)
    {
        return await _service.UpdateAsync(id, updateRoomDto);
    }

    
    [HttpDelete("{id}")]
    public async Task<int> Delete(int id)
    {
        return await _service.DeleteAsync(id);
    }
}