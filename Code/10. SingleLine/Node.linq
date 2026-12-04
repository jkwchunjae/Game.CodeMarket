<Query Kind="Program">
  <Namespace>System.Threading.Tasks</Namespace>
</Query>

#load "../basecode"
#load "./ShelfGroup"
#load "./StoreMap"

// 맵 구조
// cell
// g: garage
// d: delivery
// r: register
// s: shelf
// _: empty (dont care)
//
// direction: ←→↔↕↑↓
/*
MarketMap.xlsx Sheet1
  0 1 2 3 4 5 6 7 8 9 0 1 2 3 4 5 6 7 8 9 0 1 2 3 4
8 _ _ _ _ _ _ o o _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _
              ↕ ↕
7 _ _ _ _ _ _ o o _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _
              ↕ ↕
6 _ _ _ _ _ _ o o _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _
              ↕ ↕
5 _ _ _ _ _ _ o o _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _
              ↕ ↕
4 _ _ _ _ _ _ o o _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _
              ↕ ↕
3 _ _ o←o←o←o↔o o↔o←o←o←o _ _ _ _ _ _ _ _ _ _ _ _ _
      ↓     ↑     ↓     ↑
2 _ _ o _ _ o _ _ o _ _ o _ _ _ _ _ _ _ _ _ _ _ _ _
      ↓     ↑     ↓     ↑
1 _ _ o _ _ o _ _ o _ _ o _ _ _ _ _ _ _ _ _ _ _ _ _
      ↓     ↑     ↓     ↑
0 _ _ o _ _ o _ _ o _ _ o _ _ _ _ _ _ _ _ _ _ _ _ _
      ↓     ↑     ↓     ↑
9 _ _ o _ _ o _ _ o _ _ o _ _ _ _ _ _ _ _ _ _ _ _ _
      ↓     ↑     ↓     ↑
8 _ _ o _ _ o _ _ o _ _ o _ _ _ _ _ _ _ _ _ _ _ _ _
      ↓     ↑     ↓     ↑
7 _ _ o _ _ o _ _ o _ _ o _ _ _ _ _ _ _ _ _ _ _ _ _
      ↓     ↑     ↓     ↑
6 _ _ o _ _ o _ _ o _ _ o _ _ _ _ _ _ _ _ _ _ _ _ _
      ↓     ↑     ↓     ↑
5 _ _ o _ _ o _ _ o _ _ o _ _ _ _ _ _ _ _ _ _ _ _ _
      ↓     ↑     ↓     ↑
4 _ _ o→o→o→o _ _ o→o→o→o _ _ _ _ _ _ _ _ _ _ _ _ _
      ↓     ↑     ↓     ↑
3 _ _ o←o←o←o←o←o←o←o←o←o _ _ _ _ _ _ _ _ _ _ _ _ _
      ↓             ↑   ↑
2 _ _ o→o→o→o→o→o→o→o→o→o _ _ _ _ _ _ _ _ _ _ _ _ _

1 _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _

0 _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _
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

        // 좌표 헤더
        lines.Add("  " + string.Join(" ", Enumerable.Range(0, width).Select(x => x % 10)));

        // 위쪽 행부터 출력한다. 수평 화살표는 출발 노드와 도착 노드의
        // 연결 정보를 함께 확인해 양방향 연결도 표현한다.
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
        /// <summary>사각형 안쪽 끝 x좌표</summary>
        public int XEnd => X + Width - 1;
        /// <summary>사각형 안쪽 끝 y좌표</summary>
        public int YEnd => Y + Height - 1;
    }
    /// <summary>
    /// Graph를 객체를 만드는 함수.
    /// 코드마켓의 컨텐츠 로직은 이 함수 안에만 존재해야한다.
    /// IGraph, INode에는 컨텐츠 로직이 들어있지 않은 순수 graph객체여야한다.
    /// </summary>
    public static IGraph Create(int width, int height)
    {
        var graph = new Graph(width, height);

        #region Connection
        // 계산대 앞 통로
        graph.nodes[2, 2].CanGotoRight();
        graph.nodes[3, 2].CanGotoRight();
        graph.nodes[4, 2].CanGotoRight();
        graph.nodes[5, 2].CanGotoRight();
        graph.nodes[6, 2].CanGotoRight();
        graph.nodes[7, 2].CanGotoRight();
        graph.nodes[8, 2].CanGotoRight();
        graph.nodes[9, 2].CanGotoRight();
        graph.nodes[9, 2].CanGotoUp();
        graph.nodes[10, 2].CanGotoRight();
        graph.nodes[11, 2].CanGotoUp();
        graph.nodes[11, 3].CanGotoLeft();
        graph.nodes[10, 3].CanGotoLeft();
        graph.nodes[9, 3].CanGotoLeft();
        graph.nodes[8, 3].CanGotoLeft();
        graph.nodes[7, 3].CanGotoLeft();
        graph.nodes[6, 3].CanGotoLeft();
        graph.nodes[5, 3].CanGotoLeft();
        graph.nodes[4, 3].CanGotoLeft();
        graph.nodes[3, 3].CanGotoLeft();
        graph.nodes[2, 3].CanGotoDown();

        // 왼쪽 진열대 통로
        graph.nodes[2, 13].CanGotoDown();
        graph.nodes[2, 12].CanGotoDown();
        graph.nodes[2, 11].CanGotoDown();
        graph.nodes[2, 10].CanGotoDown();
        graph.nodes[2, 9].CanGotoDown();
        graph.nodes[2, 8].CanGotoDown();
        graph.nodes[2, 7].CanGotoDown();
        graph.nodes[2, 6].CanGotoDown();
        graph.nodes[2, 5].CanGotoDown();
        graph.nodes[2, 4].CanGotoRight();
        graph.nodes[3, 4].CanGotoRight();
        graph.nodes[4, 4].CanGotoRight();
        graph.nodes[5, 4].CanGotoUp();
        graph.nodes[5, 5].CanGotoUp();
        graph.nodes[5, 6].CanGotoUp();
        graph.nodes[5, 7].CanGotoUp();
        graph.nodes[5, 8].CanGotoUp();
        graph.nodes[5, 9].CanGotoUp();
        graph.nodes[5, 10].CanGotoUp();
        graph.nodes[5, 11].CanGotoUp();
        graph.nodes[5, 12].CanGotoUp();
        graph.nodes[5, 13].CanGotoLeft();
        graph.nodes[4, 13].CanGotoLeft();
        graph.nodes[3, 13].CanGotoLeft();
        graph.nodes[2, 4].CanGotoDown();
        graph.nodes[5, 3].CanGotoUp();

        // 오른쪽 진열대 통로
        graph.nodes[8, 13].CanGotoDown();
        graph.nodes[8, 12].CanGotoDown();
        graph.nodes[8, 11].CanGotoDown();
        graph.nodes[8, 10].CanGotoDown();
        graph.nodes[8, 9].CanGotoDown();
        graph.nodes[8, 8].CanGotoDown();
        graph.nodes[8, 7].CanGotoDown();
        graph.nodes[8, 6].CanGotoDown();
        graph.nodes[8, 5].CanGotoDown();
        graph.nodes[8, 4].CanGotoRight();
        graph.nodes[9, 4].CanGotoRight();
        graph.nodes[10, 4].CanGotoRight();
        graph.nodes[11, 4].CanGotoUp();
        graph.nodes[11, 5].CanGotoUp();
        graph.nodes[11, 6].CanGotoUp();
        graph.nodes[11, 7].CanGotoUp();
        graph.nodes[11, 8].CanGotoUp();
        graph.nodes[11, 9].CanGotoUp();
        graph.nodes[11, 10].CanGotoUp();
        graph.nodes[11, 11].CanGotoUp();
        graph.nodes[11, 12].CanGotoUp();
        graph.nodes[11, 13].CanGotoLeft();
        graph.nodes[10, 13].CanGotoLeft();
        graph.nodes[9, 13].CanGotoLeft();
        graph.nodes[8, 4].CanGotoDown();
        graph.nodes[11, 3].CanGotoUp();

        // 차고 양방향 통로
        graph.nodes[5, 13].CanGotoRight();
        graph.nodes[6, 13].CanGotoLeft();
        graph.nodes[6, 13].CanGotoUp();
        graph.nodes[6, 14].CanGotoUp();
        graph.nodes[6, 15].CanGotoUp();
        graph.nodes[6, 16].CanGotoUp();
        graph.nodes[6, 17].CanGotoUp();
        graph.nodes[6, 18].CanGotoDown();
        graph.nodes[6, 17].CanGotoDown();
        graph.nodes[6, 16].CanGotoDown();
        graph.nodes[6, 15].CanGotoDown();
        graph.nodes[6, 14].CanGotoDown();
        graph.nodes[8, 13].CanGotoLeft();
        graph.nodes[7, 13].CanGotoRight();
        graph.nodes[7, 13].CanGotoUp();
        graph.nodes[7, 14].CanGotoUp();
        graph.nodes[7, 15].CanGotoUp();
        graph.nodes[7, 16].CanGotoUp();
        graph.nodes[7, 17].CanGotoUp();
        graph.nodes[7, 18].CanGotoDown();
        graph.nodes[7, 17].CanGotoDown();
        graph.nodes[7, 16].CanGotoDown();
        graph.nodes[7, 15].CanGotoDown();
        graph.nodes[7, 14].CanGotoDown();
        #endregion

        return graph;
    }
}


interface INode
{
    int X { get; }
    int Y { get; }
    string CellType { get; }

    /// 위로 올라갈 수 있는가? 객체가 있으면 갈 수 있다는 뜻.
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
