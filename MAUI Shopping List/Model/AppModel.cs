using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MAUI_Shopping_List.Model
{
    public class AppModel
    {
        public List<CategoryList> Categories { get; set; } = new();
        public List<RecipeList> Recipes { get; set; } = new();
        public List<MyList> ShoppingList { get; set; } = new();
    }
}
