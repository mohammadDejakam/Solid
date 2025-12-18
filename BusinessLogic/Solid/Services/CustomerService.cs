
using Infrastracture.Model;
using Infrastracture.Repository;

namespace BusinessLogic.Solid.Services;

public class CustomerService : ICustomerService
{
    private readonly OrderRepository _orderRepository;
    private readonly EmployeeRepository _employeeRepository;
    private readonly TransactionRepository _transactionRepository;

    public CustomerService(OrderRepository orderRepository, EmployeeRepository employeeRepository,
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
}