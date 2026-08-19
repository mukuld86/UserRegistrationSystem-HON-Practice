using UserRegistrationSystem.DataAccessLayer.Models;

namespace UserRegistrationSystem.ServiceLayer
{
    public interface IUserService
    {
        bool AddUser(UserDetail userDetail);
        bool EditUser(UserDetail userDetail);
        UserDetail GetUser(int id);
        List<UserDetail> GetUsersList();
    }
}
