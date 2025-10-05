using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UserCrudAjaxMvc.Models;

namespace UserCrudAjaxMvc.Controllers
{
    public class HomeController : Controller
    {
        private UserDbContext db = new UserDbContext();

        // Main view
        public ActionResult Index()
        {
            return View();
        }

        // GET all users
        public JsonResult GetUsers()
        {
            var data = db.UserRegistrations
                .OrderByDescending(u => u.UserId)
                .ToList();
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        // ADD new user
        [HttpPost]
        public JsonResult AddUser(UserRegistration user)
        {
            if (ModelState.IsValid)
            {
                db.UserRegistrations.Add(user);
                db.SaveChanges();
                return Json(new { success = true, message = "User added successfully!" });
            }
            return Json(new { success = false, message = "Invalid data" });
        }

        // UPDATE existing user
        [HttpPost]
        public JsonResult UpdateUser(UserRegistration user)
        {
            var existing = db.UserRegistrations.Find(user.UserId);
            if (existing != null)
            {
                existing.FirstName = user.FirstName;
                existing.LastName = user.LastName;
                existing.Email = user.Email;
                existing.Mobile = user.Mobile;
                existing.Address = user.Address;
                existing.Gender = user.Gender;
                existing.Sports = user.Sports;
                existing.DOB = user.DOB;
                existing.Country = user.Country;

                db.SaveChanges();
                return Json(new { success = true, message = "User updated successfully!" });
            }
            return Json(new { success = false, message = "User not found!" });
        }

        // DELETE user
        [HttpPost]
        public JsonResult DeleteUser(int id)
        {
            var user = db.UserRegistrations.Find(id);
            if (user != null)
            {
                db.UserRegistrations.Remove(user);
                db.SaveChanges();
                return Json(new { success = true, message = "User deleted successfully!" });
            }
            return Json(new { success = false, message = "User not found!" });
        }
    }
}
