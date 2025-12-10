using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MAUI_Shopping_List.Model.Enum
{
    public enum UnitOfMeasurement
    {
        [Display(Name = "sztuka")] Piece,
        [Display(Name = "kilogram")] Kilogram,
        [Display(Name = "gram")] Gram,
        [Display(Name = "litr")] Liter,      
        [Display(Name = "metr")] Meter,
        [Display(Name = "centymetr")] Centimeter,
        [Display(Name = "mililitr")] Milliliter,
        [Display(Name = "metr sześcienny")] CubicMeter,
        
    }
}
