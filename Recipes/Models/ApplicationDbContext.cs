using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace Recipes.Models
{
	public class ApplicationDbContext : DbContext
	{
        public ApplicationDbContext() : base("name=DefaultConnectio") { }
        public DbSet<Users> Users { get; set; }
        public DbSet<Recipes> Recipes { get; set; }
        public DbSet<Recipe> Recipe { get; set; }
        public DbSet<User> User { get; set; }
        public DbSet<SavedRecipe> Saved { get; set; }
        public DbSet<TriedRecipe> TriedRecipe { get; set; }
        public DbSet<DiscussionBoard> DiscussionBoards { get; set; }
        public DbSet<UserIngredients> UserIngredients { get; set; }
        public DbSet<WeeklyMealPlan> WeeklyMealPlans { get; set; }
    }
}