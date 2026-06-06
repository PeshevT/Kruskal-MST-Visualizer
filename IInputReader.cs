using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Kruskal_sMSTAlgorithm
{
   
    public interface IInputReader
    {
        int ReadInt(string prompt);
        string[] ReadTokens(string prompt);
    }
}