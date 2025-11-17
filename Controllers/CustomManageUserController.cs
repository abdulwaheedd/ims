using IMS.Data;
using IMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;

namespace IMS.Controllers
{
    [Authorize]
    public class CustomManageUserController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<PMSUser> _userManager;
        private readonly IHostingEnvironment environment;
        public CustomManageUserController(ApplicationDbContext context, UserManager<PMSUser> sysuser, IHostingEnvironment environment) // will be passed by dependency injection.
        {
            _context = context;
            _userManager = sysuser;
            this.environment = environment;
        }
        public IActionResult Index()
        {
            //if (User.Identity.Name != "admin")
            //{

            //}
            var users = _context.Users.ToList();
            return View(users);
        }
        [HttpGet]
        public IActionResult Profile(string id)
        {
            var users = _context.Users.Where(u => u.Id.Equals(id)).FirstOrDefault();
            UserViewModel uvm = new UserViewModel
            {
                UserId = users.Id,
                FirstName = users.FirstName,
                LastName = users.LastName,
                PhotoPath = users.PhotoPath,
            };
            return View(uvm);
        }
        [HttpPost]
        public IActionResult Profile(UserViewModel uvm)
        {
            string errMessage = "";
            var uploadDir = "";
            var fileName = "";
            var filepath = "";
            try
            {
                if (uvm.ProfilePic != null)
                {
                    if (uvm.PhotoPath != null && uvm.PhotoPath != "")
                    {
                        var fpath = Path.Combine(environment.WebRootPath, "ProfilePic", uvm.PhotoPath);
                        System.IO.File.Delete(fpath);
                    }
                    //uploadDir = "ProfilePic";
                    uploadDir = Path.Combine(environment.WebRootPath, "ProfilePic");
                    fileName = Guid.NewGuid().ToString() + "_" + uvm.ProfilePic.FileName;
                    filepath = Path.Combine(uploadDir, fileName);
                    UploadFile(uvm.ProfilePic, filepath);
                    uvm.PhotoPath = fileName;
                }
                var user = _context.Users.Where(u => u.Id.Equals(uvm.UserId)).FirstOrDefault();
                user.FirstName = uvm.FirstName;
                user.LastName = uvm.LastName;
                user.PhotoPath = uvm.PhotoPath;
                user.PasswordHash = _userManager.PasswordHasher.HashPassword(user, uvm.Password);
                _context.Users.Update(user);
                errMessage = "User Profile has been updated";
                _context.SaveChanges();
                TempData["ErrorMessage"] = errMessage;
                ModelState.AddModelError("", errMessage);
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                    TempData["ErrorMessage"] = " Error Info : " + ex.InnerException.Message;
                else
                    TempData["ErrorMessage"] = " Error Info : " + ex.Message;

            }

            return Redirect("/CustomManageUser/Profile/" + uvm.UserId);
        }
        public IActionResult Edit(string id)
        {
            var users = _context.Users.Where(u => u.Id.Equals(id)).FirstOrDefault();
            UserViewModel uvm = new UserViewModel
            {
                UserId = users.Id,
                FirstName = users.FirstName,
                LastName = users.LastName,
                UserRole = users.UserRole,
                Username = users.UserName,
                EmployeeId = users.EmployeeId,
                Email = users.Email
            };
            return View(uvm);
        }
        [HttpPost]
        public IActionResult Edit(UserViewModel uvm)
        {
            var user = _context.Users.Where(u => u.Id.Equals(uvm.UserId)).FirstOrDefault();
            user.FirstName = uvm.FirstName;
            user.LastName = uvm.LastName;
            user.UserRole = uvm.UserRole;
            user.Email = uvm.Email;
            user.EmployeeId = uvm.EmployeeId;
            user.NormalizedEmail = uvm.Email.ToUpper();
            user.UserName = uvm.Username;
            user.NormalizedUserName = uvm.Username.ToUpper();
            user.PasswordHash = _userManager.PasswordHasher.HashPassword(user, uvm.Password);
            _context.Users.Update(user);
            _context.SaveChanges();
            return RedirectToAction("Index", "CustomManageUser");
        }
        public IActionResult Delete(string id)
        {
            var users = _context.Users.Where(u => u.Id.Equals(id)).FirstOrDefault();
            UserViewModel uvm = new UserViewModel
            {
                UserId = users.Id,
                FirstName = users.FirstName,
                LastName = users.LastName,
                UserRole = users.UserRole,
                Username = users.UserName,
                Email = users.Email
            };
            return View(uvm);
        }
        [HttpPost]
        public IActionResult Delete(UserViewModel uvm)
        {
            var user = _context.Users.Where(u => u.Id.Equals(uvm.UserId)).FirstOrDefault();
            _context.Users.Remove(user);
            _context.SaveChanges();
            return RedirectToAction("Index", "CustomManageUser");
        }
        public void UploadFile(IFormFile file, string path)
        {
            FileStream stream = new FileStream(path, FileMode.Create);
            file.CopyTo(stream);
            stream.Close();
        }
    }
}
