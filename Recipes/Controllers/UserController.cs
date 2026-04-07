using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Recipes.Models;

namespace Recipes.Controllers
{
    public class UserController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(User user)
        {
            if (ModelState.IsValid)
            {
                var existinguser = db.User.FirstOrDefault(u => u.Email == user.Email && u.Password == user.Password);
                if (existinguser != null)
                {
                    Session["UserId"] = existinguser.UserID;
                    Session["Username"] = existinguser.UserName;
                    return RedirectToAction("Homepage", "HomePage");
                }
                else
                {
                    ModelState.AddModelError("", "Invalid username or password.");
                }
            }
            return View();
        }

        [HttpGet]
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Login", "User");
        }

        [HttpGet]
        public ActionResult Signup()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SignUp(User model)
        {
            if (ModelState.IsValid)
            {
                if (model.Password != Request.Form["ConfirmPassword"])
                {
                    ModelState.AddModelError("ConfirmPassword", "Passwords do not match.");
                    return View(model);
                }
                var user = new User
                {
                    UserName = model.UserName,
                    Email = model.Email,
                    Password = model.Password
                };
                db.User.Add(user);
                db.SaveChanges();
                Session["UserId"] = user.UserID;
                Session["UserName"] = user.UserName;
                return RedirectToAction("Preferences");
            }
            return View(model);
        }
        [HttpGet]
        public ActionResult Preferences()
        {
            int userId = Convert.ToInt32(Session["UserId"]);
            var user = db.User.FirstOrDefault(u => u.UserID == userId);
            if (user != null)
            {
                var allPrefs = (user.Preferences ?? "").Split(',');
                var selectedPreferences = allPrefs.Where(p => p != "A").ToArray();
                var selectedAllergens = allPrefs.Where(p => p == "A" || !string.IsNullOrEmpty(p)).SkipWhile(p => p != "A").Skip(1).ToArray();
                ViewBag.SelectedPreferences = selectedPreferences;
                ViewBag.SelectedAllergens = selectedAllergens;
                ViewBag.UserName = Session["UserName"];
                return View();
            }
            else
            {
                return RedirectToAction("Login");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Preferences(string[] dietarypreferences, string[] allergens)
        {
            int userid = Convert.ToInt32(Session["UserId"]);
            var user = db.User.FirstOrDefault(x => x.UserID == userid);
            if (user != null)
            {
                List<string> combined = new List<string>();
                if (dietarypreferences != null)
                    combined.AddRange(dietarypreferences);
                if (combined.Any() && allergens != null)
                    combined.Add("A");
                if (allergens != null)
                    combined.AddRange(allergens);
                string finalpreferences = string.Join(",", combined);
                user.Preferences = finalpreferences;
                db.SaveChanges();
                Session["Preferences"] = finalpreferences;
                return RedirectToAction("Homepage","HomePage");
            }
            return RedirectToAction("Login");
        }


        [HttpGet]
        public ActionResult Profile()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login");
            }

            int userId = Convert.ToInt32(Session["UserId"]);
            using (var db = new ApplicationDbContext())
            {
                var user = db.User.FirstOrDefault(u => u.UserID == userId);
                if (user != null)
                {
                    ViewBag.UserName = Session["UserName"];
                    var preferences = (user.Preferences ?? "").Split(',').Where(p => !string.IsNullOrEmpty(p)).ToList();
                    var dietaryOptions = new List<string> { "Vegetarian", "Vegan", "Pescatarian", "Keto", "Paleo", "Gluten-Free", "Dairy-Free", "Nut-Free", "Kosher", "Low-Carb", "Low-Fat", "High-Protein", "Low-Sodium", "Diabetic-Friendly" };
                    var allergenOptions = new List<string> { "Peanuts", "Tree Nuts", "Dairy", "Eggs", "Gluten/Wheat", "Fish", "Soy", "Sesame", "Mustard", "Corn", "Celery" };
                    ViewBag.DietaryPreferences = preferences.Where(p => dietaryOptions.Contains(p)).ToList();
                    ViewBag.Allergens = preferences.Where(p => allergenOptions.Contains(p)).ToList();
                    return View();
                }
            }
            return RedirectToAction("Login");
        }

    }
}