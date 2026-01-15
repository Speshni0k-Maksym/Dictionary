using Dictionary.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dictionary.Services
{
    public class DictionaryService : IDictionary1Service
    {
        private readonly IFileService _fileService;
        private List<Dictionary1> _dictionaries;

        public DictionaryService(IFileService fileService)
        {
            _fileService = fileService;
            LoadAllDictionaries();
        }

        private void LoadAllDictionaries()
        {
            _dictionaries = new List<Dictionary1>();
            var dictionaryNames = _fileService.GetAvailableDictionaries();

            foreach (var name in dictionaryNames)
            {
                var dict = _fileService.LoadDictionary(name);
                if (dict != null)
                    _dictionaries.Add(dict);
            }
        }

        public void CreateDictionary(string name, DictionaryType type)
        {
            if (_dictionaries.Any(d => d.Name == name))
                throw new ArgumentException($"Словник '{name}' вже існує.");

            var dictionary = new Dictionary1(name, type);
            _dictionaries.Add(dictionary);
            _fileService.SaveDictionary(dictionary);
        }

        public void AddWord(string dictionaryName, string word, string translation)
        {
            var dictionary = GetDictionaryInternal(dictionaryName);
            var wordEntry = dictionary.Words.FirstOrDefault(w => w.Word == word);

            if (wordEntry == null)
            {
                wordEntry = new WordEntry(word);
                dictionary.Words.Add(wordEntry);
            }

            if (!wordEntry.Translations.Contains(translation))
                wordEntry.Translations.Add(translation);

            _fileService.SaveDictionary(dictionary);
        }

        public void UpdateWord(string dictionaryName, string oldWord, string newWord)
        {
            var dictionary = GetDictionaryInternal(dictionaryName);
            var wordEntry = dictionary.Words.FirstOrDefault(w => w.Word == oldWord);

            if (wordEntry == null)
                throw new ArgumentException($"Слово '{oldWord}' не знайдено в словнику.");

            if (dictionary.Words.Any(w => w.Word == newWord && w != wordEntry))
                throw new ArgumentException($"Слово '{newWord}' вже існує в словнику.");

            wordEntry.Word = newWord;
            _fileService.SaveDictionary(dictionary);
        }

        public void UpdateTranslation(string dictionaryName, string word, string oldTranslation, string newTranslation)
        {
            var dictionary = GetDictionaryInternal(dictionaryName);
            var wordEntry = dictionary.Words.FirstOrDefault(w => w.Word == word);

            if (wordEntry == null)
                throw new ArgumentException($"Слово '{word}' не знайдено.");

            int index = wordEntry.Translations.IndexOf(oldTranslation);
            if (index == -1)
                throw new ArgumentException($"Переклад '{oldTranslation}' не знайдено.");

            wordEntry.Translations[index] = newTranslation;
            _fileService.SaveDictionary(dictionary);
        }

        public void RemoveWord(string dictionaryName, string word)
        {
            var dictionary = GetDictionaryInternal(dictionaryName);
            var wordEntry = dictionary.Words.FirstOrDefault(w => w.Word == word);

            if (wordEntry == null)
                throw new ArgumentException($"Слово '{word}' не знайдено.");

            dictionary.Words.Remove(wordEntry);
            _fileService.SaveDictionary(dictionary);
        }

        public void RemoveTranslation(string dictionaryName, string word, string translation)
        {
            var dictionary = GetDictionaryInternal(dictionaryName);
            var wordEntry = dictionary.Words.FirstOrDefault(w => w.Word == word);

            if (wordEntry == null)
                throw new ArgumentException($"Слово '{word}' не знайдено.");

            if (wordEntry.Translations.Count <= 1)
                throw new InvalidOperationException("Не можна видалити останній переклад. Видаліть слово повністю.");

            if (!wordEntry.Translations.Remove(translation))
                throw new ArgumentException($"Переклад '{translation}' не знайдено.");

            _fileService.SaveDictionary(dictionary);
        }

        public List<string> SearchTranslation(string dictionaryName, string word)
        {
            var dictionary = GetDictionaryInternal(dictionaryName);
            var wordEntry = dictionary.Words.FirstOrDefault(w => w.Word == word);

            return wordEntry?.Translations ?? new List<string>();
        }

        public List<Dictionary1> GetAllDictionaries()
        {
            return new List<Dictionary1>(_dictionaries);
        }

        public Dictionary1 GetDictionary(string name)
        {
            return GetDictionaryInternal(name);
        }

        private Dictionary1 GetDictionaryInternal(string name)
        {
            var dictionary = _dictionaries.FirstOrDefault(d => d.Name == name);
            if (dictionary == null)
                throw new ArgumentException($"Словник '{name}' не знайдено.");

            return dictionary;
        }
    }
}
