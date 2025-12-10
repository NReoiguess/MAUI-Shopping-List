using MAUI_Shopping_List.Helpers;
using MAUI_Shopping_List.Model;
using MAUI_Shopping_List.Model.Enum;
using MAUI_Shopping_List.Services;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace MAUI_Shopping_List.ViewModels
{
    public class CategoryItemViewModel : BaseViewModel
    {
        private readonly DataService _dataService = new();

        public CategoryList Category { get; }

        public string NameCategory => Category.NameCategory;
        public ObservableCollection<ItemList> ItemLists => Category.ItemLists;

    
        private string _newProductName;
        public string NewProductName
        {
            get => _newProductName;
            set => SetProperty(ref _newProductName, value);
        }

        public List<UnitOption> Units { get; } = new()
        {
            new UnitOption { Value = UnitOfMeasurement.Piece, DisplayName = EnumTranslator.Translate(UnitOfMeasurement.Piece)},
            new UnitOption { Value = UnitOfMeasurement.Kilogram, DisplayName = EnumTranslator.Translate(UnitOfMeasurement.Kilogram)},
            new UnitOption { Value = UnitOfMeasurement.Liter, DisplayName = EnumTranslator.Translate(UnitOfMeasurement.Liter)},
            new UnitOption { Value = UnitOfMeasurement.Gram, DisplayName = EnumTranslator.Translate(UnitOfMeasurement.Gram)},
            new UnitOption { Value = UnitOfMeasurement.Milliliter, DisplayName = EnumTranslator.Translate(UnitOfMeasurement.Milliliter)},
            new UnitOption { Value = UnitOfMeasurement.Centimeter, DisplayName = EnumTranslator.Translate(UnitOfMeasurement.Centimeter)},
            new UnitOption { Value = UnitOfMeasurement.CubicMeter, DisplayName = EnumTranslator.Translate(UnitOfMeasurement.CubicMeter)}
        };

        private UnitOption _selectedUnit;
        public UnitOption SelectedUnit
        {
            get => _selectedUnit;
            set => SetProperty(ref _selectedUnit, value);
        }

        public ICommand AddProductCommand { get; }
        public ICommand RemoveProductCommand { get; }

        public CategoryItemViewModel(CategoryList category)
        {
            Category = category;
            SelectedUnit = Units.First();

            AddProductCommand = new Command(AddProduct);
            RemoveProductCommand = new Command<ItemList>(RemoveProduct);
        }

        private void AddProduct()
        {
            if (string.IsNullOrWhiteSpace(NewProductName)) return;

            var newItem = new ItemList
            {
                Id = ItemLists.Count + 1,
                NameProduct = NewProductName,
                UnitOfMeasurements = SelectedUnit.Value
            };

            ItemLists.Add(newItem);
            SaveChanges();

           
            NewProductName = string.Empty;
            SelectedUnit = Units.First();
        }

        private void RemoveProduct(ItemList item)
        {
            if (item != null)
            {
                ItemLists.Remove(item);
                SaveChanges();
            }
        }

        private void SaveChanges()
        {
            var appModel = _dataService.Load();

            var categoryInModel = appModel.Categories.FirstOrDefault(c => c.NameCategory == Category.NameCategory);
            if (categoryInModel != null)
            {
                categoryInModel.ItemLists = new ObservableCollection<ItemList>(ItemLists);
            }
            else
            {
                appModel.Categories.Add(new CategoryList
                {
                    NameCategory = Category.NameCategory,
                    ItemLists = new ObservableCollection<ItemList>(ItemLists)
                });
            }

            _dataService.Save(appModel);
        }
    }

    public class UnitOption
    {
        public UnitOfMeasurement Value { get; set; }
        public string DisplayName { get; set; }
    }
}
