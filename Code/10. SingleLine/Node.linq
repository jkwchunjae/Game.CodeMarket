<Query Kind="Program">
  <Namespace>System.Threading.Tasks</Namespace>
</Query>

#load "../basecode"
#load "./ShelfGroup"
#load "./StoreMap"

// en: Map layout
// ko: 맵 구조
// en: cell
// ko: 셀
// en: g: garage
// ko: g: 차고
// en: d: delivery
// ko: d: 배송
// en: r: register
// ko: r: 계산대
// en: s: shelf
// ko: s: 선반
// en: _: empty (dont care)
// ko: _: 빈칸 (무관)
//
// en: direction: ←→↔↕↑↓
// ko: 방향: ←→↔↕↑↓
/*
en: MarketMap.xlsx Sheet1
ko: MarketMap.xlsx의 Sheet1 시트
  0 1 2 3 4 5 6 7 8 9 0 1 2 3
8 _ _ _ _ _ _ o o _ _ _ _ _ _
              ↕ ↕
7 _ _ _ _ _ _ o o _ _ _ _ _ _
              ↕ ↕
6 _ _ _ _ _ _ o o _ _ _ _ _ _
              ↕ ↕
5 _ _ _ _ _ _ o o _ _ _ _ _ _
              ↕ ↕
4 _ _ _ _ _ _ o o _ _ _ _ _ _
              ↕ ↕
3 _ _ _ _ _ _ o o _ _ _ _ _ _
              ↕ ↕
2 _ _ _ _ _ _ o o _ _ _ _ _ _
              ↕ ↕
1 _ _ _ _ _ _ o o _ _ _ _ _ _
              ↕ ↕
0 _ _ _ _ _ _ o o _ _ _ _ _ _
              ↕ ↕
9 _ _ o→o→o→o↔o o↔o→o→o→o _ _
      ↑     ↓     ↑     ↓
8 _ _ o _ _ o _ _ o _ _ o _ _
      ↑     ↓     ↑     ↓
7 _ _ o _ _ o _ _ o _ _ o _ _
      ↑     ↓     ↑     ↓
6 _ _ o _ _ o _ _ o _ _ o _ _
      ↑     ↓     ↑     ↓
5 _ _ o _ _ o _ _ o _ _ o _ _
      ↑     ↓     ↑     ↓
4 _ _ o _ _ o _ _ o _ _ o _ _
      ↑     ↓     ↑     ↓
3 _ _ o←o←o←o←o←o←o←o←o←o _ _
      ↓             ↑
2 _ _ o→o→o→o→o→o→o→o _ _ _ _

1 _ _ _ _ _ _ _ _ _ _ _ _ _ _

0 _ _ _ _ _ _ _ _ _ _ _ _ _ _
*/

interface IGraph
{
    INode GetNode(int x, int y);
    string ToGridString();
}

class Graph : IGraph
{
    Node[,] nodes;
    
    public Graph(int width, int height)
    {
        nodes = new Node[width, height];

        for (var x = 0; x < width; x++)
        {
            for (var y = 0; y < height; y++)
            {
                nodes[x, y] = new Node(this, x, y);
            }
        }
    }

    public INode GetNode(int x, int y)
    {
        return nodes[x, y];
    }
    
    #region ToGridString
    public string ToGridString()
    {
        var width = nodes.GetLength(0);
        var height = nodes.GetLength(1);
        var lines = new List<string>();

        // en: Coordinate header
        // ko: 좌표 헤더
        lines.Add("  " + string.Join(" ", Enumerable.Range(0, width).Select(x => x % 10)));

        // en: Print the rows from the top. For horizontal arrows,
        // ko: 위쪽 행부터 출력한다. 수평 화살표는 출발 노드와 도착 노드의
        // en: check the outgoing and incoming connections to show bidirectional links.
        // ko: 연결 정보를 함께 확인해 양방향 연결도 표현한다.
        for (var y = height - 1; y >= 0; y--)
        {
            var row = new System.Text.StringBuilder();
            row.Append(y % 10).Append(' ');
            for (var x = 0; x < width; x++)
            {
                var node = nodes[x, y];
                var connected = node.Up is not null || node.Down is not null ||
                    node.Left is not null || node.Right is not null;
                row.Append(connected ? node.CellType : "_");

                if (x < width - 1)
                {
                    var right = node.Right is not null;
                    var left = nodes[x + 1, y].Left is not null;
                    row.Append(right && left ? '↔' : right ? '→' : left ? '←' : ' ');
                }
            }
            lines.Add(row.ToString());

            if (y == 0)
                continue;

            var vertical = new System.Text.StringBuilder();
            vertical.Append("  ");
            for (var x = 0; x < width; x++)
            {
                var down = nodes[x, y].Down is not null;
                var up = nodes[x, y - 1].Up is not null;
                vertical.Append(down && up ? '↕' : down ? '↓' : up ? '↑' : ' ');
                if (x < width - 1)
                    vertical.Append(' ');
            }
            lines.Add(vertical.ToString());
        }

        return string.Join("\n", lines);
    }
    #endregion

    record Rect(int X, int Y, int Width, int Height)
    {
        /// <summary>
        /// en: The x-coordinate of the last cell inside the rectangle.<br/>
        /// ko: 사각형 안쪽 끝 x좌표
        /// </summary>
        public int XEnd => X + Width - 1;
        /// <summary>
        /// en: The y-coordinate of the last cell inside the rectangle.<br/>
        /// ko: 사각형 안쪽 끝 y좌표
        /// </summary>
        public int YEnd => Y + Height - 1;
    }
    /// <summary>
    /// en: Creates a graph object.
    /// ko: Graph를 객체를 만드는 함수.
    /// en: Keep Code Market-specific logic within this method.
    /// ko: 코드마켓의 컨텐츠 로직은 이 함수 안에만 존재해야한다.
    /// en: Keep IGraph and INode independent of game logic.
    /// ko: IGraph, INode에는 컨텐츠 로직이 들어있지 않은 순수 graph객체여야한다.
    /// </summary>
    public static IGraph Create(int width, int height)
    {
        var graph = new Graph(width, height);

        #region Connection
        // en: Aisle in front of the registers
        // ko: 계산대 앞 통로
        for (var x = 2; x < 9; x++)
            graph.nodes[x, 2].CanGotoRight();
        graph.nodes[9, 2].CanGotoUp();
        for (var x = 11; x > 2; x--)
            graph.nodes[x, 3].CanGotoLeft();
        graph.nodes[2, 3].CanGotoDown();

        // en: Both display aisles go up from y=3 and turn right at y=9.
        // ko: 두 진열대 통로는 y=3에서 올라가 y=9에서 오른쪽으로 돈다.
        foreach (var left in new[] { 2, 8 })
        {
            var right = left + 3;
            for (var y = 3; y < 9; y++)
            {
                graph.nodes[left, y].CanGotoUp();
                graph.nodes[right, y + 1].CanGotoDown();
            }
            for (var x = left; x < right; x++)
                graph.nodes[x, 9].CanGotoRight();
        }

        // en: Two-way garage aisle
        // ko: 차고 양방향 통로
        graph.nodes[5, 9].CanGotoRight();
        graph.nodes[6, 9].CanGotoLeft();
        graph.nodes[8, 9].CanGotoLeft();
        graph.nodes[7, 9].CanGotoRight();
        foreach (var x in new[] { 6, 7 })
        {
            for (var y = 9; y < 18; y++)
            {
                graph.nodes[x, y].CanGotoUp();
                graph.nodes[x, y + 1].CanGotoDown();
            }
        }
        #endregion

        return graph;
    }
}


interface INode
{
    int X { get; }
    int Y { get; }
    string CellType { get; }

    /// en: A non-null node means the robot can move up.
    /// ko: 위로 올라갈 수 있는가? 객체가 있으면 갈 수 있다는 뜻.
    INode? Up { get; }
    INode? Down { get; }
    INode? Left { get; }
    INode? Right { get; }
    INode[] Next { get; }
}

class Node : INode
{
    public int X { get; init; }
    public int Y { get; init; }
    public string CellType { get; set; } = "o";

    public INode? Up { get; set; }
    public INode? Down { get; set; }
    public INode? Left { get; set; }
    public INode? Right { get; set; }
    
    public INode[] Next { get; private set; }

    private readonly IGraph _graph;

    public Node(IGraph graph, int x, int y)
    {
        _graph = graph;
        (X, Y) = (x, y);
        Next = [];
    }
    
    public void CanGotoUp()
    {
        Up = _graph.GetNode(X, Y + 1);
        Next = [..Next, Up];
    }
    public void CanGotoDown()
    {
        Down = _graph.GetNode(X, Y - 1);
        Next = [..Next, Down];
    }
    public void CanGotoLeft()
    {
        Left = _graph.GetNode(X - 1, Y);
        Next = [..Next, Left];
    }
    public void CanGotoRight()
    {
        Right = _graph.GetNode(X + 1, Y);
        Next = [..Next, Right];
    }
}
