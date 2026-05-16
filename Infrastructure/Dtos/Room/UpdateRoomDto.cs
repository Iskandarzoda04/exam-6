namespace Infrastructure.Dtos.Room;

public class UpdateRoomDto
{
     public string Name {get; set;} ="";

    public int Capacity {get; set;}

    public decimal PricePerHour {get; set;}
    public decimal PricePerDay { get; set; }

}
