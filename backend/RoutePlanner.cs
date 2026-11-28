namespace Backend;

public class RoutePlanner
{
    private readonly IReadOnlyList<Package> packages;
    private readonly string start;
    private readonly ShortestPaths paths;
    private readonly Random random;

    public RoutePlanner(Graph<string> city, IReadOnlyList<Package> packages, string start, int seed = 42)
    {
        this.packages = packages;
        this.start = start;
        this.random = new Random(seed);

        var sources = new HashSet<string> { start };
        foreach (var p in packages)
        {
            sources.Add(p.Pickup);
            sources.Add(p.Delivery);
        }
        paths = new ShortestPaths(city, sources);
    }

    public ShortestPaths Paths => paths;
    public List<string> PathBetween(string from, string to) => paths.PathBetween(from, to);

    public double TotalDistance(List<Stop> route)
    {
        double total = 0;
        var current = start;
        foreach (var stop in route)
        {
            total += paths.Distance(current, stop.Location);
            current = stop.Location;
        }
        return total;
    }

    public bool IsValid(List<Stop> route)
    {
        var picked = new HashSet<int>();
        var delivered = new HashSet<int>();
        foreach (var stop in route)
        {
            if (stop.Kind == StopKind.Pickup)
            {
                if (picked.Contains(stop.PackageId)) return false;
                picked.Add(stop.PackageId);
            }
            else
            {
                if (!picked.Contains(stop.PackageId)) return false;
                if (delivered.Contains(stop.PackageId)) return false;
                delivered.Add(stop.PackageId);
            }
        }
        return picked.SetEquals(delivered) && picked.Count == packages.Count;
    }

    public List<Stop> Plan()
    {
        var best = BuildGreedy();
        best = ImproveRelocation(best);
        var bestCost = TotalDistance(best);

        const int restarts = 15;
        for (int r = 0; r < restarts; r++)
        {
            var candidate = BuildInsertion();
            candidate = ImproveRelocation(candidate);
            var cost = TotalDistance(candidate);
            if (cost < bestCost)
            {
                best = candidate;
                bestCost = cost;
            }
        }
        return best;
    }

    private List<Stop> BuildGreedy()
    {
        var route = new List<Stop>();
        var picked = new HashSet<int>();
        var delivered = new HashSet<int>();
        var current = start;

        while (delivered.Count < packages.Count)
        {
            Stop? bestStop = null;
            double bestDist = double.PositiveInfinity;

            foreach (var p in packages)
            {
                if (!picked.Contains(p.Id))
                {
                    var d = paths.Distance(current, p.Pickup);
                    if (d < bestDist)
                    {
                        bestDist = d;
                        bestStop = new Stop(p.Pickup, StopKind.Pickup, p.Id);
                    }
                }
                else if (!delivered.Contains(p.Id))
                {
                    var d = paths.Distance(current, p.Delivery);
                    if (d < bestDist)
                    {
                        bestDist = d;
                        bestStop = new Stop(p.Delivery, StopKind.Delivery, p.Id);
                    }
                }
            }

            if (bestStop == null) break;
            route.Add(bestStop.Value);
            current = bestStop.Value.Location;
            if (bestStop.Value.Kind == StopKind.Pickup) picked.Add(bestStop.Value.PackageId);
            else delivered.Add(bestStop.Value.PackageId);
        }
        return route;
    }

    private List<Stop> BuildInsertion()
    {
        var order = packages.OrderBy(_ => random.Next()).ToList();
        var route = new List<Stop>();

        foreach (var p in order)
        {
            var pickup = new Stop(p.Pickup, StopKind.Pickup, p.Id);
            var delivery = new Stop(p.Delivery, StopKind.Delivery, p.Id);

            int bestI = 0, bestJ = 0;
            double bestCost = double.PositiveInfinity;

            for (int i = 0; i <= route.Count; i++)
            {
                for (int j = i; j <= route.Count; j++)
                {
                    var candidate = new List<Stop>(route);
                    candidate.Insert(i, pickup);
                    candidate.Insert(j + 1, delivery);
                    var cost = TotalDistance(candidate);
                    if (cost < bestCost)
                    {
                        bestCost = cost;
                        bestI = i;
                        bestJ = j;
                    }
                }
            }

            route.Insert(bestI, pickup);
            route.Insert(bestJ + 1, delivery);
        }
        return route;
    }

    private List<Stop> ImproveRelocation(List<Stop> route)
    {
        var bestRoute = new List<Stop>(route);
        var bestCost = TotalDistance(bestRoute);
        bool improved = true;

        while (improved)
        {
            improved = false;
            foreach (var p in packages)
            {
                var reduced = bestRoute.Where(s => s.PackageId != p.Id).ToList();
                var pickup = new Stop(p.Pickup, StopKind.Pickup, p.Id);
                var delivery = new Stop(p.Delivery, StopKind.Delivery, p.Id);

                double bestInsertCost = double.PositiveInfinity;
                List<Stop>? bestCandidate = null;

                for (int i = 0; i <= reduced.Count; i++)
                {
                    for (int j = i; j <= reduced.Count; j++)
                    {
                        var candidate = new List<Stop>(reduced);
                        candidate.Insert(i, pickup);
                        candidate.Insert(j + 1, delivery);
                        var cost = TotalDistance(candidate);
                        if (cost < bestInsertCost)
                        {
                            bestInsertCost = cost;
                            bestCandidate = candidate;
                        }
                    }
                }

                if (bestCandidate != null && bestInsertCost < bestCost - 1e-6)
                {
                    bestRoute = bestCandidate;
                    bestCost = bestInsertCost;
                    improved = true;
                }
            }
        }
        return bestRoute;
    }
}