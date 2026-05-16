using Dapper;
using Domain;
using Infrastructure.Data;
using Microsoft.Extensions.Logging;
using Infrastructure.Dtos.Workspace;
using Infrastructure.Interface;

namespace Infrastructure.Service;

public class WorkspaceService : IWorkspaceService
{
    private readonly DataContext _context;
    private readonly ILogger<WorkspaceService> _logger;

    public WorkspaceService(DataContext context, ILogger<WorkspaceService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<Workspace>> GetAllAsync()
    {
        try
        {
            _logger.LogInformation("Getting all workspaces");

            using var conn = _context.GetConnection();

            var sql = "select * from workspaces";

            var wr =(await conn.QueryAsync<Workspace>(sql)).ToList();

            return wr;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all workspaces");
            throw;
        }
    }

    public async Task<Workspace> GetByIdAsync(int id)
    {
        try
        {
            _logger.LogInformation("Getting workspace id={Id}", id);

            if (id <= 0)
            {
                _logger.LogWarning("Invalid workspace id={Id}", id);
            }
                

            using var conn = _context.GetConnection();

            var sql = "select * from workspaces where id=@id";

            var wr = await conn.QueryFirstOrDefaultAsync<Workspace>(sql, new { id });

            return wr;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting workspace id={Id}", id);
            throw;
        }
    }

    public async Task<int> CreateAsync(CreateWorkspaceDto createWorkspaceDto)
    {
        try
        {
            _logger.LogInformation("Creating workspace {Name}", createWorkspaceDto.Name);

            if (createWorkspaceDto == null)
            {
                _logger.LogWarning("Workspace cannot be null");
            }
                

            if (string.IsNullOrWhiteSpace(createWorkspaceDto.Name))
            {
                _logger.LogWarning("Name is required");

            }
                
            using var conn = _context.GetConnection();

            var sql = @"
                insert into workspaces(name, location, capacity)
                values (@Name, @Location, @Capacity)";

            var wr = await conn.ExecuteScalarAsync<int>(sql, createWorkspaceDto);

            _logger.LogInformation("Workspace created id={Id}", wr);

            return wr;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating workspace");
            throw;
        }
    }

  public async Task<int> UpdateAsync(int id, UpdateWorkspaceDto updateWorkspaceDto)
{
    try
    {
        using var conn = _context.GetConnection();

        var sql = @"
            update workspaces
            set name = @Name,
                type = @Type,
                room_id = @RoomId
            where id = @Id;
        ";

        var rows = await conn.ExecuteAsync(sql, new
        {
            
            updateWorkspaceDto.Name,
            updateWorkspaceDto.Type,
            updateWorkspaceDto.RoomId
        });

        return rows;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error updating workspace id={Id}", id);
        throw;
    }
}
    public async Task<int> DeleteAsync(int id)
    {
        try
        {
            _logger.LogWarning("Deleting workspace id={Id}", id);

            using var conn = _context.GetConnection();

            var sql = "delete from workspaces where id=@id";

            var rm = await conn.ExecuteAsync(sql, new { id });

            if (rm == 0)
            {
                 _logger.LogWarning("Workspace not found id={Id}", id);
            }
               

            return rm;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting workspace id={Id}", id);
            throw;
        }
    }
}