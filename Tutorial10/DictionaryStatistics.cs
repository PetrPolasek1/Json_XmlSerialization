using System.Text;
using System;
using System.Collections.Generic;

namespace Tutorial10
{
    public class DictionaryStatistics
    {
        public static int WordFrequency(string text)
        {
            string[] words = text.Split([' ', ',', '.', '(', ')', '-'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            SortedDictionary<string, int> dic = new SortedDictionary<string, int>(StringComparer.OrdinalIgnoreCase);


            foreach (string word in words)
            {
                if(dic.ContainsKey(word))
                {
                    dic[word] = dic[word] + 1;
                    //dic[word]++; STEJNE JENOM MUZE SPADNOUT
                }
                else
                {
                    dic[word] = 1;
                    //dic.Add(word, 1) JE TO SKORO TOTEZ
                }
            }

            int maxCount = 0;
            string maxWord = null;
            foreach (KeyValuePair<string, int> pair in dic)
            {
                Console.WriteLine(pair.Key + ": " + pair.Value);
                if (pair.Value > maxCount)
                {
                    maxCount = pair.Value;
                    maxWord = pair.Key;
                }
            }

            Console.WriteLine("\nMost Used Word is: " + maxWord);
            return maxCount;
        }
    }
}
