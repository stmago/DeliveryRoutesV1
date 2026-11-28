namespace Backend;

public class ShortestPaths
{
    private readonly Dictionary<string, Dictionary<string, double>> distances = new();
    private readonly Dictionary<string, Dictionary<string, string?>> previous = new();

    public ShortestPaths(Graph<string> graph, IEnumerable<string> sources)
    {
        foreach (var s in sources.Distinct())
        {
            if (!distances.ContainsKey(s))
                RunDijkstra(graph, s);
        }
    }

    private void RunDijkstra(Graph<string> graph, string source)
    {
        var dist = new Dictionary<string, double>();
        var prev = new Dictionary<string, string?>();
        foreach (var v in graph.Vertices)
        {
            dist[v] = double.PositiveInfinity;
            prev[v] = null;
        }

        dist[source] = 0;
        var pq = new PriorityQueue<string, double>();
        pq.Enqueue(source, 0);

        while (pq.TryDequeue(out var u, out var du))
        {
            if (du > dist[u]) continue;
            foreach (var edge in graph.GetNeighbors(u))
            {
                var alt = dist[u] + edge.Weight;
                if (alt < dist[edge.To])
                {
                    dist[edge.To] = alt;
                    prev[edge.To] = u;
                    pq.Enqueue(edge.To, alt);
                }
            }
        }

        distances[source] = dist;
        previous[source] = prev;
    }

    public double Distance(string from, string to)
    {
        if (!distances.TryGetValue(from, out var d))
            throw new InvalidOperationException($"No se calcularon rutas desde {from}.");
        return d[to];
    }

    public List<string> PathBetween(string from, string to)
    {
        if (from == to) return new List<string> { from };
        if (!previous.TryGetValue(from, out var prev))
            throw new InvalidOperationException($"No se calcularon rutas desde {from}.");

        if (double.IsPositiveInfinity(Distance(from, to)))
            throw new InvalidOperationException($"No hay camino de {from} a {to}.");

        var path = new List<string>();
        var current = (string?)to;
        while (current != null)
        {
            path.Add(current);
            current = prev[current];
        }
        path.Reverse();
        if (path[0] != from)
            throw new InvalidOperationException($"No hay camino de {from} a {to}.");
        return path;
    }
}