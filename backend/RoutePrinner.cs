namespace Backend;

public static class RoutePrinter
{
    public static void Print(
        List<Stop> route,
        RoutePlanner planner,
        string start,
        int packageCount,
        int vertexCount,
        int streetCount,
        int oneWayCount)
    {
        Console.WriteLine($"Posición inicial: {start}");
        Console.WriteLine($"Paquetes: {packageCount}");
        Console.WriteLine($"Ubicaciones: {vertexCount}");
        Console.WriteLine($"Calles: {streetCount} ({oneWayCount} de un solo sentido)");
        Console.WriteLine();

        var current = start;
        int stopNo = 0;
        int i = 0;

        while (i < route.Count)
        {
            var loc = route[i].Location;
            var group = new List<Stop>();
            while (i < route.Count && route[i].Location == loc)
            {
                group.Add(route[i]);
                i++;
            }

            stopNo++;
            double meters = planner.Paths.Distance(current, loc);

            var deliveries = group.Where(s => s.Kind == StopKind.Delivery)
                                  .Select(s => s.PackageId).ToList();
            var pickups = group.Where(s => s.Kind == StopKind.Pickup)
                               .Select(s => s.PackageId).ToList();

            if (current == loc)
                Console.Write($"{stopNo}. En {loc}: ");
            else
                Console.Write($"{stopNo}. Ir de {current} a {loc} ({meters:F0} m): ");

            var actions = new List<string>();
            if (deliveries.Count > 0)
                actions.Add(deliveries.Count == 1
                    ? $"entregar paquete {deliveries[0]}"
                    : $"entregar paquetes {string.Join(" y ", deliveries)}");
            if (pickups.Count > 0)
                actions.Add(pickups.Count == 1
                    ? $"recoger paquete {pickups[0]}"
                    : $"recoger paquetes {string.Join(" y ", pickups)}");

            Console.WriteLine(string.Join(" y ", actions) + ".");

            if (current != loc)
            {
                var path = planner.PathBetween(current, loc);
                Console.WriteLine($"   Camino: {string.Join(" -> ", path)}");
            }

            current = loc;
        }

        Console.WriteLine();
        Console.WriteLine("Todos los paquetes fueron recogidos y entregados.");
        Console.WriteLine($"Recorrido total: {planner.TotalDistance(route) / 1000.0:F2} km");
    }
}