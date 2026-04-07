using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Recipes.Models
{
	public class DiscussionBoard
	{
        public int DiscussionBoardId { get; set; }
        public int RecipeID { get; set; }
        public int UserID { get; set; }
        public string Message { get; set; }

        public virtual Recipe Recipe { get; set; }
        public virtual User User { get; set; }
    }
}