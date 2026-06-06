using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Kruskal_sMSTAlgorithm
{

  
    public class Graph<T> where T : notnull
    {

        private readonly Dictionary<T, Vertex<T>> _verticesByValue = new();
        private readonly List<Edge<T>> _edges = new();
      
        public void AddEdge(T sourceValue, T destinationValue, int weight)
        {
            Vertex<T> source = GetOrCreateVertex(sourceValue);
            Vertex<T> destination = GetOrCreateVertex(destinationValue);

            _edges.Add(new Edge<T>(source, destination, weight));
        }
      
        public List<Vertex<T>> GetVertices()
        {
            return new List<Vertex<T>>(_verticesByValue.Values);
        }
 
        public List<Edge<T>> GetEdges()
        {
            return new List<Edge<T>>(_edges);
        }

      
      public PriorityQueue<Edge<T>, int> GetSortedEdges()
      {
        PriorityQueue<Edge<T>, int> sortedEdges = new();

        foreach (Edge<T> edge in _edges)
        {
            sortedEdges.Enqueue(edge, edge.Weight);
        }

        return sortedEdges;
      }

        private Vertex<T> GetOrCreateVertex(T value)
        {
            if (!_verticesByValue.ContainsKey(value))
            {
                _verticesByValue[value] = new Vertex<T>(value);
            }

            return _verticesByValue[value];
        }
    }
}