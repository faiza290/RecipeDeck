using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Recipes.Models
{
	public class DiscussionViewModel
	{
        public Recipe Recipe { get; set; }
        public List<DiscussionBoard> Discussions { get; set; }
        public string NewMessage { get; set; }

    }
}