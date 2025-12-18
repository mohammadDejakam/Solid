
using Infrastracture.Enum;

namespace Infrastracture.Model;

public class Order
{
    public int Id { get; set; }
    public string Title { get; set; }
    public decimal Price { get; set; }
    public Currency Currency { get; set; }
}