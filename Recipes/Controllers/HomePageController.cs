using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using Recipes.Models;

namespace Recipes.Controllers
{
    public class HomePageController : Controller
    {
        private readonly ApplicationDbContext db = new ApplicationDbContext();

        [HttpGet]
        public ActionResult Homepage()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "User");
            }
            return View();
        }

        [HttpGet]
        public ActionResult AlfredoPage()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "User");
            }
            ViewBag.Title = "Fettuccine Alfredo";
            return View();
        }

        [HttpGet]
        public ActionResult Recipes()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "User");
            }
            return RedirectToAction("RecipeHomePage", "Home");
        }

        [HttpGet]
        public ActionResult IngredientInventory()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "User");
            }

            int userId = Convert.ToInt32(Session["UserId"]);
            var currentDate = DateTime.Now.Date;

            var ingredientsQuery = db.UserIngredients
                .Where(u => u.UserID == userId);

            ViewBag.AboutToExpire = ingredientsQuery
                .Where(i => i.expirydate.HasValue && DbFunctions.DiffDays(currentDate, i.expirydate.Value) <= 7 && i.expirydate.Value >= currentDate)
                .OrderBy(i => i.expirydate)
                .ToList();

            const decimal lowStockThreshold = 100;
            ViewBag.LowInStock = ingredientsQuery
                .AsEnumerable()
                .Where(i =>
                {
                    if (string.IsNullOrWhiteSpace(i.quantity))
                        return false;

                    string numericPart = new string(i.quantity
                        .TakeWhile(c => char.IsDigit(c) || c == '.')
                        .ToArray());

                    return decimal.TryParse(numericPart, out decimal quantityValue) && quantityValue <= lowStockThreshold;
                })
                .OrderBy(i => i.IngredientName)
                .ToList();

            ViewBag.AllIngredients = ingredientsQuery
                .OrderBy(i => i.IngredientName)
                .ToList();

            return View();
        }

        [HttpGet]
        public ActionResult AddIngredient()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "User");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddIngredient(UserIngredients newIngredient)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "User");
            }

            if (ModelState.IsValid)
            {
                int userId = Convert.ToInt32(Session["UserId"]);
                newIngredient.UserID = userId;

                int maxIngredientID = db.UserIngredients.Any()
                    ? db.UserIngredients.Max(ui => ui.IngredientID)
                    : 0;
                newIngredient.IngredientID = maxIngredientID + 1;

                db.UserIngredients.Add(newIngredient);
                db.SaveChanges();

                return RedirectToAction("IngredientInventory");
            }

            return View(newIngredient);
        }

        [HttpGet]
        public ActionResult UpdateIngredient()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "User");
            }

            int userId = (int)Session["UserId"];
            var ingredients = db.UserIngredients.Where(i => i.UserID == userId).ToList();
            ViewBag.IngredientList = new SelectList(ingredients, "IngredientID", "IngredientName");

            return View(new UserIngredients());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateIngredient(UserIngredients model)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "User");
            }

            if (ModelState.IsValid)
            {
                var ingredient = db.UserIngredients.Find(model.IngredientID);
                if (ingredient != null)
                {
                    ingredient.quantity = model.quantity;
                    ingredient.expirydate = model.expirydate;
                    db.Entry(ingredient).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("IngredientInventory");
                }
                else
                {
                    ModelState.AddModelError("IngredientID", "Selected ingredient not found.");
                }
            }

            int userId = (int)Session["UserId"];
            ViewBag.IngredientList = new SelectList(db.UserIngredients.Where(i => i.UserID == userId).ToList(), "IngredientID", "IngredientName", model.IngredientID);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteIngredient(int? id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "User");
            }

            if (!id.HasValue)
            {
                TempData["Error"] = "No ingredient selected for deletion.";
                return RedirectToAction("UpdateIngredient");
            }

            var ingredient = db.UserIngredients.Find(id.Value);
            if (ingredient != null)
            {
                db.UserIngredients.Remove(ingredient);
                db.SaveChanges();
            }
            else
            {
                TempData["Error"] = "Ingredient not found.";
            }

            return RedirectToAction("IngredientInventory");
        }

        [HttpGet]
        public ActionResult MealPlan()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "User");
            }
            return RedirectToAction("MealPlan", "Home");
        }

        [HttpGet]
        public ActionResult GenerateGroceryList()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "User");
            }
            return RedirectToAction("GetGroceryList", "Home");
        }
    }
}