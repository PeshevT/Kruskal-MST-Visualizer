using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Kruskal_sMSTAlgorithm
{
    
    public class MstResult<T> where T : notnull
    {
         private readonly List<Edge<T>> _edges;

        public MstResult(IEnumerable<Edge<T>> edges)
        {
            _edges = new List<Edge<T>>(edges);
        }

        public List<Edge<T>> GetEdges()
        {
            return new List<Edge<T>>(_edges);
        }

        public int GetTotalWeight()
        {
            return _edges.Sum(edge => edge.Weight);
        }
        public void Print()
        {
            Console.WriteLine("\nMinimum Spanning Tree:");

            foreach (Edge<T> edge in _edges)
            {
                Console.WriteLine(edge);
            }

            Console.WriteLine($"Total weight: {GetTotalWeight()}");
        }
    }
}