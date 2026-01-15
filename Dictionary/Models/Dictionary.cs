using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dictionary.Models
{
    public class Dictionary1
    {
        public string Name { get; set; }
        public DictionaryType Type { get; set; }
        public List<WordEntry> Words { get; set; }

        public Dictionary1(string name, DictionaryType type)
        {
            Name = name;
            Type = type;
            Words = new List<WordEntry>();
        }
    }
}
