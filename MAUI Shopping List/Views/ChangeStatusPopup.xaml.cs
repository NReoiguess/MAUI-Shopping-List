using CommunityToolkit.Maui.Views;
using MAUI_Shopping_List.Model;
using MAUI_Shopping_List.Services;
using MAUI_Shopping_List.Model.Enum;

namespace MAUI_Shopping_List.Views
{
    public partial class ChangeStatusPopup : Popup
    {
        private readonly MyList _item;
        private readonly DataService _dataService = new();

        public ChangeStatusPopup(MyList item)
        {
            InitializeComponent();
            _item = item;
            BindingContext = new ViewModels.ChangeStatusPopupViewModel(item);
        }

       
        private void OnSaveClicked(object sender, EventArgs e)
        {
            if (BindingContext is ViewModels.ChangeStatusPopupViewModel vm)
            {
                var appModel = _dataService.Load();
                var existing = appModel.ShoppingList.FirstOrDefault(x => x.Id == _item.Id);
                if (existing != null)
                {
                    existing.ItemStatus = vm.SelectedStatus;
                    _dataService.Save(appModel);
                }
            }

            
        }
    }
}
