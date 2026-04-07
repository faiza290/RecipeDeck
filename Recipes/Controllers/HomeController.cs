using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Recipes.Models;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Data.Entity;
using Microsoft.Ajax.Utilities;
using System.Dynamic;

namespace Recipes.Controllers
{
    public class HomeController : Controller

    {
        private ApplicationDbContext db = new ApplicationDbContext();
        private static readonly HttpClient client = new HttpClient();


        public ActionResult Index()
        {
            var recipes = db.Users.ToList(); 
            return View(recipes);
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        public async Task<ActionResult> RecipeHomePage()
        {
           
            ViewBag.Message = "Your Recipe Home page.";

            var requestData = new
            {
                recipe_names = Session["Preferences"], 
                ingredients = new List<string> { "garlic", "onion" },
                allergens = new List<string> { "peanuts", "milk" } 
            };


            var json = JsonConvert.SerializeObject(requestData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                HttpResponseMessage response = await client.PostAsync("http://127.0.0.1:5000/recommend", content);
                response.EnsureSuccessStatusCode();  

                string responseData = await response.Content.ReadAsStringAsync();

                var recommendedRecipes = JsonConvert.DeserializeObject<List<Models.Recipes>>(responseData);


                ViewBag.RecommendedRecipes = recommendedRecipes;

                Console.WriteLine(responseData);

            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error calling the Flask API: {ex.Message}";
            }

            return View();
        }
        public ActionResult Edit(int id)
        {
            var user = db.Users.Find(id);
            if (user == null)
            {
                return HttpNotFound();
            }
            return View(user);
        }

        public ActionResult Delete(int id)
        {

            var recipe = db.Users.Find(id);
            if (recipe != null)
            {
                db.Users.Remove(recipe);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult Edit(Users model)
        {

            if (ModelState.IsValid)
            {
                db.Entry(model).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index"); 
            }
            return View(model); 
        }
        public ActionResult MealPlan()
        {
            ViewBag.Message = "Your meal page.";
            int userid = Convert.ToInt32(Session["UserId"]);

            var model = new MealPlannerViewModel
            {
                Recipes = db.Recipe.ToList(),
                WeeklyPlans = db.WeeklyMealPlans
          .Where(w => w.UserID == userid)
          .ToList()
            };

            return View(model);
        }

        [HttpPost]
        public ActionResult MealPlan(string dayOfWeek, string mealType, int recipeId)
        {
            int userid = Convert.ToInt32(Session["UserId"]);
            //int userid = 1;

            var existing = db.WeeklyMealPlans.FirstOrDefault(w =>
                w.UserID == userid &&
                w.DayofWeek == dayOfWeek &&
                w.MealType == mealType);

            if (existing != null)
            {
                existing.RecipeID = recipeId;
            }
            else
            {
                db.WeeklyMealPlans.Add(new WeeklyMealPlan
                {
                    UserID = userid,
                    RecipeID = recipeId,
                    DayofWeek = dayOfWeek,
                    MealType = mealType
                });
            }

            db.SaveChanges();
            return Json(new { success = true });
        }

        public ActionResult RecipePage()
        {
            ViewBag.Message = "Your recipe page.";

            return View();
        }

        [HttpPost]
        public async Task<ActionResult> RecipePage(string RecipeName, string Ingredients,string Image)
        {
            var ingredientList = Ingredients.Split(',').Select(i => i.Trim()).ToList();

            var requestData = new
            {
                recipe_name = RecipeName,
                ingredients = ingredientList
            };

            var json = JsonConvert.SerializeObject(requestData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            using (var client = new HttpClient())
            {
                try
                {
                    HttpResponseMessage response = await client.PostAsync("http://127.0.0.1:5000/enrich", content);
                    response.EnsureSuccessStatusCode();

                    string responseData = await response.Content.ReadAsStringAsync();


                    var enrichedData = JsonConvert.DeserializeObject<dynamic>(responseData);


                    Recipe enrichedRecipe = new Recipe
                    {
                        CookingTime = enrichedData.cooking_time,
                        DifficultyLevel = enrichedData.difficulty_level,
                        MealType = enrichedData.meal_type,
                        Ingredients = Ingredients,
                        StepsToCook = string.Join("|", enrichedData.steps_to_cook),
                        Calories = enrichedData.calories != null ? (int)enrichedData.calories : (int?)null,
                        ImageUrl = Image,
                        RecipeName=RecipeName

                    };

                    return View(enrichedRecipe); 
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error calling enrich API: {ex.Message}");
                    return View("Error"); 
                }
            }
        }

        [HttpPost]
        public ActionResult RecipePage2(int RecipeId)
        {
            ViewBag.Message = "Your recipe page 2.";
            var recipe = db.Recipe.Find(RecipeId);
            return View(recipe);
        }

        [HttpGet]
        public ActionResult DiscussionPage(int recipeId)
        {
            var recipe = db.Recipe.FirstOrDefault(r => r.RecipeID == recipeId);
            if (recipe == null)
            {
                return HttpNotFound();
            }

            var discussions = db.DiscussionBoards
                                .Where(d => d.RecipeID == recipeId)
                                .Include(d => d.User) 
                                .OrderByDescending(d => d.DiscussionBoardId)
                                .ToList();

            var viewModel = new DiscussionViewModel
            {
                Recipe = recipe,
                Discussions = discussions
            };

            return View(viewModel);
        }


        [HttpPost]
        public ActionResult PostComment(int RecipeID, string message)
        {
            int userid = Convert.ToInt32(Session["UserId"]);

            var newMessage = new DiscussionBoard
            {
                RecipeID = RecipeID,
                UserID = userid,
                Message = message
            };

            db.DiscussionBoards.Add(newMessage);
            db.SaveChanges();

            return RedirectToAction("DiscussionPage", new { recipeId = RecipeID });
        }

        public ActionResult DiscussionPage()
        {
            var recipes = db.Recipe.ToList();
            return View(recipes);
        }

        public ActionResult SavedRecipes()
        {
            ViewBag.Message = "Your recipe page.";
            int userid = Convert.ToInt32(Session["UserId"]);

            var savedRecipeIds = db.Saved
                                   .Where(sr => sr.UserId == userid)
                                   .Select(sr => sr.RecipeId)
                                   .ToList();

            var recipes = db.Recipe
                            .Where(r => savedRecipeIds.Contains(r.RecipeID))
                            .ToList();

            return View(recipes);
        }




        [HttpPost]
        public  ActionResult SaveRecipes(Recipe model)

        {
            db.Recipe.Add(model);
            db.SaveChanges();

            int userid = Convert.ToInt32(Session["UserId"]);
            SavedRecipe saved = new SavedRecipe
            {
                UserId = userid,
                RecipeId = model.RecipeID            };

            db.Saved.Add(saved);
            db.SaveChanges();

            return RedirectToAction("SavedRecipes");
        }

        public ActionResult Pref()
        {
            ViewBag.Message = "Your recipe page.";
            return View();
        }
        public ActionResult TriedRecipes()
        {
            ViewBag.Message = "Your recipe page.";
            int userid = Convert.ToInt32(Session["UserId"]);
            var triedRecipeIds = db.TriedRecipe
                                   .Where(sr => sr.UserId == userid)
                                   .Select(sr => sr.RecipeId)
                                   .ToList();
            var recipes = db.Recipe
                            .Where(r => triedRecipeIds.Contains(r.RecipeID))
                            .ToList();
            return View(recipes);
        }
        [HttpPost]
        public ActionResult TriedRecipes(Recipe model)
        {
            db.Recipe.Add(model);
            db.SaveChanges();
            int userid = Convert.ToInt32(Session["UserId"]);
            TriedRecipe tried = new TriedRecipe
            {
                UserId = userid,
                RecipeId = model.RecipeID
            };
            db.TriedRecipe.Add(tried);
            db.SaveChanges();
            return RedirectToAction("TriedRecipes");
        }

        [HttpGet]
        public ActionResult CaloriesDistribution()
        {
            return View("GetCaloriesDistribution");
        }

        [HttpGet]
        public JsonResult GetCaloriesDistribution()
        {
            try
            {
                int? userid = Session["UserId"] as int?;
                System.Diagnostics.Debug.WriteLine($"GetCaloriesDistribution: UserID = {userid ?? -1}");

                if (!userid.HasValue || userid <= 0)
                {
                    System.Diagnostics.Debug.WriteLine("GetCaloriesDistribution: Invalid UserID");
                    return Json(new { success = false, error = "Invalid user session" }, JsonRequestBehavior.AllowGet);
                }

                var mealCalories = db.WeeklyMealPlans
                    .Where(w => w.UserID == userid)
                    .Join(db.Recipe,
                          wmp => wmp.RecipeID,
                          r => r.RecipeID,
                          (wmp, r) => new { wmp.MealType, r.Calories })
                    .GroupBy(x => x.MealType)
                    .Select(g => new
                    {
                        MealType = g.Key,
                        TotalCalories = g.Sum(x => x.Calories ?? 0)
                    })
                    .ToList();

                System.Diagnostics.Debug.WriteLine($"GetCaloriesDistribution: Found {mealCalories.Count} meal types: {string.Join(", ", mealCalories.Select(mc => $"{mc.MealType}: {mc.TotalCalories}"))}");

                if (!mealCalories.Any())
                {
                    System.Diagnostics.Debug.WriteLine("GetCaloriesDistribution: No meal plans found");
                    return Json(new { success = true, data = new List<object> { new { MealType = "No Data", TotalCalories = 0 } } }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { success = true, data = mealCalories }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetCaloriesDistribution: Error - {ex.Message}\n{ex.StackTrace}");
                return Json(new { success = false, error = $"Server error: {ex.Message}" }, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpGet]
        public ActionResult GetGroceryList()
        {
            int userid = Convert.ToInt32(Session["UserId"]);
            System.Diagnostics.Debug.WriteLine($"GetGroceryList: UserID = {userid}");
            if (userid <= 0)
            {
                System.Diagnostics.Debug.WriteLine("GetGroceryList: Invalid UserID");
                dynamic errorItem = new ExpandoObject();
                errorItem.IngredientName = "Error";
                errorItem.MinimumQuantityRequired = "Invalid User ID";
                return View("GetGroceryList", new List<dynamic> { errorItem });
            }

            var requiredIngredients = db.WeeklyMealPlans
                .Where(w => w.UserID == userid)
                .Join(db.Recipe,
                      wmp => wmp.RecipeID,
                      r => r.RecipeID,
                      (wmp, r) => new { wmp, r.Ingredients })
                .Where(x => !string.IsNullOrEmpty(x.Ingredients))
                .Select(x => x.Ingredients)
                .ToList();

            System.Diagnostics.Debug.WriteLine($"GetGroceryList: Found {requiredIngredients.Count} ingredient strings: {string.Join(", ", requiredIngredients)}");

            if (!requiredIngredients.Any())
            {
                System.Diagnostics.Debug.WriteLine("GetGroceryList: No meal plans or ingredients found");
                dynamic noDataItem = new ExpandoObject();
                noDataItem.IngredientName = "No Data";
                noDataItem.MinimumQuantityRequired = "No meal plans or ingredients found";
                return View("GetGroceryList", new List<dynamic> { noDataItem });
            }

     
            var requiredMap = new Dictionary<string, (double Quantity, string Unit)>(StringComparer.OrdinalIgnoreCase);
            foreach (var ingStr in requiredIngredients)
            {
                var ingredients = ingStr.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                       .Select(i => i.Trim())
                                       .Where(i => !string.IsNullOrEmpty(i))
                                       .ToList();

                foreach (var item in ingredients)
                {
               
                    var parts = item.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length < 1)
                        continue;

                    double qty = 1;
                    string unit = "";
                    string name;

                    if (double.TryParse(parts[0].Replace("/", "."), out qty))
                    {
                        if (parts.Length > 1 && IsUnit(parts[1]))
                        {
                            unit = parts[1];
                            name = string.Join(" ", parts.Skip(2)).Trim();
                        }
                        else
                        {
                            name = string.Join(" ", parts.Skip(1)).Trim();
                        }
                    }
                    else
                    {
                        qty = 1;
                        name = item.Trim();
                    }

                    if (string.IsNullOrEmpty(name))
                        continue;

                    name = NormalizeIngredientName(name);

                    if (requiredMap.ContainsKey(name))
                    {
                        var existing = requiredMap[name];
                        if (existing.Unit == unit || string.IsNullOrEmpty(existing.Unit))
                            requiredMap[name] = (existing.Quantity + qty, unit);
                        else
                            System.Diagnostics.Debug.WriteLine($"Unit mismatch for {name}: {existing.Unit} vs {unit}");
                    }
                    else
                    {
                        requiredMap[name] = (qty, unit);
                    }
                }
            }

            System.Diagnostics.Debug.WriteLine($"GetGroceryList: Required ingredients map: {string.Join(", ", requiredMap.Select(kv => $"{kv.Key}: {kv.Value.Quantity} {kv.Value.Unit}"))}");

            var userIngredients = db.UserIngredients
                .Where(u => u.UserID == userid)
                .ToList();

            System.Diagnostics.Debug.WriteLine($"GetGroceryList: User ingredients: {string.Join(", ", userIngredients.Select(ui => $"{ui.IngredientName}: {ui.quantity}"))}");

            var groceryList = new List<dynamic>();
            foreach (var req in requiredMap)
            {
                var userItem = userIngredients
                    .FirstOrDefault(ui => ui.IngredientName != null &&
                                          NormalizeIngredientName(ui.IngredientName).Equals(req.Key, StringComparison.OrdinalIgnoreCase));

                bool needsItem = true;
                if (userItem != null)
                {
                    bool isExpired = userItem.expirydate.HasValue && userItem.expirydate.Value < DateTime.Now;
                    bool hasEnough = false;

                    if (!string.IsNullOrEmpty(userItem.quantity))
                    {
                        var userQtyParts = userItem.quantity.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                        if (userQtyParts.Length > 0 && double.TryParse(userQtyParts[0].Replace("/", "."), out double userQty))
                        {
                            string userUnit = userQtyParts.Length > 1 ? userQtyParts[1] : "";
                            hasEnough = userUnit == req.Value.Unit && userQty >= req.Value.Quantity;
                        }
                    }

                    needsItem = isExpired || !hasEnough;
                }

                if (needsItem)
                {
                    dynamic item = new ExpandoObject();
                    item.IngredientName = req.Key;
                    item.MinimumQuantityRequired = $"{req.Value.Quantity} {req.Value.Unit}".Trim();
                    groceryList.Add(item);
                }
            }

            System.Diagnostics.Debug.WriteLine($"GetGroceryList: Final grocery list: {string.Join(", ", groceryList.Select(g => $"{g.IngredientName}: {g.MinimumQuantityRequired}"))}");

            if (!groceryList.Any())
            {
                System.Diagnostics.Debug.WriteLine("GetGroceryList: Grocery list is empty");
                dynamic noItemsItem = new ExpandoObject();
                noItemsItem.IngredientName = "No Items";
                noItemsItem.MinimumQuantityRequired = "All ingredients are sufficient or expired";
                groceryList.Add(noItemsItem);
            }

            return View("GetGroceryList", groceryList);
        }

        private bool IsUnit(string str)
        {
            var units = new[] { "cup", "cups", "tbsp", "tsp", "oz", "g", "grams", "kg", "lb", "lbs", "ml", "liter", "liters" };
            return units.Contains(str.ToLower());
        }

        private string NormalizeIngredientName(string name)
        {
            if (string.IsNullOrEmpty(name))
                return name;

            var normalized = name.ToLower().Trim();
            var prefixes = new[] { "fresh", "dried", "chopped", "minced", "sliced" };
            foreach (var prefix in prefixes)
            {
                if (normalized.StartsWith(prefix + " "))
                    normalized = normalized.Substring(prefix.Length).Trim();
            }

            return normalized;
        }
    }
}