using FitnessSystem.Infrastructure.Identity;

public class Booking
{
    public int Id { get; set; }
    public int WorkoutSessionId { get; set; }
    public WorkoutSession WorkoutSession { get; set; }
    public string ClientId { get; set; }
    public ApplicationUser Client { get; set; }
    public DateTime BookingDate { get; set; } = DateTime.Now;
    public string Status { get; set; } = "Confirmed";
}

