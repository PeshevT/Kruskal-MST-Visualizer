namespace KruskalVisualizer
{
    /// <summary>
    /// Lightweight edge model used only for rendering.
    /// Decoupled from the algorithm's generic Edge&lt;T&gt;.
    /// </summary>
    public class VisualEdge
    {
        public string Source      { get; }
        public string Destination { get; }
        public int    Weight      { get; }

        public VisualEdge(string source, string destination, int weight)
        {
            Source      = source;
            Destination = destination;
            Weight      = weight;
        }

        public override string ToString() => $"{Source} -- {Destination} : {Weight}";
    }
}
