using System;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;
using Microsoft.Maui.Controls;

namespace MAUI_Shopping_List.Converters
{
    public class EnumToDescriptionConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Enum e)
                return Helpers.EnumTranslator.Translate(e); 

            return value?.ToString() ?? string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string str && targetType.IsEnum)
            {
                
                if (Enum.TryParse(targetType, str, out var result))
                    return result;

                
                foreach (var field in targetType.GetFields(BindingFlags.Public | BindingFlags.Static))
                {
                    var attribute = field.GetCustomAttribute<DisplayAttribute>();
                    var description = attribute?.Name ?? field.Name;

                    if (description == str)
                        return Enum.Parse(targetType, field.Name);
                }
            }
            return Binding.DoNothing;
        }
    }
}
