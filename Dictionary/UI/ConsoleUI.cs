using Dictionary.Models;
using Dictionary.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dictionary.UI
{
    public class ConsoleUI
    {
        private readonly IDictionary1Service _dictionaryService;
        private readonly IFileService _fileService;

        public ConsoleUI(IDictionary1Service dictionaryService, IFileService fileService)
        {
            _dictionaryService = dictionaryService;
            _fileService = fileService;
        }

        public void Run()
        {
            while (true)
            {
                ShowMainMenu();
            }
        }

        private void ShowMainMenu()
        {
            Console.Clear();
            Console.WriteLine("=== Програма Словники ===");
            Console.WriteLine("1. Створити словник");
            Console.WriteLine("2. Керувати словником");
            Console.WriteLine("3. Пошук перекладу");
            Console.WriteLine("4. Показати всі словники");
            Console.WriteLine("5. Вийти");
            Console.Write("Виберіть опцію: ");

            var input = Console.ReadLine();
            switch (input)
            {
                case "1":
                    CreateDictionaryMenu();
                    break;
                case "2":
                    ManageDictionaryMenu();
                    break;
                case "3":
                    SearchTranslationMenu();
                    break;
                case "4":
                    ShowAllDictionaries();
                    break;
                case "5":
                    Environment.Exit(0);
                    break;
            }
        }

        private void CreateDictionaryMenu()
        {
            Console.Clear();
            Console.WriteLine("=== Створення словника ===");

            Console.Write("Введіть назву словника: ");
            string name = Console.ReadLine();

            Console.WriteLine("Виберіть тип словника:");
            Console.WriteLine("1. Англо-український");
            Console.WriteLine("2. Українсько-англійський");
            Console.Write("Виберіть тип: ");

            string typeInput = Console.ReadLine();
            DictionaryType type = typeInput == "1" ? DictionaryType.EnglishToUkrainian : DictionaryType.UkrainianToEnglish;

            try
            {
                _dictionaryService.CreateDictionary(name, type);
                Console.WriteLine($"Словник '{name}' успішно створено!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            PressAnyKey();
        }

        private void ManageDictionaryMenu()
        {
            var dictionaries = _dictionaryService.GetAllDictionaries();
            if (dictionaries.Count == 0)
            {
                Console.WriteLine("Немає доступних словників.");
                PressAnyKey();
                return;
            }

            Console.WriteLine("=== Виберіть словник ===");
            for (int i = 0; i < dictionaries.Count; i++)
            {
                string typeStr = dictionaries[i].Type == DictionaryType.EnglishToUkrainian
                    ? "Англо-український"
                    : "Українсько-англійський";
                Console.WriteLine($"{i + 1}. {dictionaries[i].Name} ({typeStr})");
            }
            Console.WriteLine($"{dictionaries.Count + 1}. Повернутися до головного меню");
            Console.Write("Виберіть словник: ");

            if (!int.TryParse(Console.ReadLine(), out int index) || index < 1 || index > dictionaries.Count + 1)
            {
                Console.WriteLine("Неправильний вибір.");
                PressAnyKey();
                return;
            }

            if (index == dictionaries.Count + 1)
                return;

            var selectedDict = dictionaries[index - 1];
            DictionaryOperationsMenu(selectedDict.Name);
        }

        private void DictionaryOperationsMenu(string dictionaryName)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"=== Керування словником: {dictionaryName} ===");
                Console.WriteLine("1. Додати слово");
                Console.WriteLine("2. Оновити слово");
                Console.WriteLine("3. Оновити переклад");
                Console.WriteLine("4. Видалити слово");
                Console.WriteLine("5. Видалити переклад");
                Console.WriteLine("6. Експортувати слово");
                Console.WriteLine("7. Повернутися до попереднього меню");
                Console.Write("Виберіть опцію: ");

                var input = Console.ReadLine();
                switch (input)
                {
                    case "1":
                        AddWordMenu(dictionaryName);
                        break;
                    case "2":
                        UpdateWordMenu(dictionaryName);
                        break;
                    case "3":
                        UpdateTranslationMenu(dictionaryName);
                        break;
                    case "4":
                        RemoveWordMenu(dictionaryName);
                        break;
                    case "5":
                        RemoveTranslationMenu(dictionaryName);
                        break;
                    case "6":
                        ExportWordMenu(dictionaryName);
                        break;
                    case "7":
                        return;
                }
            }
        }

        private void AddWordMenu(string dictionaryName)
        {
            Console.Clear();
            Console.WriteLine("=== Додати слово ===");

            Console.Write("Введіть слово: ");
            string word = Console.ReadLine();

            Console.Write("Введіть переклад: ");
            string translation = Console.ReadLine();

            try
            {
                _dictionaryService.AddWord(dictionaryName, word, translation);
                Console.WriteLine("Слово успішно додано!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            PressAnyKey();
        }

        private void UpdateWordMenu(string dictionaryName)
        {
            Console.Clear();
            Console.WriteLine("=== Оновити слово ===");

            Console.Write("Введіть слово для оновлення: ");
            string oldWord = Console.ReadLine();

            Console.Write("Введіть нове слово: ");
            string newWord = Console.ReadLine();

            try
            {
                _dictionaryService.UpdateWord(dictionaryName, oldWord, newWord);
                Console.WriteLine("Слово успішно оновлено!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            PressAnyKey();
        }

        private void UpdateTranslationMenu(string dictionaryName)
        {
            Console.Clear();
            Console.WriteLine("=== Оновити переклад ===");

            Console.Write("Введіть слово: ");
            string word = Console.ReadLine();

            Console.Write("Введіть переклад для оновлення: ");
            string oldTranslation = Console.ReadLine();

            Console.Write("Введіть новий переклад: ");
            string newTranslation = Console.ReadLine();

            try
            {
                _dictionaryService.UpdateTranslation(dictionaryName, word, oldTranslation, newTranslation);
                Console.WriteLine("Переклад успішно оновлено!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            PressAnyKey();
        }

        private void RemoveWordMenu(string dictionaryName)
        {
            Console.Clear();
            Console.WriteLine("=== Видалити слово ===");

            Console.Write("Введіть слово для видалення: ");
            string word = Console.ReadLine();

            Console.Write($"Ви впевнені, що хочете видалити '{word}' і всі його переклади? (y/n): ");
            if (Console.ReadLine().ToLower() != "y")
                return;

            try
            {
                _dictionaryService.RemoveWord(dictionaryName, word);
                Console.WriteLine("Слово успішно видалено!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            PressAnyKey();
        }

        private void RemoveTranslationMenu(string dictionaryName)
        {
            Console.Clear();
            Console.WriteLine("=== Видалити переклад ===");

            Console.Write("Введіть слово: ");
            string word = Console.ReadLine();

            Console.Write("Введіть переклад для видалення: ");
            string translation = Console.ReadLine();

            try
            {
                _dictionaryService.RemoveTranslation(dictionaryName, word, translation);
                Console.WriteLine("Переклад успішно видалено!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            PressAnyKey();
        }

        private void ExportWordMenu(string dictionaryName)
        {
            Console.Clear();
            Console.WriteLine("=== Експортувати слово ===");

            Console.Write("Введіть слово для експорту: ");
            string word = Console.ReadLine();

            try
            {
                var translations = _dictionaryService.SearchTranslation(dictionaryName, word);
                if (translations.Count == 0)
                {
                    Console.WriteLine("Слово не знайдено.");
                }
                else
                {
                    var dict = _dictionaryService.GetDictionary(dictionaryName);
                    var wordEntry = dict.Words.FirstOrDefault(w => w.Word == word);
                    _fileService.ExportWord(wordEntry, dictionaryName);
                    Console.WriteLine("Слово успішно експортовано!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            PressAnyKey();
        }

        private void SearchTranslationMenu()
        {
            Console.Clear();
            Console.WriteLine("=== Пошук перекладу ===");

            var dictionaries = _dictionaryService.GetAllDictionaries();
            if (dictionaries.Count == 0)
            {
                Console.WriteLine("Немає доступних словників.");
                PressAnyKey();
                return;
            }

            for (int i = 0; i < dictionaries.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {dictionaries[i].Name}");
            }
            Console.Write("Виберіть словник: ");

            if (!int.TryParse(Console.ReadLine(), out int dictIndex) || dictIndex < 1 || dictIndex > dictionaries.Count)
            {
                Console.WriteLine("Неправильний вибір.");
                PressAnyKey();
                return;
            }

            Console.Write("Введіть слово для пошуку: ");
            string word = Console.ReadLine();

            try
            {
                var translations = _dictionaryService.SearchTranslation(dictionaries[dictIndex - 1].Name, word);
                if (translations.Count == 0)
                {
                    Console.WriteLine("Перекладів не знайдено.");
                }
                else
                {
                    Console.WriteLine("Переклади:");
                    foreach (var translation in translations)
                    {
                        Console.WriteLine($"- {translation}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            PressAnyKey();
        }

        private void ShowAllDictionaries()
        {
            Console.Clear();
            Console.WriteLine("=== Всі словники ===");

            var dictionaries = _dictionaryService.GetAllDictionaries();
            if (dictionaries.Count == 0)
            {
                Console.WriteLine("Немає доступних словників.");
            }
            else
            {
                foreach (var dict in dictionaries)
                {
                    string typeStr = dict.Type == DictionaryType.EnglishToUkrainian
                        ? "Англо-український"
                        : "Українсько-англійський";
                    Console.WriteLine($"Назва: {dict.Name}");
                    Console.WriteLine($"Тип: {typeStr}");
                    Console.WriteLine($"Кількість слів: {dict.Words.Count}");
                    Console.WriteLine();
                }
            }

            PressAnyKey();
        }

        private void PressAnyKey()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу для продовження...");
            Console.ReadKey();
        }
    }
}
