using Infrastracture.Enum;
using Infrastracture.Model;
using Infrastracture.Repository;
using Microsoft.EntityFrameworkCore;
using AppContext = Infrastracture.Context.AppContext;

namespace BusinessLogic.Services;

public class OrderService()
{
    public Order OrderPlace(Order order)
    {
        var valid = ValidateOrder(order);

        if (!valid)
            throw new Exception("Order could not be placed");
        
//add order in database
        var dbContext = new AppContext(new DbContextOptions<AppContext>());
        dbContext.Orders.Add(order);
        dbContext.SaveChanges();

//add log
        Console.WriteLine("Order placed");

//send notification
        var from = "test@gmail.com";
        var to = "test2@gmail.com";
        var message = $"Order placed with referenceId = {order.Id} at {DateTime.Now} ";

        switch (NotifyType.Sms)
        {
            case NotifyType.Sms:
                SendSmsMessage(from, to, message);
                break;
            case NotifyType.Email:
                SendEmailMessage(from, to, message);
                break;
        }

        return order;
    }

    private bool ValidateOrder(Order order)
    {
        return true;
    }

    private void SendSmsMessage(string from, string to, string message)
    {
        //send
    }

    private void SendEmailMessage(string from, string to, string message)
    {
        //send
    }
}