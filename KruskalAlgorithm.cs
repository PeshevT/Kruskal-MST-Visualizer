using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Kruskal_sMSTAlgorithm
{

    public class KruskalAlgorithm<T> where T : notnull
    {
         private readonly Graph<T> _graph;

         public KruskalAlgorithm(Graph<T> graph)
        {
            _graph = graph;
        }

        public MstResult<T> FindMinimumSpanningTree()
        {
       
            PriorityQueue<Edge<T>, int> sortedEdges = _graph.GetSortedEdges();

            List<Edge<T>> mstEdges = new List<Edge<T>>();
            DisjointSet<T> disjointSet = new DisjointSet<T>(_graph.GetVertices());

            int requiredEdgeCount = _graph.GetVertices().Count - 1;

            while (sortedEdges.Count > 0 && mstEdges.Count < requiredEdgeCount)
            {
                Edge<T> currentEdge = sortedEdges.Dequeue();

                Vertex<T> sourceRoot = disjointSet.Find(currentEdge.Source);
                Vertex<T> destinationRoot = disjointSet.Find(currentEdge.Destination);

              if (!sourceRoot.Equals(destinationRoot))
              {
                    mstEdges.Add(currentEdge);
                    disjointSet.Union(sourceRoot, destinationRoot);
               }
            }
            return new MstResult<T>(mstEdges);
        }
    }
}