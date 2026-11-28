using System.Globalization;

namespace Backend;

public static class CityFile
{
    public class Result
    {
        public Graph<string> Graph { get; set; } = null!;
        public int StreetCount { get; set; }
        public int OneWayCount { get; set; }
        public HashSet<string> Vertices { get; set; } = new();
    }

    public static Result Load(string path)
    {
        var graph = new Graph<string>(directed: true);
        var result = new Result { Graph = graph };
        var lines = File.ReadAllLines(path);
        var seen = new HashSet<(string, string)>();

        for (int i = 0; i < lines.Length; i++)
        {
            var raw = lines[i].Trim();
            int lineNo = i + 1;
            if (raw.Length == 0 || raw.StartsWith("#")) continue;

            var parts = raw.Split(',');
            if (parts.Length != 4)
                throw new FormatException(
                    $"city.txt línea {lineNo}: se esperaban 4 campos, se encontraron {parts.Length}.");

            var from = parts[0].Trim();
            var to = parts[1].Trim();
            var distStr = parts[2].Trim();
            var dirStr = parts[3].Trim();

            if (from.Length == 0 || to.Length == 0)
                throw new FormatException($"city.txt línea {lineNo}: ubicación vacía.");

            if (!int.TryParse(distStr, NumberStyles.Integer,
                    CultureInfo.InvariantCulture, out int dist) || dist <= 0)
                throw new FormatException(
                    $"city.txt línea {lineNo}: distancia inválida '{distStr}' (debe ser entero > 0).");

            bool twoWay;
            if (dirStr.Equals("TwoWay", StringComparison.OrdinalIgnoreCase)) twoWay = true;
            else if (dirStr.Equals("OneWay", StringComparison.OrdinalIgnoreCase)) twoWay = false;
            else throw new FormatException(
                $"city.txt línea {lineNo}: sentido inválido '{dirStr}' (TwoWay u OneWay).");

            var key = string.CompareOrdinal(from, to) < 0 ? (from, to) : (to, from);
            if (!seen.Add(key))
                throw new FormatException(
                    $"city.txt línea {lineNo}: calle duplicada entre {from} y {to}.");

            graph.AddVertex(from);
            graph.AddVertex(to);

            if (twoWay)
            {
                graph.AddEdge(from, to, dist);
                graph.AddEdge(to, from, dist);
            }
            else
            {
                graph.AddEdge(from, to, dist);
                result.OneWayCount++;
            }

            result.StreetCount++;
            result.Vertices.Add(from);
            result.Vertices.Add(to);
        }

        return result;
    }
}
