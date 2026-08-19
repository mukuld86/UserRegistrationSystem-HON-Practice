using UserRegistrationSystem.DataAccessLayer.Models;

namespace DataAccessLayer
{
    public interface IRepository
    {
        public bool AddUser(UserDetail userDetail);
        public bool EditUser(UserDetail userDetail);
        public UserDetail GetUser(int id);
        public List<UserDetail> GetUsersList();

    }
}
