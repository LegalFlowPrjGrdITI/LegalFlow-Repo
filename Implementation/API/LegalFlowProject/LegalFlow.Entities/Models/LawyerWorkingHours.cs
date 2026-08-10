public class LawyerWorkingHours:BaseEntity
{
       

    public Guid LawyerId { get; set; }
    public Lawyer Lawyer { get; set; } = null!;

    public DayOfWeek DayOfWeek { get; set; }

    public TimeSpan StartTime { get; set; }

    public TimeSpan EndTime { get; set; }

    public bool IsWorking { get; set; }
}



public class  workingHourResponse
{
    

    public DayOfWeek DayOfWeek { get; set; }

    public TimeSpan StartTime { get; set; }

    public TimeSpan EndTime { get; set; }

    public bool IsWorking { get; set; }
}