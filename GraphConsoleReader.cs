using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Kruskal_sMSTAlgorithm
{
    
    public class GraphConsoleReader
    {
         private readonly IInputReader _inputReader;

        public GraphConsoleReader(IInputReader inputReader)
        {
        _inputReader = inputReader;
        }

        public Graph<string> ReadGraph()
        {
            int edgeCount = _inputReader.ReadInt("Enter number of edges: ");
            Graph<string> graph = new Graph<string>();

            for (int i = 0; i < edgeCount; i++)
            {
                string[] parts = _inputReader.ReadTokens(
                 $"Enter edge {i + 1} (source destination weight): ");

                string sourceValue = parts[0];
                string destinationValue = parts[1];
                int weight = int.Parse(parts[2]);

                graph.AddEdge(sourceValue, destinationValue, weight);
            }

            return graph;
        }
    }
}