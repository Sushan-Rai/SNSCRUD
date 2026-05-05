using SNS.Interfaces;
using SNS.Models;
using SNS.Repositories;

namespace SNS.Services
{
    internal class NotificationService : INotificationService
    {
        // private List<User> users = new List<User>();
        private readonly UserRepository users;

        public NotificationService(UserRepository userRepository)
        {
            users = userRepository;
        }

        public void SendMessage()
        {
            while (true)
            {
                System.Console.WriteLine("Please enter 1 to send the message as an email and 2 to send it as an SMS and 3 to exit");
                int choice;

                while (!Int32.TryParse(Console.ReadLine(), out choice))
                {
                    System.Console.WriteLine("Please enter correct details");
                }

                if (choice == 1)
                {
                    SendEmailMessage();
                }
                else if (choice == 2)
                {
                    SendSMSMessage();
                }
                else if (choice == 3)
                {
                    break;
                }
            }
        }

        private void SendSMSMessage()
        {
            System.Console.WriteLine("Please enter the message you want to send as SMS");
            string message = "";

            while (true)
            {
                message = Console.ReadLine() ?? "";
                if (message == "")
                {
                    System.Console.WriteLine("Please enter the correct details");
                }
                else
                {
                    break;
                }
            }

            var uservalues = users.GetValues();
            if (uservalues == null)
            {
                System.Console.WriteLine("No Users found to send the SMS");
                return;
            }

            foreach (var user in uservalues)
            {
                INotification sms = new SMSNotification();
                sms.Message = message;
                sms.Timestamp = DateTime.Now;
                sms.Send(user);
            }
        }

        private void SendEmailMessage()
        {
            System.Console.WriteLine("Please enter the message you want to send as email");
            string message = "";

            while (true)
            {
                message = Console.ReadLine() ?? "";
                if (message == "")
                {
                    System.Console.WriteLine("Please enter the correct details");
                }
                else
                {
                    break;
                }
            }

            var uservalues = users.GetValues();
            if (uservalues == null)
            {
                System.Console.WriteLine("No Users found to send the email");
                return;
            }

            foreach (var user in uservalues)
            {
                INotification email = new EmailNotification();
                email.Message = message;
                email.Timestamp = DateTime.Now;
                email.Send(user);
            }
        }
    }
}