using Infrastracture.Model;

namespace BusinessLogic.Solid;

public interface ICustomerService
{
    public void SignIn(string userName,string Password);
    public void Buy(Order order);
    public void Refund(Order order);
}
public interface IEmployeeService
{
    public void SignIn(string userName,string Password);
    public void Buy(Order order);
    public void Refund(Order order);
    public void RegisterOrder(Order order);
    public void ChangePrice(int orderId, Order order);
}