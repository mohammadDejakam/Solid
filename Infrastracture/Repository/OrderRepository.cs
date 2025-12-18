using Infrastracture.Model;

namespace Infrastracture.Repository;

public class OrderRepository
{
    public List<Order> GetAll()
    {
        return new List<Order>();
    }

    public Order GetBYId(int id)
    {
        return new Order();
    }

    public void Add(Order order)
    {
    }
    
    public void Update(Order order,int id)
    {
        var selectedOrder = GetBYId(id);
        selectedOrder = order;
    }
    
    public void Remove(int Id)
    {
    }
}