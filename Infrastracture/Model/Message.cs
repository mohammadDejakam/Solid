namespace Infrastracture.Model;

public class Message(string message)
{
    public int Id { get; set; } = new Random(1).Next();
    public string Text { get; set; } = message;
    public DateTime OccuredDate { get; set; } = DateTime.Now;
}