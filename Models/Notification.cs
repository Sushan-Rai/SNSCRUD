using SNS.Interfaces;

namespace SNS.Models
{
    internal class Notification : INotification
    {
        public enum NotifType
        {
            Email = 1, SMS = 2
        }

        public string Message { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }

        public NotifType TypeOfNotification { get; set; }

        public Notification()
        {
        }

        public Notification(string message, DateTime timestamp)
        {
            Message = message;
            Timestamp = timestamp;
        }

        public virtual void Send(User user)
        {
            Console.WriteLine(ToString());
        }

        public override string ToString()
        {
            return $"Message : {Message}\ntimestamp : {Timestamp}\nNotifType : {TypeOfNotification}";
        }
    }
}