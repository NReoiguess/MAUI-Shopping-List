using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using MAUI_Shopping_List.Model.Enum;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Xaml;

namespace MAUI_Shopping_List.Model
{
    public class MyList
    {
        public int Id { get; set; }
        public required string NameProduct { get; set; }
        public UnitOfMeasurement UnitOfMeasurements { get; set; }
        public int Quantity { get; set; } = 0;
        public ItemStatus ItemStatus { get; set; }
        public ShopName ShopName { get; set; }

        public ItemOrigin Origin { get; set; } = ItemOrigin.MyOwn;
    }

}
