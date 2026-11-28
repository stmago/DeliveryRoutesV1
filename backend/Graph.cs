namespace Backend;

public class Graph<T> where T : notnull
{
    private readonly Dictionary<T, List<Edge<T>>> adjacency;
    private readonly bool directed;

    public Graph(bool directed = true)
    {
        this.directed = directed;
        adjacency = new Dictionary<T, List<Edge<T>>>();
    }

    public IEnumerable<T> Vertices => adjacency.Keys;
    public int VertexCount => adjacency.Count;

    public bool ContainsVertex(T v) => adjacency.ContainsKey(v);

    public void AddVertex(T v)
    {
        if (!adjacency.ContainsKey(v))
            adjacency[v] = new List<Edge<T>>();
    }

    public void AddEdge(T from, T to, double weight)
    {
        AddVertex(from);
        AddVertex(to);
        adjacency[from].Add(new Edge<T>(from, to, weight));
        if (!directed)
            adjacency[to].Add(new Edge<T>(to, from, weight));
    }

    public List<Edge<T>> GetNeighbors(T v) =>
        adjacency.TryGetValue(v, out var list) ? list : new List<Edge<T>>();
}