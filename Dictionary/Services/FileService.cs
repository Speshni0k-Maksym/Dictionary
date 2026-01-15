using Dictionary.Models;
using global::Dictionary.Models;
using System.Text.Json;

namespace Dictionary.Services
{
    public class FileService : IFileService
    {
        private const string BasePath = "Dictionaries";

        public FileService()
        {
            if (!Directory.Exists(BasePath))
                Directory.CreateDirectory(BasePath);
        }

        public void SaveDictionary(Dictionary1 dictionary)
        {
            string filePath = Path.Combine(BasePath, $"{dictionary.Name}.json");
            string json = JsonSerializer.Serialize(dictionary, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }

        public Dictionary1 LoadDictionary(string name)
        {
            string filePath = Path.Combine(BasePath, $"{name}.json");
            if (!File.Exists(filePath))
                return null;

            string json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<Dictionary1>(json);
        }

        public List<string> GetAvailableDictionaries()
        {
            if (!Directory.Exists(BasePath))
                return new List<string>();

            return Directory.GetFiles(BasePath, "*.json")
                .Select(Path.GetFileNameWithoutExtension)
                .ToList();
        }

        public void ExportWord(WordEntry word, string dictionaryName)
        {
            string exportPath = Path.Combine(BasePath, "Exports");
            if (!Directory.Exists(exportPath))
                Directory.CreateDirectory(exportPath);

            string fileName = $"{dictionaryName}_{word.Word}_{DateTime.Now:yyyyMMddHHmmss}.txt";
            string filePath = Path.Combine(exportPath, fileName);

            var exportData = new
            {
                Dictionary = dictionaryName,
                Word = word.Word,
                Translations = word.Translations,
                ExportDate = DateTime.Now
            };

            string json = JsonSerializer.Serialize(exportData, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }
    }
}
