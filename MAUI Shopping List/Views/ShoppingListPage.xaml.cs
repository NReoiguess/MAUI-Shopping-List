using MAUI_Shopping_List.ViewModels;

namespace MAUI_Shopping_List.Views
{
    public partial class ShoppingListPage : ContentPage
    {
        public ShoppingListPage()
        {
            InitializeComponent();
        }
        protected override void OnAppearing()
        {
            base.OnAppearing();

            if (BindingContext is ShoppingListViewModel vm)
            {
                vm.RefreshShoppingList();
                vm.RefreshDefinedProducts();
            }
        }
    }
}

