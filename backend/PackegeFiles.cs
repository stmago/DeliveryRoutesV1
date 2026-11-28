using System.Globalization;

namespace Backend;

public static class PackageFile
{
    public static List<Package> Load(string path, Graph<string> city)
    {
        var lines = File.ReadAllLines(path);
        var pickups = new Dictionary<int, (string loc, int line)>();
        var deliveries = new Dictionary<int, (string loc, int line)>();

        for (int i = 0; i < lines.Length; i++)
        {
            var raw = lines[i].Trim();
            int lineNo = i + 1;
            if (raw.Length == 0 || raw.StartsWith("#")) continue;

            var parts = raw.Split(',');
            if (parts.Length != 3)
                throw new FormatException(
                    $"packages.txt línea {lineNo}: se esperaban 3 campos, se encontraron {parts.Length}.");

            var loc = parts[0].Trim();
            var action = parts[1].Trim();
            var idStr = parts[2].Trim();

            if (loc.Length == 0 || !city.ContainsVertex(loc))
                throw new FormatException(
                    $"packages.txt línea {lineNo}: ubicación '{loc}' no existe en el mapa.");

            if (!int.TryParse(idStr, NumberStyles.Integer,
                    CultureInfo.InvariantCulture, out int id) || id <= 0)
                throw new FormatException(
                    $"packages.txt línea {lineNo}: número de paquete inválido '{idStr}'.");

            if (action.Equals("Pickup", StringComparison.OrdinalIgnoreCase))
            {
                if (pickups.ContainsKey(id))
                    throw new FormatException(
                        $"packages.txt línea {lineNo}: el paquete {id} tiene dos recogidas (línea {pickups[id].line}).");
                pickups[id] = (loc, lineNo);
            }
            else if (action.Equals("Delivery", StringComparison.OrdinalIgnoreCase))
            {
                if (deliveries.ContainsKey(id))
                    throw new FormatException(
                        $"packages.txt línea {lineNo}: el paquete {id} tiene dos entregas (línea {deliveries[id].line}).");
                deliveries[id] = (loc, lineNo);
            }
            else
            {
                throw new FormatException(
                    $"packages.txt línea {lineNo}: acción inválida '{action}' (Pickup o Delivery).");
            }
        }

        var allIds = new HashSet<int>(pickups.Keys);
        allIds.UnionWith(deliveries.Keys);

        foreach (var id in allIds)
        {
            if (!pickups.ContainsKey(id))
                throw new FormatException($"packages.txt: al paquete {id} le falta la recogida.");
            if (!deliveries.ContainsKey(id))
                throw new FormatException($"packages.txt: al paquete {id} le falta la entrega.");
        }

        var result = new List<Package>();
        foreach (var id in allIds.OrderBy(x => x))
            result.Add(new Package(id, pickups[id].loc, deliveries[id].loc));
        return result;
    }
}