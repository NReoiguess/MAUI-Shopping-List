using MAUI_Shopping_List.Model;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Xml.Serialization;

namespace MAUI_Shopping_List.Services
{
    public class DataService
    {
        private readonly string filePath = Path.Combine(FileSystem.AppDataDirectory, "AppData.xml");

        public void Save(AppModel app)
        {
            try
            {
                var serializer = new XmlSerializer(typeof(AppModel));
                using var writer = new StreamWriter(filePath);
                serializer.Serialize(writer, app);
                Debug.WriteLine("[DataService] Zapis zakończony sukcesem: " + filePath);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[DataService] Błąd zapisu: " + ex.Message);
            }
        }


        public AppModel Load()
        {
            if (!File.Exists(filePath) || new FileInfo(filePath).Length == 0)
            {
                Debug.WriteLine("[DataService] Plik nie istnieje lub jest pusty – tworzę domyślny model.");

                var defaultModel = new AppModel
                {
                    Categories = new List<CategoryList>
            {
                new CategoryList
                {
                    NameCategory = "Nabiał",
                ItemLists = new ObservableCollection<ItemList>
                {
                    new ItemList { Id = 1, NameProduct = "Mleko", UnitOfMeasurements = Model.Enum.UnitOfMeasurement.Liter }
                }
                }
            }
                };

                Save(defaultModel);
                return defaultModel;
            }

            var serializer = new XmlSerializer(typeof(AppModel));
            using var reader = new StreamReader(filePath);

            try
            {
                var model = (AppModel)serializer.Deserialize(reader);
                Debug.WriteLine("[DataService] Wczytano dane z pliku: " + filePath);
                return model;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[DataService] Błąd deserializacji: " + ex.Message);

                
                var defaultModel = new AppModel
                {
                    Categories = new List<CategoryList>
            {
                new CategoryList
                {
                    NameCategory = "Domyślna kategoria",
                ItemLists = new ObservableCollection<ItemList>
                {
                    new ItemList { Id = 1, NameProduct = "Mleko", UnitOfMeasurements = Model.Enum.UnitOfMeasurement.Liter }
                }
                }
            }
                };

                Save(defaultModel);
                return defaultModel;
            }
        }

    }
}
