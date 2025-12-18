using Infrastracture.Enum;
using Infrastracture.Model;
using Infrastracture.Notification;
using Infrastracture.Repository;
using Microsoft.Extensions.Logging;

namespace BusinessLogic.Solid.Services;

public class OrderService(
    OrderRepository orderRepository,
    NotificationService notificationService,
    ILogger<OrderService> logger)
{
    public Order OrderPlace(Order order)
    {
        var valid = ValidateOrder(order);

        if (!valid)
            throw new Exception("Order could not be placed");

        orderRepository.Add(order);

        logger.LogInformation("Order placed");

        notificationService.Notify(NotifyType.Sms, message: new Message("order placed"));

        return order;
    }

    private bool ValidateOrder(Order order)
    {
        return true;
    }
}