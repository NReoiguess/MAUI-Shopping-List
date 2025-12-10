using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MAUI_Shopping_List.Model
{
    public class RecipeList
    {
        public required string Name { get; set; }

        public string Description { get; set; } = string.Empty;
        public List<Ingredience> IngrediencesList { get; set; } = new();
    }
}
