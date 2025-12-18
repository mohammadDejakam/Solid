using Infrastracture.Enum;
using Infrastracture.Model;

namespace Infrastracture.Notification;

public class NotificationService
{
    private readonly IDictionary<NotifyType, INotification> _notifications;
    
    public NotificationService(IEnumerable<INotification> notifications)
    {
        _notifications = notifications.ToDictionary(n => n.Type);
    }
    public void Notify(NotifyType type, Message message)
    {
        if (!string.IsNullOrWhiteSpace(message.Text))
        {
            throw new Exception("Message text not valid");
        }

        if (!_notifications.TryGetValue(type, out var notification))
            throw new Exception("Notification type not supported");

        notification.Notify(message);
    }
}