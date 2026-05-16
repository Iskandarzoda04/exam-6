namespace Infrastructure.Dtos.Room;

public class CreateRoomDto
{
    public string Name {get; set;} ="";
    public int Capacity {get; set;}
    public decimal PricePerHour {get; set;}
}
