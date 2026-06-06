using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Kruskal_sMSTAlgorithm
{
    public class ScannerAdapter : IInputReader
    {
        public int ReadInt(string prompt)
         {
            Console.Write(prompt);
            return int.Parse(Console.ReadLine()!);
         }

        public string[] ReadTokens(string prompt)
        {
         Console.Write(prompt);
         return Console.ReadLine()!
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);
        }
    }
}