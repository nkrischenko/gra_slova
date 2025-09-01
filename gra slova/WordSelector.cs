using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace gra_slova
{
    public static class WordSelector
    {
        public static string GetRandomWord(int length)
        {
            string path = $"dictionary_{length}.txt";
            if(!File.Exists(path))
            {
                return null;
            }

            string[] words = File.ReadAllLines(path).ToArray();

            Random random = new Random();
            return words[random.Next(words.Length)];
        }
    }
}
