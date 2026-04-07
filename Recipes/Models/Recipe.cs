using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Recipes.Models
{
	public class Recipe
	{
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RecipeID { get; set; }

        public string RecipeName { get; set; }
        public int CookingTime { get; set; }
        public string DifficultyLevel { get; set; }
        public string MealType { get; set; }
        public string Ingredients { get; set; }
        public string StepsToCook { get; set; }
        public int? Calories { get; set; }
        public string ImageUrl { get; set; }
    }
}