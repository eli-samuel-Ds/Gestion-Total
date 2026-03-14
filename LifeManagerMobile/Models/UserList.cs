namespace LifeManager.Models;

public class UserList
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public List<ListItem> Items { get; set; } = new();
}