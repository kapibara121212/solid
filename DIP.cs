using System;

namespace SolidLab
{
    
    public interface INotificationSender
    {
        void Send(string message);
    }

   
    public class EmailSender : INotificationSender
    {
        public void Send(string message) => Console.WriteLine($"Email відправлено: {message}");
    }

    
    public class SmsSender : INotificationSender
    {
        public void Send(string message) => Console.WriteLine($"SMS відправленоо: {message}");
    }

    
    public class NotificationService
    {
        private readonly INotificationSender _sender;

        public NotificationService(INotificationSender sender)
        {
            _sender = sender;
        }

        public void NotifyUser(string msg)
        {
            _sender.Send(msg);
        }
    }
}