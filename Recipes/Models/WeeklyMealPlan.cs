using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Recipes.Models
{
	public class WeeklyMealPlan
	{
        public int WeeklyMealPlanID { get; set; }
        public int UserID { get; set; }
        public int RecipeID { get; set; }
        public string DayofWeek { get; set; }
        public string MealType { get; set; }
        public virtual Recipe Recipe { get; set; }
        public virtual User User { get; set; }
    }
}