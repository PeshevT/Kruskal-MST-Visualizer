using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Kruskal_sMSTAlgorithm
{
    public class Edge<T> where T : notnull
    {
        public Vertex<T> Source { get; }
        public Vertex<T> Destination { get; }
        public int Weight { get; }

         public Edge(Vertex<T> source, Vertex<T> destination, int weight)
        {
            Source = source;
            Destination = destination;
            Weight = weight;
        }

        public override string ToString()
        {
            return $"{Source} -- {Destination} : {Weight}";
        }
    }
}