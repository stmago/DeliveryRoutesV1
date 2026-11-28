using Backend;

class Program
{
    static void Main(string[] args)
    {
        string cityPath, packagesPath, start;

        if (args.Length >= 3)
        {
            cityPath = args[0];
            packagesPath = args[1];
            start = args[2];
        }
        else
        {
            Console.Write("Ruta de city.txt: ");
            cityPath = Console.ReadLine() ?? "";
            Console.Write("Ruta de packages.txt: ");
            packagesPath = Console.ReadLine() ?? "";
            Console.Write("Posición inicial: ");
            start = Console.ReadLine() ?? "";
        }

        try
        {
            var cityResult = CityFile.Load(cityPath);

            if (!cityResult.Graph.ContainsVertex(start))
                throw new FormatException($"La posición inicial '{start}' no existe en el mapa.");

            var packages = PackageFile.Load(packagesPath, cityResult.Graph);
            var planner = new RoutePlanner(cityResult.Graph, packages, start);

            foreach (var p in packages)
            {
                if (double.IsPositiveInfinity(planner.Paths.Distance(start, p.Pickup)))
                    throw new InvalidOperationException(
                        $"El punto de recogida {p.Pickup} (paquete {p.Id}) no es alcanzable desde {start}.");
                if (double.IsPositiveInfinity(planner.Paths.Distance(start, p.Delivery)))
                    throw new InvalidOperationException(
                        $"El punto de entrega {p.Delivery} (paquete {p.Id}) no es alcanzable desde {start}.");
            }

            var route = planner.Plan();

            if (!planner.IsValid(route))
                throw new InvalidOperationException("La ruta generada no es válida.");

            RoutePrinter.Print(
                route, planner, start,
                packages.Count,
                cityResult.Vertices.Count,
                cityResult.StreetCount,
                cityResult.OneWayCount);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.Exit(1);
        }
    }
}
