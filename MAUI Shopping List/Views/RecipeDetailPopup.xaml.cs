using MAUI_Shopping_List.Model;

namespace MAUI_Shopping_List.Views;

public partial class RecipeDetailPopup : CommunityToolkit.Maui.Views.Popup
{
    public RecipeDetailPopup(RecipeList recipe)
    {
        InitializeComponent();
        BindingContext = recipe;
    }
}
