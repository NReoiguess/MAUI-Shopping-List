using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using MAUI_Shopping_List.Model;
using MAUI_Shopping_List.Services;

namespace MAUI_Shopping_List.ViewModels
{
    public class CategoryViewModel : BaseViewModel
    {
        private readonly DataService _dataService = new();

        public ObservableCollection<CategoryItemViewModel> Categories { get; } = new();

        private string _newCategoryName;
        public string NewCategoryName
        {
            get => _newCategoryName;
            set => SetProperty(ref _newCategoryName, value);
        }

        public ICommand AddCategoryCommand { get; }

        public ICommand RemoveCategoryCommand { get; }

        public CategoryViewModel()
        {
            var appModel = _dataService.Load();
            foreach (var cat in appModel.Categories)
            {
                Categories.Add(new CategoryItemViewModel(cat));
            }

            AddCategoryCommand = new Command(AddCategory);
            RemoveCategoryCommand = new Command<CategoryItemViewModel>(RemoveCategory);
        }

        private void AddCategory()
        {
            if (string.IsNullOrWhiteSpace(NewCategoryName)) return;

            var newCategory = new CategoryList
            {
                NameCategory = NewCategoryName,
                ItemLists = new ObservableCollection<ItemList>()
            };

            Categories.Add(new CategoryItemViewModel(newCategory));

            var appModel = _dataService.Load();
            appModel.Categories.Add(newCategory);
            _dataService.Save(appModel);

            NewCategoryName = string.Empty;
        }
        private void RemoveCategory(CategoryItemViewModel categoryVm)
        {
            if (categoryVm == null) return;

            Categories.Remove(categoryVm);

            var appModel = _dataService.Load();
            var existing = appModel.Categories.FirstOrDefault(c => c.NameCategory == categoryVm.NameCategory);
            if (existing != null)
            {
                appModel.Categories.Remove(existing);
                _dataService.Save(appModel);
            }
        }
    }
}
