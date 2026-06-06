using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Kruskal_sMSTAlgorithm
{
    public class DisjointSet<T> where T :  notnull
    {
        private readonly Dictionary<Vertex<T>, Vertex<T>> _parent = new();
        private readonly Dictionary<Vertex<T>, int> _rank = new();

        public DisjointSet(IEnumerable<Vertex<T>> vertices)
        {
            foreach (Vertex<T> vertex in vertices)
            {
                _parent[vertex] = vertex;
                _rank[vertex] = 0;
            }
        }

        public Vertex<T> Find(Vertex<T> vertex)
        {
            Vertex<T> currentParent = _parent[vertex];

            if (!currentParent.Equals(vertex))
            {
                _parent[vertex] = Find(currentParent);
            }

            return _parent[vertex];
        }
        
        public void Union(Vertex<T> v1, Vertex<T> v2)
        {
            Vertex<T> root1 = Find(v1);
            Vertex<T> root2 = Find(v2);

            if (root1.Equals(root2))
            {
                return;
            }

            int rank1 = _rank[root1];
            int rank2 = _rank[root2];

            if (rank1 < rank2)
            {
                _parent[root1] = root2;
            }
            else if (rank1 > rank2)
            {
                _parent[root2] = root1;
            }
            else
            {
                _parent[root2] = root1;
                _rank[root1]++;
            }
        }
    }
}