<Query Kind="Program">
  <Namespace>System.Threading.Tasks</Namespace>
</Query>

#load "./Types"

interface IPathManager
{
    /// <summary>
    /// en: Returns the shortest path, including the start and destination. Returns an empty array if the destination is unreachable.<br/>
    /// ko: 시작점과 도착점을 포함하는 최단 경로. 도달할 수 없으면 빈 배열을 반환한다.
    /// </summary>
    MyCell[] GetPath(MyCell start, MyCell end);
}

class PathManager : IPathManager
{
    private const int Width = 11;
    private const int Height = 19;

    public PathManager() { }

    private static int GetCellIndex(MyCell cell)
    {
        if (cell.X < 0 || cell.X >= Width || cell.Y < 0 || cell.Y >= Height)
            return -1;

        return cell.Y * Width + cell.X;
    }

    public MyCell[] GetPath(MyCell start, MyCell end)
    {
        var current = GetCellIndex(start);
        var target = GetCellIndex(end);
        if (current < 0 || target < 0)
            return Array.Empty<MyCell>();

        var from = RouteIndices[current] - 1;
        var to = RouteIndices[target] - 1;
        if (current == target)
            return new[] { start };
        if (from < 0 || to < 0 || FirstSteps[from][to] == '.')
            return Array.Empty<MyCell>();

        var path = new List<MyCell> { start };
        while (current != target)
        {
            current += FirstSteps[from][to] switch
            {
                'U' => Width,
                'D' => -Width,
                'L' => -1,
                'R' => 1,
                _ => throw new InvalidOperationException("최단 경로 테이블에 이동 방향이 없습니다.")
            };
            path.Add(new MyCell(current % Width, current / Width));
            from = RouteIndices[current] - 1;
        }

        return path.ToArray();
    }

    private static int[] CreateRouteIndices()
    {
        var indices = new int[Width * Height];
        // en: 0 marks a coordinate outside the walkable cells.
        // ko: 0은 통행 셀이 아닌 좌표를 뜻한다.
        for (var i = 0; i < RouteCells.Length; i++)
            indices[RouteCells[i]] = i + 1;

        return indices;
    }

    // en: Floyd–Warshall computed the shortest distances using the direction arrows on "Sheet1 (2)" in MarketMap.xlsx as unit-cost edges.
    // ko: MarketMap.xlsx "Sheet1 (2)"의 방향 화살표를 단위 비용 간선으로 사용해 Floyd–Warshall 최단 거리를 계산했다.
    // en: RouteCells is ordered by y * Width + x. The rows and columns of FirstSteps follow the same order.
    // ko: RouteCells는 y * Width + x 순서이며, FirstSteps의 행과 열도 같은 순서다.
    // en: When paths tie in length, choose the direction leading to the next cell with the lowest index.
    // ko: 같은 길이의 경로가 여럿이면 다음 셀의 인덱스가 작은 방향을 사용한다.
    // en: '.' means no move is needed or the destination is unreachable.
    // ko: '.'은 이동할 필요가 없거나 도달할 수 없는 경우다.
    private static readonly int[] RouteCells =
        {
            23, 24, 25, 26, 27, 28, 34, 35, 36, 37, 38, 39,
            45, 48, 56, 59, 67, 70, 78, 81, 89, 92, 100, 103,
            111, 114, 121, 122, 123, 124, 125, 132,
        };
    private static readonly string[] FirstSteps =
        {
            ".RRRRRRRRRRRRRRRRRRRRRRRRRRRRRRR", // (1, 2)
            "R.RRRRRRRRRRRRRRRRRRRRRRRRRRRRRR", // (2, 2)
            "RR.RRRRRRRRRRRRRRRRRRRRRRRRRRRRR", // (3, 2)
            "RRR.RRRRRRRRRRRRRRRRRRRRRRRRRRRR", // (4, 2)
            "RRRR.RRRRRRRRRRRRRRRRRRRRRRRRRRR", // (5, 2)
            "UUUUU.UUUUUUUUUUUUUUUUUUUUUUUUUU", // (6, 2)
            "DDDDDD.RRRDDRRRRRRRRRRRRRRRRRRRR", // (1, 3)
            "RRRRRRR.RRRRRRRRRRRRRRRRRRRRRRRR", // (2, 3)
            "RRRRRRRR.RRRRRRRRRRRRRRRRRRRRRRR", // (3, 3)
            "UUUUUUUUU.UUUUUUUUUUUUUUUUUUUUUU", // (4, 3)
            "LLLLLLLLLL.LLLLLLLLLLLLLLLLLLLLL", // (5, 3)
            "LLLLLLLLLLL.LLLLLLLLLLLLLLLLLLLL", // (6, 3)
            "DDDDDDDDDDDD.DDDDDDDDDDDDDDDDDDD", // (1, 4)
            "UUUUUUUUUUUUU.UUUUUUUUUUUUUUUUUU", // (4, 4)
            "DDDDDDDDDDDDDD.DDDDDDDDDDDDDDDDD", // (1, 5)
            "UUUUUUUUUUUUUUU.UUUUUUUUUUUUUUUU", // (4, 5)
            "DDDDDDDDDDDDDDDD.DDDDDDDDDDDDDDD", // (1, 6)
            "UUUUUUUUUUUUUUUUU.UUUUUUUUUUUUUU", // (4, 6)
            "DDDDDDDDDDDDDDDDDD.DDDDDDDDDDDDD", // (1, 7)
            "UUUUUUUUUUUUUUUUUUU.UUUUUUUUUUUU", // (4, 7)
            "DDDDDDDDDDDDDDDDDDDD.DDDDDDDDDDD", // (1, 8)
            "UUUUUUUUUUUUUUUUUUUUU.UUUUUUUUUU", // (4, 8)
            "DDDDDDDDDDDDDDDDDDDDDD.DDDDDDDDD", // (1, 9)
            "UUUUUUUUUUUUUUUUUUUUUUU.UUUUUUUU", // (4, 9)
            "DDDDDDDDDDDDDDDDDDDDDDDD.DDDDDDD", // (1, 10)
            "UUUUUUUUUUUUUUUUUUUUUUUUU.UUUUUU", // (4, 10)
            "RRRRRRRRRRRRRRRRRRRRRRRRRR.RRRRU", // (0, 11)
            "DDDDDDDDDDDDDDDDDDDDDDDDDDL.DDDL", // (1, 11)
            "LLLLLLLLLLLLLLLLLLLLLLLLLLLL.LLL", // (2, 11)
            "LLLLLLLLLLLLLLLLLLLLLLLLLLLLL.LL", // (3, 11)
            "LLLLLLLLLLLLLLLLLLLLLLLLLLLLLL.L", // (4, 11)
            "DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD.", // (0, 12)
        };

    private static readonly int[] RouteIndices = CreateRouteIndices();
}
