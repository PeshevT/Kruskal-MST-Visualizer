using Kruskal_sMSTAlgorithm;


GraphConsoleReader graphReader = new GraphConsoleReader(new ScannerAdapter());
Graph<string> graph = graphReader.ReadGraph();
KruskalAlgorithm<string> kruskalAlgorithm = new KruskalAlgorithm<string>(graph);
MstResult<string> result = kruskalAlgorithm.FindMinimumSpanningTree();

result.Print();



