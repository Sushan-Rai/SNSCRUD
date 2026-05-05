using SNS.Models;

namespace SNS.Interfaces
{
    internal interface INotification
    {
        string Message { get; set; }
        DateTime Timestamp { get; set; }

        void Send(User user);
    }
}