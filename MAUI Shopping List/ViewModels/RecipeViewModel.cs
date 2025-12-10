using MAUI_Shopping_List.Model;
using MAUI_Shopping_List.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace MAUI_Shopping_List.ViewModels
{
    public class RecipeViewModel : BaseViewModel
    {
        private readonly DataService _dataService = new();

       
        public ObservableCollection<RecipeList> Recipes { get; } = new();
        public ObservableCollection<RecipeList> FilteredRecipes { get; } = new();
        public ObservableCollection<ItemList> DefinedProducts { get; } = new();

        
        public ObservableCollection<Model.Enum.UnitOfMeasurement> Units { get; } =
            new ObservableCollection<Model.Enum.UnitOfMeasurement>(
                Enum.GetValues(typeof(Model.Enum.UnitOfMeasurement)).Cast<Model.Enum.UnitOfMeasurement>());

        private Model.Enum.UnitOfMeasurement _selectedUnit = Model.Enum.UnitOfMeasurement.Piece;
        public Model.Enum.UnitOfMeasurement SelectedUnit
        {
            get => _selectedUnit;
            set => SetProperty(ref _selectedUnit, value);
        }

        
        private string _filterText;
        public string FilterText
        {
            get => _filterText;
            set { SetProperty(ref _filterText, value); ApplyFilter(); }
        }

        
        private RecipeList _selectedRecipe;
        public RecipeList SelectedRecipe
        {
            get => _selectedRecipe;
            set => SetProperty(ref _selectedRecipe, value);
        }

     
        private string _newRecipeName;
        public string NewRecipeName
        {
            get => _newRecipeName;
            set => SetProperty(ref _newRecipeName, value);
        }

        private string _newRecipeDescription;
        public string NewRecipeDescription
        {
            get => _newRecipeDescription;
            set => SetProperty(ref _newRecipeDescription, value);
        }

        public ObservableCollection<Ingredience> NewRecipeIngredients { get; } = new();

        
        private ItemList _selectedProduct;
        public ItemList SelectedProduct
        {
            get => _selectedProduct;
            set => SetProperty(ref _selectedProduct, value);
        }

        private int _ingredientQuantity = 1;
        public int IngredientQuantity
        {
            get => _ingredientQuantity;
            set => SetProperty(ref _ingredientQuantity, value);
        }

        
        public ICommand AddIngredientCommand { get; }
        public ICommand SaveRecipeCommand { get; }
        public ICommand ImportIngredientsCommand { get; }
        public ICommand DeleteRecipeCommand { get; }

        public RecipeViewModel()
        {
            AddIngredientCommand = new Command(AddIngredient);
            SaveRecipeCommand = new Command(SaveRecipe);
            ImportIngredientsCommand = new Command<RecipeList>(ImportIngredients);
            DeleteRecipeCommand = new Command<RecipeList>(DeleteRecipe);

            
            var appModel = _dataService.Load();

            foreach (var recipe in appModel.Recipes)
                Recipes.Add(recipe);

            foreach (var def in appModel.Categories.SelectMany(c => c.ItemLists))
                DefinedProducts.Add(def);

            ApplyFilter();
        }

       
        private void ApplyFilter()
        {
            FilteredRecipes.Clear();
            var filtered = string.IsNullOrWhiteSpace(FilterText)
                ? Recipes
                : Recipes.Where(r => r.Name.Contains(FilterText, StringComparison.OrdinalIgnoreCase));
            foreach (var r in filtered)
                FilteredRecipes.Add(r);
        }

        
        private void AddIngredient()
        {
            if (SelectedProduct == null) return;

            NewRecipeIngredients.Add(new Ingredience
            {
                Name = SelectedProduct.NameProduct,
                UnitOfMeasurements = SelectedUnit,
                Quantity = IngredientQuantity
            });

            
            SelectedProduct = null;
            IngredientQuantity = 1;
            SelectedUnit = Model.Enum.UnitOfMeasurement.Piece;
        }

        
        private void SaveRecipe()
        {
            if (string.IsNullOrWhiteSpace(NewRecipeName)) return;

            var newRecipe = new RecipeList
            {
                Name = NewRecipeName,
                Description = NewRecipeDescription ?? string.Empty,
                IngrediencesList = NewRecipeIngredients.ToList()
            };

            Recipes.Add(newRecipe);
            SaveChanges();
            ApplyFilter();

            
            NewRecipeName = string.Empty;
            NewRecipeDescription = string.Empty;
            NewRecipeIngredients.Clear();
        }

        
        private void ImportIngredients(RecipeList recipe)
        {
            if (recipe == null) return;

            var appModel = _dataService.Load();

            foreach (var ingredient in recipe.IngrediencesList)
            {
                appModel.ShoppingList.Add(new MyList
                {
                    Id = appModel.ShoppingList.Count + 1,
                    NameProduct = ingredient.Name,
                    UnitOfMeasurements = ingredient.UnitOfMeasurements,
                    Quantity = ingredient.Quantity,
                    ItemStatus = Model.Enum.ItemStatus.MustBuy,
                    ShopName = Model.Enum.ShopName.Biedronka
                });
            }

            _dataService.Save(appModel);
        }

        
        private void DeleteRecipe(RecipeList recipe)
        {
            if (recipe == null) return;

            Recipes.Remove(recipe);
            SaveChanges();
            ApplyFilter();
        }

        
        private void SaveChanges()
        {
            var appModel = _dataService.Load();
            appModel.Recipes = Recipes.ToList();
            _dataService.Save(appModel);
        }
    }
}
