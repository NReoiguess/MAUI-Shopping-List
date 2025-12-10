using MAUI_Shopping_List.ViewModels;

namespace MAUI_Shopping_List.Views;

public partial class RecipeAddPopup : CommunityToolkit.Maui.Views.Popup
{
    public RecipeAddPopup(RecipeViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
