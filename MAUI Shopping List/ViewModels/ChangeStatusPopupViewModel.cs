using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using MAUI_Shopping_List.Model;
using MAUI_Shopping_List.Model.Enum;
using MAUI_Shopping_List.Services;

namespace MAUI_Shopping_List.ViewModels
{
    public class ChangeStatusPopupViewModel : BaseViewModel
    {
        private readonly DataService _dataService = new();
        private readonly MyList _item;

        public ObservableCollection<ItemStatus> Statuses { get; } =
            new ObservableCollection<ItemStatus>(Enum.GetValues(typeof(ItemStatus)).Cast<ItemStatus>());

        private ItemStatus _selectedStatus;
        public ItemStatus SelectedStatus
        {
            get => _selectedStatus;
            set => SetProperty(ref _selectedStatus, value);
        }

        public ICommand SaveCommand { get; }

        public ChangeStatusPopupViewModel(MyList item)
        {
            _item = item;
            SelectedStatus = item.ItemStatus;

            SaveCommand = new Command(Save);
        }

        private void Save()
        {
            var appModel = _dataService.Load();
            var existing = appModel.ShoppingList.FirstOrDefault(x => x.Id == _item.Id);
            if (existing != null)
            {
                existing.ItemStatus = SelectedStatus;
                _dataService.Save(appModel);
            }

            OnRequestClose?.Invoke();
        }

        public event Action OnRequestClose;
    }
}
