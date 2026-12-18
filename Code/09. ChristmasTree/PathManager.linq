<Query Kind="Program">
  <Namespace>System.Threading.Tasks</Namespace>
</Query>

#load "./StoreMap"
#load "./ShelfGroup"
#load "./Node"

interface IPathManager
{
    /// <summary>
    /// en: Return a shortest path that includes both endpoints. Return an empty array if the destination is unreachable.<br />
    /// ko: 시작점과 도착점을 포함하는 최단 경로. 도달할 수 없으면 빈 배열을 반환한다.
    /// </summary>
    MyCell[] GetPath(MyCell start, MyCell end, StartEnd[] excepted);

    /// <summary>
    /// en: Return the candidate with the shortest path. On a tie, return the first candidate. Return null if none can be reached.<br />
    /// ko: 최단 경로가 가장 짧은 후보를 반환한다. 거리가 같으면 먼저 나온 후보를, 도달 가능한 후보가 없으면 null을 반환한다.
    /// </summary>
    MyCell? GetNearest(MyCell start, IEnumerable<MyCell> candidates);
}

record StartEnd(MyCell Start, MyCell End);
class PathManager : IPathManager
{
    private readonly IStoreMap _map;
    private readonly IGraph _graph;
    private readonly Dictionary<StartEnd, MyCell[]> _cache = new();
    
    public PathManager(IStoreMap map)
    {
        _map = map;
        _graph = Graph.Create(map);
    }
    
    private MyCell[] GetPathFromCache(MyCell start, MyCell end)
    {
        if (_cache.Any(x => x.Key.Start.Equal(start) && x.Key.End.Equal(end)))
        {
            var cached = _cache.FirstOrDefault(x => x.Key.Start.Equal(start) && x.Key.End.Equal(end));
            return cached.Value;
        }
        else
        {
            return null;
        }
    }

    public MyCell? GetNearest(MyCell start, IEnumerable<MyCell> candidates)
    {
        MyCell? nearest = null;
        var shortestLength = int.MaxValue;
        foreach (var candidate in candidates)
        {
            var length = GetPath(start, candidate, Array.Empty<StartEnd>()).Length;
            if (length == 0 || length >= shortestLength)
                continue;

            nearest = candidate;
            shortestLength = length;
            if (length == 1)
                break;
        }

        return nearest;
    }

    public MyCell[] GetPath(MyCell start, MyCell end, StartEnd[] excepted)
    {
        if (excepted.Count() == 0)
        {
            var cached = GetPathFromCache(start, end);
            if (cached != null)
                return cached;
        }
        
        var startNode = _graph.GetNode(start.X, start.Y);
        var endNode = _graph.GetNode(end.X, end.Y);
        var queue = new Queue<INode>();
        // en: Record which nodes were visited and their predecessors for path reconstruction.
        // ko: 방문 여부와 경로 복원에 필요한 이전 노드를 함께 기록한다.
        var previous = new Dictionary<INode, INode?> { [startNode] = null };
        queue.Enqueue(startNode);

        // en: Use BFS to find a shortest path because every edge has the same cost.
        // ko: 모든 간선의 이동 비용이 같으므로 BFS로 최단 경로를 찾는다.
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            if (current == endNode)
            {
                var path = new List<MyCell>();
                for (INode? node = current; node is not null; node = previous[node])
                {
                    path.Add(new MyCell(node.X, node.Y));
                }
                path.Reverse();
                var result = path.ToArray();
                if (excepted.Count() == 0)
                {
                    _cache[new StartEnd(start, end)] = result;
                }
                return result;
            }

            foreach (var next in current.Next)
            {
                if (excepted.Any(edge => edge.Start.X == current.X && edge.Start.Y == current.Y &&
                                         edge.End.X == next.X && edge.End.Y == next.Y))
                    continue;

                if (previous.TryAdd(next, current))
                    queue.Enqueue(next);
            }
        }

        return Array.Empty<MyCell>();
    }
}
