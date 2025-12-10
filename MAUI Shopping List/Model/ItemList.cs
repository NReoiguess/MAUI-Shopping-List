using MAUI_Shopping_List.Model.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MAUI_Shopping_List.Model
{
    public class ItemList
    {
        public int Id { get; set; }
        public required string NameProduct { get; set; }
        public UnitOfMeasurement UnitOfMeasurements { get; set; }


    }
  

}
