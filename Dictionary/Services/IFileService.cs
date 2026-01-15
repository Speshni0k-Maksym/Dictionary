using Dictionary.Models;

namespace Dictionary.Services
{
    public interface IFileService
    {
        void SaveDictionary(Dictionary1 dictionary);
        Dictionary1 LoadDictionary(string name);
        List<string> GetAvailableDictionaries();
        void ExportWord(WordEntry word, string dictionaryName);
    }
}
