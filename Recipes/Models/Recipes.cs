using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;


namespace Recipes.Models
{
    //public class Recipes
    //{
    //    [Key]  // Marks RecipeID as the primary key
    //    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]  // Auto-increment for RecipeID
    //    public int RecipeID { get; set; }
    //    public string RecipeName { get; set; }  

    //    public string CookingTime { get; set; } 
    //    public string DifficultyLevel { get; set; }  
    //    public string MealType { get; set; }
    //    public List<string> Ingredients { get; set; }
    //    public string StepsToCook { get; set; } 
    //    public int Calories { get; set; }  
    //    public  string ImageUrl { get; set; }
    //}

    public class Recipes
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RecipeID { get; set; }

        public string ImageUrl { get; set; }
        public List<string> Ingredients { get; set; }
        public string RecipeName { get; set; }
    }

}

