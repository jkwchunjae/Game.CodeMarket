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
MarketMap.xlsx Sheet1 (2)
  0 1 2 3 4 5 6 7 8 9 0
8 _ _ _ _ _ _ _ _ _ _ _

7 _ _ _ _ _ _ _ _ _ _ _

6 _ _ _ _ _ _ _ _ _ _ _

5 _ _ _ _ _ _ _ _ _ _ _

4 _ _ _ _ _ _ _ _ _ _ _

3 _ _ _ _ _ _ _ _ _ _ _

2 g _ _ _ _ _ _ _ _ _ _
  ↕
1 g↔o←o←o←o _ _ _ _ _ _
    ↓     ↑
0 _ o _ _ o _ _ _ _ _ _
    ↓     ↑
9 _ o _ _ o _ _ _ _ _ _
    ↓     ↑
8 _ o _ _ o _ _ _ _ _ _
    ↓     ↑
7 _ o _ _ o _ _ _ _ _ _
    ↓     ↑
6 _ o _ _ o _ _ _ _ _ _
    ↓     ↑
5 _ o _ _ o _ _ _ _ _ _
    ↓     ↑
4 _ o _ _ o _ _ _ _ _ _
    ↓     ↑
3 _ o→o→o→o←o←o _ _ _ _
    ↓         ↑
2 _ o→o→o→o→o→o _ _ _ _

1 _ _ _ _ _ _ _ _ _ _ _

0 _ _ _ _ _ _ _ _ _ _ _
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
        // 진열대 왼쪽 통로 x=1은 y=11에서 y=2까지 내려간다.
        for (var y = 11; y > 2; y--)
            graph.nodes[1, y].CanGotoDown();
        // 진열대 오른쪽 통로 x=4는 y=3에서 y=11까지 올라간다.
        for (var y = 3; y < 11; y++)
            graph.nodes[4, y].CanGotoUp();
        // 진열대 위쪽 y=11은 x=4에서 x=1 방향(왼쪽)으로 이동한다.
        for (var x = 4; x > 1; x--)
            graph.nodes[x, 11].CanGotoLeft();
        // y=3: 왼쪽 통로에서 x=4로 들어가고, 오른쪽 끝(x=6)에서도 x=4로 들어간다.
        for (var x = 1; x < 4; x++)
            graph.nodes[x, 3].CanGotoRight();
        for (var x = 6; x > 4; x--)
            graph.nodes[x, 3].CanGotoLeft();
        // 계산대 앞 통로 y=2는 왼쪽에서 오른쪽으로 이동하고, (6,2)에서 (6,3)으로 올라간다.
        for (var x = 1; x < 6; x++)
            graph.nodes[x, 2].CanGotoRight();
        graph.nodes[6, 2].CanGotoUp();

        // 차고 양방향 통로: (0,12), (0,11), (1,11)
        graph.nodes[0, 11].CanGotoUp();
        graph.nodes[0, 12].CanGotoDown();
        graph.nodes[0, 11].CanGotoRight();
        graph.nodes[1, 11].CanGotoLeft();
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
