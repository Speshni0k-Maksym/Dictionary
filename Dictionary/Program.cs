using Dictionary.Services;
using Dictionary.UI;

namespace Dictionary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var fileService = new FileService();
            var dictionaryService = new DictionaryService(fileService);
            var consoleUI = new ConsoleUI(dictionaryService, fileService);

            consoleUI.Run();
        }
    }
}
