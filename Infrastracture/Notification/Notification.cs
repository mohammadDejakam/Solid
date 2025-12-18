using Infrastracture.Enum;
using Infrastracture.Model;

namespace Infrastracture.Notification;

public interface INotification
{
    void Notify(Message message);
    NotifyType Type { get; }

}

public class SmsNotification : INotification
{
    public NotifyType Type => NotifyType.Sms;

    public void Notify(Message message)
    {
        //sendBySMS
    }

}
public class EmailNotification : INotification
{
    public NotifyType Type => NotifyType.Email;

    public void Notify(Message message)
    {
        //sendByEmail
    }
}