using UserRegistrationSystem.ServiceLayer;
using Microsoft.AspNetCore.Mvc;
using UserRegistrationSystem.DataAccessLayer.Models;
using UserRegistrationSystem.PresentationLayer.Models;

namespace UserRegistrationSystem.PresentationLayer.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }
        public IActionResult Index()
        {
            List<UserDetail> userDetails = _userService.GetUsersList();
            List<User> users = new List<User>();
            foreach(UserDetail userdetail in userDetails)
            {
                User user = new User();
                user.Id = userdetail.Id;
                user.FirstName = userdetail.FirstName;
                user.LastName = userdetail.LastName;
                user.EmailId = userdetail.EmailId;
                user.Password = userdetail.Password;
                user.IsActive = userdetail.IsActive;
                users.Add(user);
            }

            return View(users);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(User user)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    UserDetail userDetail = new UserDetail();
                    
                    userDetail.FirstName = user.FirstName;
                    userDetail.LastName = user.LastName;
                    userDetail.EmailId = user.EmailId;
                    userDetail.Password = user.Password;
                    userDetail.IsActive = user.IsActive;

                    bool result = _userService.AddUser(userDetail);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                }
                return View(user);
            }
            catch (Exception)
            {
                return View(user);
            }
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            UserDetail userDetail = _userService.GetUser(id);
            if (userDetail == null)
            {
                return NotFound();
            }
            User user = new User();
            user.Id = userDetail.Id;
            user.FirstName = userDetail.FirstName;
            user.LastName = userDetail.LastName;
            user.EmailId = userDetail.EmailId;
            user.Password = userDetail.Password;
            user.IsActive = userDetail.IsActive;
            return View(user);
        }
        [HttpPost]
        public IActionResult Edit(User user)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    UserDetail userDetail = new UserDetail();

                    userDetail.Id = user.Id;
                    userDetail.FirstName = user.FirstName;
                    userDetail.LastName = user.LastName;
                    userDetail.EmailId = user.EmailId;
                    userDetail.Password = user.Password;
                    userDetail.IsActive = user.IsActive;

                    bool result = _userService.EditUser(userDetail);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                }
                return View(user);
            }
            catch (Exception)
            {
                return View(user);
            }
        }
    }
}
