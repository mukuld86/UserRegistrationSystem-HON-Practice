using UserRegistrationSystem.DataAccessLayer.Models;
using UserRegistrationSystem.DataAccessLayer;

namespace DataAccessLayer
{
    public class Repository : IRepository
    {
        private readonly UserDetailDbContext _dbContext;
        public Repository(UserDetailDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public bool AddUser(UserDetail userDetail)
        {
            try
            {
                _dbContext.UserDetails.Add(userDetail);
                _dbContext.SaveChanges();
                return true;
            }
            catch(Exception ) 
            {
                    return false;
            }
        }

        public bool EditUser(UserDetail userDetail)
        {
            try
            {
                _dbContext.UserDetails.Update(userDetail);
                _dbContext.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public UserDetail GetUser(int id)
        {
            try
            {
                return _dbContext.UserDetails.Find(id);
            }
            catch( Exception)
            {
                return null;
            }
        }

        public List<UserDetail> GetUsersList()
        {
            try
            {
                return _dbContext.UserDetails.ToList();
            }
            catch (Exception)
            {
                return new List<UserDetail>();
            }
        }
    }
}
