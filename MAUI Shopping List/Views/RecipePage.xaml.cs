using CommunityToolkit.Maui.Extensions;
using MAUI_Shopping_List.Model;
using MAUI_Shopping_List.ViewModels;
using MAUI_Shopping_List.Views;

namespace MAUI_Shopping_List.Views;

public partial class RecipePage : ContentPage
{
    private readonly RecipeViewModel _vm;

    public RecipePage()
    {
        InitializeComponent();
        _vm = BindingContext as RecipeViewModel;
    }

  
    private async void OnAddRecipeClicked(object sender, EventArgs e)
    {
        if (_vm == null) return;

        var popup = new RecipeAddPopup(_vm);
        await this.ShowPopupAsync(popup);
    }

    private async void OnRecipeDetailClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is RecipeList recipe)
        {
            var popup = new RecipeDetailPopup(recipe);
            await this.ShowPopupAsync(popup);
        }
    }
}
