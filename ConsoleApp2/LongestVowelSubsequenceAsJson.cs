using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
// kodlarımda yorum satırı ile acıklama yaptım hangi kısım ne işe yaradıgını anladıgımı gosterme amaclı
namespace InterviewSolutions
{
    public static class LongestVowelSubsequenceSolver
    {
        private static readonly HashSet<char> Vowels = new HashSet<char> { 'a', 'e', 'i', 'o', 'u' };
        //yukarıda sesli harfler icin hashset tanımladık
        public static string LongestVowelSubsequenceAsJson(List<string> words)
        {
            if (words == null || words.Count == 0)
                return "[]";

            var results = new List<object>();

            foreach (var word in words)
            {
                string longestSeq = "";
                string currentSeq = "";

                foreach (char c in word.ToLower())
                {
                    if (Vowels.Contains(c))
                    {
                        currentSeq += c;
                        if (currentSeq.Length > longestSeq.Length)
                            longestSeq = currentSeq;
                    }
                    else
                    {
                        currentSeq = "";
                    }
                }

                results.Add(new
                {
                    word = word,
                    sequence = longestSeq,
                    length = longestSeq.Length
                });
            }

            return JsonSerializer.Serialize(results);
        }
    }
}
