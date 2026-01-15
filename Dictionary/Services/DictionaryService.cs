using Dictionary.Models;

namespace Dictionary.Services
{
    public interface IDictionary1Service
    {
        void CreateDictionary(string name, DictionaryType type);
        void AddWord(string dictionaryName, string word, string translation);
        void UpdateWord(string dictionaryName, string oldWord, string newWord);
        void UpdateTranslation(string dictionaryName, string word, string oldTranslation, string newTranslation);
        void RemoveWord(string dictionaryName, string word);
        void RemoveTranslation(string dictionaryName, string word, string translation);
        List<string> SearchTranslation(string dictionaryName, string word);
        List<Dictionary1> GetAllDictionaries();
        Dictionary1 GetDictionary(string name);
    }
}
