namespace PlannerAppBlazor.Models;

public class ItemTask
{
    public int NoteId { get; set; }

    public string Name { get; set; } = string.Empty;

    public bool IsDone { get; set; } = false;
}
