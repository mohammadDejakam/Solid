using Infrastracture.Model;
using Infrastracture.Repository;

namespace BusinessLogic.violateSolid.Services;

public class EmployeeService : IUserService
{
    private readonly OrderRepository _orderRepository;
    private readonly EmployeeRepository _employeeRepository;
    private readonly TransactionRepository _transactionRepository;

    public EmployeeService(OrderRepository orderRepository, EmployeeRepository employeeRepository,
        TransactionRepository transactionRepository)
    {
        _orderRepository = orderRepository;
        _employeeRepository = employeeRepository;
        _transactionRepository = transactionRepository;
    }

    public void SignIn(string userName, string Password)
    {
        var credential = new
        {
            userName,
            Password
        };
        //SignIn();
    }

    public void Buy(Order order)
    {
        _transactionRepository.Add(order);
    }

    public void Refund(Order order)
    {
        _transactionRepository.Refund(order);
    }

    public void RegisterOrder(Order order)
    {
        _orderRepository.Add(order);
    }

    public void ChangePrice(int orderId, Order order)
    {
        order.Price += 100;
        _orderRepository.Update(order, orderId);
    }
}