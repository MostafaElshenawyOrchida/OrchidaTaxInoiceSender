using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace OrchidaTaxInoiceSender.Services
{
    public class OfflineQueueService
    {
        private const string FilePath = "Storage/queued-invoices.json";

        public void Enqueue(object invoice)
        {
            var list = Load();
            list.Add(invoice);

            string folderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Storage");
            string filePath = Path.Combine(folderPath, "queued-invoices.json");

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            File.WriteAllText(FilePath, JsonSerializer.Serialize(list));
        }

        public List<object> Load()
        {
            if (!File.Exists(FilePath))
                return new();

            return JsonSerializer.Deserialize<List<object>>(File.ReadAllText(FilePath));
        }

        public void Clear() => File.Delete(FilePath);
    }
}
