using SNS.Interfaces;
using SNS.Repositories;
using SNS.Services;

namespace SNS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            UserRepository users = new UserRepository();
            INotificationService service = new NotificationService(users);
            IUserService userService = new UserService(users);

            while (true)
            {
                Console.WriteLine("\n1. Perform CRUD on UserList");
                Console.WriteLine("2. Send Notification");
                Console.WriteLine("3. Exit");

                int choice;
                while (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Enter valid number");
                }

                if (choice == 1)
                {
                    while(true)
                    {
                        System.Console.WriteLine("\n1. Create a User");
                        System.Console.WriteLine("2. Get a User through id");
                        System.Console.WriteLine("3. Get all the Users");
                        System.Console.WriteLine("4. Update a User through id");
                        System.Console.WriteLine("5. Delete a User");
                        System.Console.WriteLine("6. Exit");
                        int userChoice;
                        while(!int.TryParse(Console.ReadLine(), out userChoice))
                        {
                            Console.WriteLine("Enter valid number");
                        }
                        if (userChoice == 1)
                        {
                            userService.CreateUser();
                        }
                        else if (userChoice == 2)
                        {
                            System.Console.WriteLine("Enter an id to get the User details");
                            int id;
                            while(!int.TryParse(Console.ReadLine(), out id))
                            {
                                Console.WriteLine("Enter valid number");
                            }
                            userService.GetUser(id);
                        }
                        else if (userChoice == 3)
                        {
                            userService.GetAllUsers();
                        }
                        else if (userChoice == 4)
                        {
                            System.Console.WriteLine("Enter an id to get the User details");
                            int id;
                            while(!int.TryParse(Console.ReadLine(), out id))
                            {
                                Console.WriteLine("Enter valid number");
                            }
                            userService.UpdateUser(id);
                        }
                        else if (userChoice == 5)
                        {
                            System.Console.WriteLine("Enter an id to get the User details");
                            int id;
                            while(!int.TryParse(Console.ReadLine(), out id))
                            {
                                Console.WriteLine("Enter valid number");
                            }
                            userService.DeleteUser(id);
                        }
                        else if (userChoice == 6)
                        {
                            break;
                        }
                    }
                }
                else if (choice == 2)
                {
                    service.SendMessage();
                }
                else if (choice == 3)
                {
                    break;
                }
            }
        }
    }
}