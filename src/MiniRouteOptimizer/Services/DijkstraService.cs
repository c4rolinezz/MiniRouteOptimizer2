using MiniRouteOptimizer.Models;

namespace MiniRouteOptimizer.Services;

public sealed class DijkstraService
{
    public RouteResult FindShortestPath(CityGraph graph, string origin, string destination)
    {
        var distances = new Dictionary<string, int>();
        var previous = new Dictionary<string, string?>();
        var queue = new PriorityQueue<string, int>();

        foreach (var vertex in graph.GetVertices())
        {
            distances[vertex] = int.MaxValue;
            previous[vertex] = null;
        }

        if (!distances.ContainsKey(origin) || !distances.ContainsKey(destination))
            return new RouteResult(Array.Empty<string>(), int.MaxValue);

        distances[origin] = 0;
        queue.Enqueue(origin, 0);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            if (current == destination)
                break;

            foreach (var edge in graph.GetNeighbors(current))
            {
                var newDistance = distances[current] + edge.Cost;

                if (newDistance < distances[edge.To])
                {
                    distances[edge.To] = newDistance;
                    previous[edge.To] = current;
                    queue.Enqueue(edge.To, newDistance);
                }
            }
        }

        if (distances[destination] == int.MaxValue)
            return new RouteResult(Array.Empty<string>(), int.MaxValue);

        var path = new List<string>();
        string? step = destination;

        while (step != null)
        {
            path.Add(step);
            step = previous[step];
        }

        path.Reverse();

        return new RouteResult(path, distances[destination]);
    }
}