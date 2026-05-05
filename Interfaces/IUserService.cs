using SNS.Models;

namespace SNS.Interfaces
{
    internal interface IUserService
    {
        public User CreateUser();
        public void GetUser(int id);
        public void GetAllUsers();
        public void UpdateUser(int id);
        public void DeleteUser(int id);
    }
}