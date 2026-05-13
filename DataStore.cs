using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Text.Json;

namespace AutopartsSystem
{
    public static class DataStore
    {
        private static readonly string FilePath = "autoparts_data.json";

        public static AppData Data { get; private set; } = new AppData();

        public static void Load()
        {
            if (!File.Exists(FilePath))
            {
                Data = new AppData();
                Save();
                return;
            }

            string json = File.ReadAllText(FilePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                Data = new AppData();
                return;
            }

            Data = JsonSerializer.Deserialize<AppData>(json) ?? new AppData();
        }

        public static void Save()
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(Data, options);
            File.WriteAllText(FilePath, json);
        }

        public static int GetNextSupplierId()
        {
            return Data.Suppliers.Count == 0 ? 1 : Data.Suppliers.Max(x => x.Id) + 1;
        }

        public static int GetNextPartId()
        {
            return Data.Parts.Count == 0 ? 1 : Data.Parts.Max(x => x.Id) + 1;
        }

        public static int GetNextSuppliedPartId()
        {
            return Data.SuppliedParts.Count == 0 ? 1 : Data.SuppliedParts.Max(x => x.Id) + 1;
        }

        public static int GetNextPurchaseId()
        {
            return Data.Purchases.Count == 0 ? 1 : Data.Purchases.Max(x => x.Id) + 1;
        }

        public static int GetNextPriceHistoryId()
        {
            return Data.PriceHistory.Count == 0 ? 1 : Data.PriceHistory.Max(x => x.Id) + 1;
        }
    }
}