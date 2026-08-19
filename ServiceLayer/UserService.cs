using DataAccessLayer;
using UserRegistrationSystem.DataAccessLayer.Models;

namespace UserRegistrationSystem.ServiceLayer
{
    public class UserService : IUserService
    {
        private readonly IRepository _repository;
        public UserService(IRepository repository)
        {
            _repository = repository;
        }
        public bool AddUser(UserDetail userDetail)
        {
            return _repository.AddUser(userDetail);
        }

        public bool EditUser(UserDetail userDetail)
        {
            return _repository.EditUser(userDetail);
        }

        public UserDetail GetUser(int id)
        {
            return _repository.GetUser(id);
        }

        public List<UserDetail> GetUsersList()
        {
            return _repository.GetUsersList();
        }
    }
}
