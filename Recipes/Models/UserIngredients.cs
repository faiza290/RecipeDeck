using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Recipes.Models
{
    public class UserIngredients
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IngredientID { get; set; }
        public Nullable<int> UserID { get; set; }
        public string IngredientName { get; set; }
        public string quantity { get; set; }
        public Nullable<System.DateTime> expirydate { get; set; }

        public virtual User User { get; set; }
    }
}