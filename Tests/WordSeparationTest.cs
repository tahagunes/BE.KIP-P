using System;
using System.Text.RegularExpressions;

namespace be.kip.Tests
{
    public class WordSeparationTest
    {
        public static void TestWordSeparation()
        {
            // Test cases for word separation
            var testCases = new[]
            {
                "ElazığOrmanİşletmeMüdürlüğü",
                "İstanbulBelediyesi",
                "AnkaraBüyükşehirBelediyesi",
                "İzmirOrmanBölgeMüdürlüğü",
                "KayseriBüyükşehirBelediyesiSuveKanalizasyonİdaresiGenelMüdürlüğü"
            };

            Console.WriteLine("Testing Word Separation:");
            Console.WriteLine("========================");

            foreach (var testCase in testCases)
            {
                Console.WriteLine($"Input:  '{testCase}'");

                // Apply the same regex pattern used in the service
                var result = Regex.Replace(testCase, @"([a-züçğıöşüÇĞIİÖŞÜ])([A-ZÇĞIİÖŞÜ])", "$1 $2");
                result = Regex.Replace(result, @"\s+", " ");
                result = result.Trim();

                Console.WriteLine($"Output: '{result}'");
                Console.WriteLine();
            }
        }
    }
}
