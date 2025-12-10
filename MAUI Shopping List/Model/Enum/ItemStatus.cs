using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MAUI_Shopping_List.Model.Enum
{
    public enum ItemStatus
    {
        [Display(Name = "Trzeba kupić")] MustBuy,
        [Display(Name = "Można kupić")] OptionallyBuy,
        [Display(Name = "Już kupione")] Bought
    }
}
