using MAUI_Shopping_List.Model.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MAUI_Shopping_List.Model
{
    public class Ingredience
    {
        public required string Name { get; set; }
        public UnitOfMeasurement UnitOfMeasurements { get; set; }
        public int Quantity { get; set; }
    }
}
