using CommunityToolkit.Maui.Storage;
using MAUI_Shopping_List.Helpers;
using MAUI_Shopping_List.Model;
using MAUI_Shopping_List.Model.Enum;
using MAUI_Shopping_List.Services;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Windows.Input;
using System.Xml.Serialization;

namespace MAUI_Shopping_List.ViewModels
{
    public enum SortMode
    {
        [Display(Name = "")] None,       
        [Display(Name = "Po ilości")] ByQuantity, 
        [Display(Name = "Po nazwie")] ByName      
    }

    public class ShoppingListViewModel : BaseViewModel
    {
        private readonly DataService _dataService = new();

        public ObservableCollection<MyList> ShoppingList { get; } = new();
        public ObservableCollection<MyList> VisibleShoppingList { get; } = new();

        public ObservableCollection<ItemList> DefinedProducts { get; } = new();
        public ObservableCollection<ShopName> Shops { get; } =
            new ObservableCollection<ShopName>(Enum.GetValues(typeof(ShopName)).Cast<ShopName>());
        public ObservableCollection<ItemStatus> Statuses { get; } =
            new ObservableCollection<ItemStatus>(Enum.GetValues(typeof(ItemStatus)).Cast<ItemStatus>());

        public ObservableCollection<ItemStatus?> FilterStatuses { get; } =
            new ObservableCollection<ItemStatus?>(new ItemStatus?[] { null }
                .Concat(Enum.GetValues(typeof(ItemStatus)).Cast<ItemStatus?>()));

        public ObservableCollection<ShopName?> FilterShops { get; } =
            new ObservableCollection<ShopName?>(new ShopName?[] { null }
                .Concat(Enum.GetValues(typeof(ShopName)).Cast<ShopName?>()));

        public ObservableCollection<ItemOrigin?> FilterOrigins { get; } =
    new ObservableCollection<ItemOrigin?>(new ItemOrigin?[] { null }
        .Concat(Enum.GetValues(typeof(ItemOrigin)).Cast<ItemOrigin?>()));

        
        private SortMode _selectedSortMode = SortMode.None;
        public SortMode SelectedSortMode
        {
            get => _selectedSortMode;
            set
            {
                SetProperty(ref _selectedSortMode, value);
                ApplyFilters();
            }
        }

        public ObservableCollection<SortMode> SortModes { get; } =
            new ObservableCollection<SortMode>(Enum.GetValues(typeof(SortMode)).Cast<SortMode>());

       
        private ItemList _selectedProduct;
        public ItemList SelectedProduct
        {
            get => _selectedProduct;
            set => SetProperty(ref _selectedProduct, value);
        }

        private ShopName _selectedShop = ShopName.Biedronka;
        public ShopName SelectedShop
        {
            get => _selectedShop;
            set => SetProperty(ref _selectedShop, value);
        }

        private ItemStatus _selectedStatus = ItemStatus.MustBuy;
        public ItemStatus SelectedStatus
        {
            get => _selectedStatus;
            set => SetProperty(ref _selectedStatus, value);
        }

        private int _quantity = 1;
        public int Quantity
        {
            get => _quantity;
            set => SetProperty(ref _quantity, value);
        }

        
        private string _filterProduct;
        public string FilterProduct
        {
            get => _filterProduct;
            set
            {
                SetProperty(ref _filterProduct, value);
                ApplyFilters();
            }
        }

        private ItemStatus? _filterStatus;
        public ItemStatus? FilterStatus
        {
            get => _filterStatus;
            set
            {
                SetProperty(ref _filterStatus, value);
                ApplyFilters();
            }
        }

        private ShopName? _filterShop;
        public ShopName? FilterShop
        {
            get => _filterShop;
            set
            {
                SetProperty(ref _filterShop, value);
                ApplyFilters();
            }
        }
        private ItemOrigin? _filterOrigin;
        public ItemOrigin? FilterOrigin
        {
            get => _filterOrigin;
            set
            {
                SetProperty(ref _filterOrigin, value);
                ApplyFilters();
            }
        }

        
        public ICommand AddItemCommand { get; }
        public ICommand RemoveItemCommand { get; }
        public ICommand ChangeStatusCommand { get; }
        public ICommand IncreaseQuantityCommand { get; }
        public ICommand DecreaseQuantityCommand { get; }

        public ICommand ExportCommand { get; }
        public ICommand ImportCommand { get; }

        public ICommand ChangeShopCommand { get; }


        public ShoppingListViewModel()
        {
            RefreshShoppingList();
            RefreshDefinedProducts();

            AddItemCommand = new Command(AddItem);
            RemoveItemCommand = new Command<MyList>(RemoveItem);
            ChangeStatusCommand = new Command<MyList>(ChangeStatus);
            ChangeShopCommand = new Command<MyList>(ChangeShop);
            IncreaseQuantityCommand = new Command(IncreaseQuantity);
            DecreaseQuantityCommand = new Command(DecreaseQuantity);
            ExportCommand = new Command(ExportList);
            ImportCommand = new Command(ImportList);
        }

        private void IncreaseQuantity() => Quantity++;
        private void DecreaseQuantity()
        {
            if (Quantity > 1) Quantity--;
        }

        private void AddItem()
        {
            if (SelectedProduct == null) return;

            var newItem = new MyList
            {
                Id = ShoppingList.Count + 1,
                NameProduct = SelectedProduct.NameProduct,
                UnitOfMeasurements = SelectedProduct.UnitOfMeasurements,
                Quantity = Quantity,
                ShopName = SelectedShop,
                ItemStatus = SelectedStatus,
                Origin = ItemOrigin.MyOwn
            };

            var appModel = _dataService.Load();
            appModel.ShoppingList.Add(newItem);
            _dataService.Save(appModel);

            RefreshShoppingList();

            Quantity = 1;
            SelectedShop = ShopName.Biedronka;
            SelectedStatus = ItemStatus.MustBuy;
        }

        private void RemoveItem(MyList item)
        {
            if (item == null) return;

            var appModel = _dataService.Load();
            var existing = appModel.ShoppingList.FirstOrDefault(x => x.Id == item.Id);
            if (existing != null)
            {
                appModel.ShoppingList.Remove(existing);
                _dataService.Save(appModel);
            }

            RefreshShoppingList();
        }

        private async void ChangeStatus(MyList item)
        {
            if (item == null) return;

            var translatedStatuses = Statuses
                .Select(s => EnumTranslator.Translate(s))
                .ToArray();

            var result = await App.Current.MainPage.DisplayActionSheet(
                $"Zmień status dla {item.NameProduct}",
                "Anuluj",
                null,
                translatedStatuses
            );

            if (!string.IsNullOrEmpty(result))
            {
                var newStatus = Statuses.FirstOrDefault(s => EnumTranslator.Translate(s) == result);

                if (newStatus != null)
                {
                    var appModel = _dataService.Load();
                    var existing = appModel.ShoppingList.FirstOrDefault(x => x.Id == item.Id);
                    if (existing != null)
                    {
                        existing.ItemStatus = newStatus;
                        _dataService.Save(appModel);
                    }
                    RefreshShoppingList();
                }

            }
        }

        public void RefreshShoppingList()
        {
            ShoppingList.Clear();
            var appModel = _dataService.Load();
            if (appModel?.ShoppingList != null)
            {
                foreach (var item in appModel.ShoppingList)
                    ShoppingList.Add(item);
            }

            ApplyFilters();
        }

        public void RefreshDefinedProducts()
        {
            DefinedProducts.Clear();
            var appModel = _dataService.Load();
            foreach (var cat in appModel.Categories)
                foreach (var prod in cat.ItemLists)
                    DefinedProducts.Add(prod);
        }

        private void ApplyFilters()
        {
            VisibleShoppingList.Clear();

            var query = ShoppingList.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(FilterProduct))
                query = query.Where(x => x.NameProduct.Contains(FilterProduct, StringComparison.OrdinalIgnoreCase));

            if (FilterStatus.HasValue)
                query = query.Where(x => x.ItemStatus == FilterStatus.Value);

            if (FilterShop.HasValue)
                query = query.Where(x => x.ShopName == FilterShop.Value);

            if (FilterOrigin.HasValue)
                query = query.Where(x => x.Origin == FilterOrigin.Value);

            
            switch (SelectedSortMode)
            {
                case SortMode.None:
                    
                    query = query
                        .OrderBy(x => x.ItemStatus == ItemStatus.MustBuy ? 0 :
                                      x.ItemStatus == ItemStatus.OptionallyBuy ? 1 : 2)
                        .ThenBy(x => x.NameProduct);
                    break;

                case SortMode.ByQuantity:
                    query = query.OrderByDescending(x => x.Quantity);
                    break;

                case SortMode.ByName:
                    query = query.OrderBy(x => x.NameProduct);
                    break;
            }

            foreach (var item in query)
                VisibleShoppingList.Add(item);
        }
        private async void ChangeShop(MyList item)
        {
            if (item == null) return;

            var translatedShops = Shops
                .Select(s => EnumTranslator.Translate(s))
                .ToArray();

            var result = await App.Current.MainPage.DisplayActionSheet(
                $"Zmień sklep dla {item.NameProduct}",
                "Anuluj",
                null,
                translatedShops
            );

            if (!string.IsNullOrEmpty(result))
            {
                var newShop = Shops.FirstOrDefault(s => EnumTranslator.Translate(s) == result);

                if (newShop != default)
                {
                    var appModel = _dataService.Load();
                    var existing = appModel.ShoppingList.FirstOrDefault(x => x.Id == item.Id);
                    if (existing != null)
                    {
                        existing.ShopName = newShop;
                        _dataService.Save(appModel);
                    }
                    RefreshShoppingList();
                }
            }
        }


        private async void ExportList()
    {
        try
        {
            var serializer = new XmlSerializer(typeof(List<MyList>));
            using var ms = new MemoryStream();
            serializer.Serialize(ms, VisibleShoppingList.ToList());
            ms.Position = 0;

            var fileName = $"shopping_export_{DateTime.Now:yyyyMMddHHmmss}.xml";
            var result = await FileSaver.Default.SaveAsync(fileName, ms, CancellationToken.None);

            if (!result.IsSuccessful)
                await App.Current.MainPage.DisplayAlert("Eksport", "Nie udało się zapisać pliku.", "OK");
        }
        catch (Exception ex)
        {
            await App.Current.MainPage.DisplayAlert("Błąd eksportu", ex.Message, "OK");
        }
    }

        private async void ImportList()
        {
            try
            {
                var result = await FilePicker.Default.PickAsync(new PickOptions
                {
                    PickerTitle = "Wybierz plik XML listy zakupów",
                    FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
            {
                { DevicePlatform.WinUI, new[] { ".xml" } },
                { DevicePlatform.Android, new[] { "application/xml", "text/xml" } },
                { DevicePlatform.iOS, new[] { "public.xml" } },
                { DevicePlatform.MacCatalyst, new[] { "public.xml" } }
            })
                });

                if (result != null)
                {
                    using var stream = await result.OpenReadAsync();
                    var serializer = new XmlSerializer(typeof(List<MyList>));
                    var imported = (List<MyList>)serializer.Deserialize(stream);

                    foreach (var item in imported)
                    {
                        item.Origin = ItemOrigin.Imported;
                        item.Id = ShoppingList.Count > 0 ? ShoppingList.Max(x => x.Id) + 1 : 1;
                        ShoppingList.Add(item);
                    }

                    var appModel = _dataService.Load();
                    appModel.ShoppingList = ShoppingList.ToList();
                    _dataService.Save(appModel);

                    ApplyFilters();
                    await App.Current.MainPage.DisplayAlert("Import", "Lista została zaimportowana.", "OK");
                }
            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert("Błąd importu", ex.Message, "OK");
            }
        }




    }
}
