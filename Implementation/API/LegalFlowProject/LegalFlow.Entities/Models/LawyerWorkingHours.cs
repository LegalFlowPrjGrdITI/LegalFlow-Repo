public class LawyerWorkingHours
{
    public int Id { get; set; }     

    public int LawyerId { get; set; }
    public Lawyer Lawyer { get; set; } = null!;

    public DayOfWeek DayOfWeek { get; set; }

    public TimeSpan StartTime { get; set; }

    public TimeSpan EndTime { get; set; }

    public bool IsWorking { get; set; }
}