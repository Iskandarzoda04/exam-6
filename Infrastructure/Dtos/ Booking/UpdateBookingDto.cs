namespace Infrastructure.Dtos. Booking;

public class UpdateBookingDto
{
    public TimeSpan StartTime {get; set;}
    public TimeSpan EndTime {get; set;}
    public string Status { get; set;}="";
}
