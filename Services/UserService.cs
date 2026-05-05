using SNS.Interfaces;
using SNS.Models;
using SNS.Repositories;

namespace SNS.Services
{
    internal class UserService : IUserService
    {
        // int id = 0;

        private readonly UserRepository users;

        public UserService(UserRepository userRepository)
        {
            users = userRepository;
        }

        public User CreateUser()
        {
            User user = TakeUserDetails();
            user = users.Create(user);
            // user.Id = (++id);
            // users.Add(user);
            return user;
        }

        public void GetUser(int id)
        {
            var user = users.Get(id);
            if (user == null)
            {
                System.Console.WriteLine("No user found with this id");
                return;
            }
            System.Console.WriteLine(user);
        }

        public void GetAllUsers()
        {
            var uservalues = users.GetValues();
            if (uservalues == null)
            {
                System.Console.WriteLine("No users found");
                return;
            }
            System.Console.WriteLine($"{uservalues.Count} entries found");
            foreach (var user in uservalues)
            {
                System.Console.WriteLine("---------------------");
                System.Console.WriteLine(user);
                System.Console.WriteLine("---------------------");
            }
        }

        public void UpdateUser(int id)
        {
            var existingUser = users.Get(id);

            if (existingUser == null)
            {
                Console.WriteLine("User id not found");
                return;
            }

            Console.WriteLine("Enter new details:");
            User user = TakeUserDetails();
            user.Id = id;
            var userUpdate = users.Update(id, user);
            if (userUpdate == null)
            {
                System.Console.WriteLine("User id not found");
                return;
            }
            System.Console.WriteLine("User updated successfully");
            System.Console.WriteLine(userUpdate);
        }

        public void DeleteUser(int id)
        {
            var user = users.Delete(id);
            if (user == null)
            {
                System.Console.WriteLine("No records found");
                return;
            }
            System.Console.WriteLine($"Deleted record {user}");
        }

        private User TakeUserDetails()
        {
            User user = new User();

            System.Console.WriteLine("Please enter your FirstName");
            while (true)
            {
                string input = Console.ReadLine() ?? "";
                if (input == "")
                {
                    System.Console.WriteLine("Please enter the correct details");
                }
                else
                {
                    user.FirstName = input;
                    break;
                }
            }

            System.Console.WriteLine("Please enter your LastName");
            while (true)
            {
                string input = Console.ReadLine() ?? "";
                if (input == "")
                {
                    System.Console.WriteLine("Please enter the correct details");
                }
                else
                {
                    user.LastName = input;
                    break;
                }
            }

            System.Console.WriteLine("Please enter your emailaddress");
            while (true)
            {
                string input = Console.ReadLine() ?? "";
                if (input == "")
                {
                    System.Console.WriteLine("Please enter the correct details");
                }
                else
                {
                    user.Email = input;
                    break;
                }
            }

            System.Console.WriteLine("Please enter your PhoneNumber");
            while (true)
            {
                string input = Console.ReadLine() ?? "";
                if (input == "")
                {
                    System.Console.WriteLine("Please enter the correct details");
                }
                else
                {
                    user.Phone = input;
                    break;
                }
            }

            return user;
        }
    }
}