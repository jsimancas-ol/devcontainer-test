namespace Pomodoro.Api.Models;

public class PomodoroTask
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public bool IsCompleted { get; set; }
}
