using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MAUI_Shopping_List.Model.Enum
{
    public enum ItemOrigin
    {
        [Display(Name = "Moje")] MyOwn,
        [Display(Name = "Importowane")] Imported
    }
}
