namespace LifeManager.Models;

public class DailyRecord
{
    public DateTime Date { get; set; }
    public List<Guid> CompletedTaskIds { get; set; } = new();
}