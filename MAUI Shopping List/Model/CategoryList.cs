using MAUI_Shopping_List.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace MAUI_Shopping_List.Model
{
    public class CategoryList
    {
        public string NameCategory { get; set; }
        public ObservableCollection<ItemList> ItemLists { get; set; } = new();
    }
}
  


