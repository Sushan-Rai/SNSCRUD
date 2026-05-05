namespace SNS.Models
{
    internal class EmailNotification : Notification
    {
        public EmailNotification()
        {
            TypeOfNotification = NotifType.Email;
        }

        public override void Send(User user)
        {
            System.Console.WriteLine("-------------------------");
            Console.WriteLine($"[EMAIL] To: {user.Email} ({user.FirstName})");
            base.Send(user);
            System.Console.WriteLine("-------------------------");
        }
    }
}