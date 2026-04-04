using FitnessSystem.Infrastructure.Identity;

public class WorkoutSession
{
    public int Id { get; set; }
    public string TrainerId { get; set; }
    public ApplicationUser Trainer { get; set; }

    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string Type { get; set; } = "Personal";
    public int MaxClients { get; set; } = 1;
    public int MinCancelHours { get; set; } = 24;
    public string Status { get; set; } = "Active";

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
