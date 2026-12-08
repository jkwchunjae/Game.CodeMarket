<Query Kind="Program">
  <Namespace>System.Threading.Tasks</Namespace>
</Query>

#load "./Types"

interface IPathManager
{
    /// <summary>시작점과 도착점을 포함하는 최단 경로. 도달할 수 없으면 빈 배열을 반환한다.</summary>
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
        // 0은 통행 셀이 아닌 좌표를 뜻한다.
        for (var i = 0; i < RouteCells.Length; i++)
            indices[RouteCells[i]] = i + 1;

        return indices;
    }

    // MarketMap.xlsx의 방향 화살표를 단위 비용 간선으로 사용해 Floyd–Warshall 최단 거리를 계산했다.
    // RouteCells는 y * Width + x 순서이며, FirstSteps의 행과 열도 같은 순서다.
    // 같은 길이의 경로가 여럿이면 다음 셀의 인덱스가 작은 방향을 사용한다.
    // '.'은 이동할 필요가 없거나 도달할 수 없는 경우다.
    private static readonly int[] RouteCells =
        {
            24, 25, 26, 27, 28, 29, 30, 35, 36, 37, 38, 39,
            40, 41, 46, 49, 52, 57, 60, 63, 68, 71, 74, 79,
            82, 85, 90, 93, 96, 101, 102, 103, 104, 105, 106, 107,
            115, 126, 137, 148, 159, 170, 181, 192, 203, 204,
        };
    private static readonly string[] FirstSteps =
        {
            ".RRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRR", // (2, 2)
            "R.RRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRR", // (3, 2)
            "RR.RRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRR", // (4, 2)
            "RRR.RRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRR", // (5, 2)
            "RRRR.RRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRR", // (6, 2)
            "RRRRR.RRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRR", // (7, 2)
            "UUUUUU.UUUUUUUUUUUUUUUUUUUUUUUUUUUUUUUUUUUUUUU", // (8, 2)
            "DDDDDDD.DDDDDDUUDUUDUUDUUDUUDUUUUDDDUUUUUUUUUU", // (2, 3)
            "LLLLLLLL.LLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLL", // (3, 3)
            "LLLLLLLLL.LLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLL", // (4, 3)
            "LLLDDDDLLL.DDDLLDLLDLLDLLDLLDLLLLDDDLLLLLLLLLL", // (5, 3)
            "LLLLLLLLLLL.LLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLL", // (6, 3)
            "LLLLLLLLLLLL.LLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLL", // (7, 3)
            "LLLLLLLLLLLLL.LUULUULUULUULUULLLUUUUUUUUUUUUUU", // (8, 3)
            "UUUUUUUUUUUUUU.UUUUUUUUUUUUUUUUUUUUUUUUUUUUUUU", // (2, 4)
            "DDDDDDDDDDDDDDD.DDDDDDDDDDDDDDDDDDDDDDDDDDDDDD", // (5, 4)
            "UUUUUUUUUUUUUUUU.UUUUUUUUUUUUUUUUUUUUUUUUUUUUU", // (8, 4)
            "UUUUUUUUUUUUUUUUU.UUUUUUUUUUUUUUUUUUUUUUUUUUUU", // (2, 5)
            "DDDDDDDDDDDDDDDDDD.DDDDDDDDDDDDDDDDDDDDDDDDDDD", // (5, 5)
            "UUUUUUUUUUUUUUUUUUU.UUUUUUUUUUUUUUUUUUUUUUUUUU", // (8, 5)
            "UUUUUUUUUUUUUUUUUUUU.UUUUUUUUUUUUUUUUUUUUUUUUU", // (2, 6)
            "DDDDDDDDDDDDDDDDDDDDD.DDDDDDDDDDDDDDDDDDDDDDDD", // (5, 6)
            "UUUUUUUUUUUUUUUUUUUUUU.UUUUUUUUUUUUUUUUUUUUUUU", // (8, 6)
            "UUUUUUUUUUUUUUUUUUUUUUU.UUUUUUUUUUUUUUUUUUUUUU", // (2, 7)
            "DDDDDDDDDDDDDDDDDDDDDDDD.DDDDDDDDDDDDDDDDDDDDD", // (5, 7)
            "UUUUUUUUUUUUUUUUUUUUUUUUU.UUUUUUUUUUUUUUUUUUUU", // (8, 7)
            "UUUUUUUUUUUUUUUUUUUUUUUUUU.UUUUUUUUUUUUUUUUUUU", // (2, 8)
            "DDDDDDDDDDDDDDDDDDDDDDDDDDD.DDDDDDDDDDDDDDDDDD", // (5, 8)
            "UUUUUUUUUUUUUUUUUUUUUUUUUUUU.UUUUUUUUUUUUUUUUU", // (8, 8)
            "RRRRRRRRRRRRRRRRRRRRRRRRRRRRR.RRRRRRRRRRRRRRRR", // (2, 9)
            "RRRRRRRRRRRRRRRRRRRRRRRRRRRRRR.RRRRRRRRRRRRRRR", // (3, 9)
            "RRRRRRRRRRRRRRRRRRRRRRRRRRRRRRR.RRRRRRRRRRRRRR", // (4, 9)
            "DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD.DDDUUUUUUUUUU", // (5, 9)
            "LLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLL.LLLLLLLLLLLL", // (6, 9)
            "LLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLL.LLLLLLLLLLL", // (7, 9)
            "LLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLL.LLLLLLLLLL", // (8, 9)
            "DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD.UUUUUUUUU", // (5, 10)
            "DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD.UUUUUUUU", // (5, 11)
            "DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD.UUUUUUU", // (5, 12)
            "DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD.UUUUUU", // (5, 13)
            "DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD.UUUUU", // (5, 14)
            "DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD.UUUU", // (5, 15)
            "DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD.UUU", // (5, 16)
            "DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD.UU", // (5, 17)
            "DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD.R", // (5, 18)
            "LLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLL.", // (6, 18)
        };

    private static readonly int[] RouteIndices = CreateRouteIndices();
}
