namespace SNS.Models
{
    internal class SMSNotification : Notification
    {
        public SMSNotification()
        {
            TypeOfNotification = NotifType.SMS;
        }

        public override void Send(User user)
        {
            System.Console.WriteLine("-------------------------");
            Console.WriteLine($"[SMS] To: {user.Phone} ({user.FirstName})");
            base.Send(user);
            System.Console.WriteLine("-------------------------");
        }
    }
}