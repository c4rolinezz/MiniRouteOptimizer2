using MiniRouteOptimizer.Models;

namespace MiniRouteOptimizer.Services;

public sealed class CityGraph
{
    private readonly Dictionary<string, List<Edge>> _graph = new();

    public void AddConnection(string from, string to, int cost)
    {
        if (cost < 0)
            throw new ArgumentException("O custo da conexão não pode ser negativo.");

        if (!_graph.ContainsKey(from))
            _graph[from] = new List<Edge>();

        if (!_graph.ContainsKey(to))
            _graph[to] = new List<Edge>();

        _graph[from].Add(new Edge(from, to, cost));
    }

    public IReadOnlyCollection<string> GetVertices()
    {
        return _graph.Keys.ToList();
    }

    public IReadOnlyCollection<Edge> GetEdges()
    {
        return _graph.Values
                     .SelectMany(edges => edges)
                     .ToList();
    }

    public IReadOnlyCollection<Edge> GetNeighbors(string vertex)
    {
        if (_graph.TryGetValue(vertex, out var neighbors))
            return neighbors;

        return Array.Empty<Edge>();
    }
}