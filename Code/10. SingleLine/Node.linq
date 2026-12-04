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
case1)


  0 1 2 3 4 5 6 7 8 9 0 1 2 3 4 5 6 7 8 9
8 _ _ _ _ _ o→o o→o _ _ _ _ _ _ _ _ _ _ _
            ↑ ↓ ↑ ↓                     
7 _ _ _ _ _ o o o o _ _ _ _ _ _ _ _ _ _ _
            ↑ ↓ ↑ ↓                     
6 _ _ _ _ _ o o o o _ _ _ _ _ _ _ _ _ _ _
            ↑ ↓ ↑ ↓                     
5 _ _ o←o←o←o←o o←o←o←o←o _ _ _ _ _ _ _ _
      ↓     ↑     ↓     ↑               
4 _ _ o _ _ o _ _ o _ _ o _ _ _ _ _ _ _ _
      ↓     ↑     ↓     ↑               
3 _ _ o _ _ o _ _ o _ _ o _ _ _ _ _ _ _ _
      ↓     ↑     ↓     ↑               
2 _ _ o _ _ o _ _ o _ _ o _ _ _ _ _ _ _ _
      ↓     ↑     ↓     ↑               
1 _ _ o _ _ o _ _ o _ _ o _ _ _ _ _ _ _ _
      ↓     ↑     ↓     ↑               
0 _ _ o _ _ o _ _ o _ _ o _ _ _ _ _ _ _ _
      ↓     ↑     ↓     ↑               
9 _ _ o _ _ o _ _ o _ _ o _ _ _ _ _ _ _ _
      ↓     ↑     ↓     ↑               
8 _ _ o _ _ o _ _ o _ _ o _ _ _ _ _ _ _ _
      ↓     ↑     ↓     ↑               
7 _ _ o _ _ o _ _ o _ _ o _ _ _ _ _ _ _ _
      ↓     ↑     ↓     ↑               
6 _ _ o→o→o→o _ _ o→o→o→o→o→o _ _ _ _ _ _
      ↓ ↑ ↓ ↑     ↓ ↑ ↓ ↑   ↓           
5 _ o←o←o←o←o←o←o←o←o←o←o←o←o←o _ _ _ _ _
    ↓                     ↑ ↓ ↑         
4 _ o→o→o→o→o→o→o→o→o→o→o→o→o o _ _ _ _ _
                            ↓ ↑         
3 _ _ _ _ _ _ _ _ _ _ _ _ _ o o _ _ _ _ _
                            ↓ ↑         
2 _ _ _ _ _ _ _ _ _ _ _ _ _ o o _ _ _ _ _
                            ↓ ↑         
1 _ _ _ _ _ _ _ _ _ _ _ _ _ o o _ _ _ _ _
                            ↓ ↑         
0 _ _ _ _ _ _ _ _ _ _ _ _ _ o→o _ _ _ _ _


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
    public static IGraph Create()
    {
        var width = store.GetWidth();
        var height = store.GetHeight();

        var graph = new Graph(width, height);

        // 계산대 앞 통로
        graph.nodes[1, 4].CanGotoRight();
        graph.nodes[2, 4].CanGotoRight();
        graph.nodes[3, 4].CanGotoRight();
        graph.nodes[4, 4].CanGotoRight();
        graph.nodes[5, 4].CanGotoRight();
        graph.nodes[6, 4].CanGotoRight();
        graph.nodes[7, 4].CanGotoRight();
        graph.nodes[8, 4].CanGotoRight();
        graph.nodes[9, 4].CanGotoRight();
        graph.nodes[10, 4].CanGotoRight();
        graph.nodes[11, 4].CanGotoRight();
        graph.nodes[12, 4].CanGotoRight();
        graph.nodes[12, 4].CanGotoUp();
        graph.nodes[13, 5].CanGotoLeft();
        graph.nodes[12, 5].CanGotoLeft();
        graph.nodes[11, 5].CanGotoLeft();
        graph.nodes[10, 5].CanGotoLeft();
        graph.nodes[9, 5].CanGotoLeft();
        graph.nodes[8, 5].CanGotoLeft();
        graph.nodes[7, 5].CanGotoLeft();
        graph.nodes[6, 5].CanGotoLeft();
        graph.nodes[5, 5].CanGotoLeft();
        graph.nodes[4, 5].CanGotoLeft();
        graph.nodes[3, 5].CanGotoLeft();
        graph.nodes[2, 5].CanGotoLeft();
        graph.nodes[1, 5].CanGotoDown();

        // 왼쪽 진열대 통로
        graph.nodes[2, 15].CanGotoDown();
        graph.nodes[2, 14].CanGotoDown();
        graph.nodes[2, 13].CanGotoDown();
        graph.nodes[2, 12].CanGotoDown();
        graph.nodes[2, 11].CanGotoDown();
        graph.nodes[2, 10].CanGotoDown();
        graph.nodes[2, 9].CanGotoDown();
        graph.nodes[2, 8].CanGotoDown();
        graph.nodes[2, 7].CanGotoDown();
        graph.nodes[2, 6].CanGotoRight();
        graph.nodes[3, 6].CanGotoRight();
        graph.nodes[4, 6].CanGotoRight();
        graph.nodes[5, 6].CanGotoUp();
        graph.nodes[5, 7].CanGotoUp();
        graph.nodes[5, 8].CanGotoUp();
        graph.nodes[5, 9].CanGotoUp();
        graph.nodes[5, 10].CanGotoUp();
        graph.nodes[5, 11].CanGotoUp();
        graph.nodes[5, 12].CanGotoUp();
        graph.nodes[5, 13].CanGotoUp();
        graph.nodes[5, 14].CanGotoUp();
        graph.nodes[5, 15].CanGotoLeft();
        graph.nodes[4, 15].CanGotoLeft();
        graph.nodes[3, 15].CanGotoLeft();
        graph.nodes[2, 6].CanGotoDown();
        graph.nodes[3, 5].CanGotoUp();
        graph.nodes[4, 6].CanGotoDown();
        graph.nodes[5, 5].CanGotoUp();

        // 오른쪽 진열대 통로
        graph.nodes[8, 15].CanGotoDown();
        graph.nodes[8, 14].CanGotoDown();
        graph.nodes[8, 13].CanGotoDown();
        graph.nodes[8, 12].CanGotoDown();
        graph.nodes[8, 11].CanGotoDown();
        graph.nodes[8, 10].CanGotoDown();
        graph.nodes[8, 9].CanGotoDown();
        graph.nodes[8, 8].CanGotoDown();
        graph.nodes[8, 7].CanGotoDown();
        graph.nodes[8, 6].CanGotoRight();
        graph.nodes[9, 6].CanGotoRight();
        graph.nodes[10, 6].CanGotoRight();
        graph.nodes[11, 6].CanGotoUp();
        graph.nodes[11, 7].CanGotoUp();
        graph.nodes[11, 8].CanGotoUp();
        graph.nodes[11, 9].CanGotoUp();
        graph.nodes[11, 10].CanGotoUp();
        graph.nodes[11, 11].CanGotoUp();
        graph.nodes[11, 12].CanGotoUp();
        graph.nodes[11, 13].CanGotoUp();
        graph.nodes[11, 14].CanGotoUp();
        graph.nodes[11, 15].CanGotoLeft();
        graph.nodes[10, 15].CanGotoLeft();
        graph.nodes[9, 15].CanGotoLeft();
        graph.nodes[8, 6].CanGotoDown();
        graph.nodes[9, 5].CanGotoUp();
        graph.nodes[10, 6].CanGotoDown();
        graph.nodes[11, 5].CanGotoUp();

        // 차고 통로
        graph.nodes[5, 15].CanGotoUp();
        graph.nodes[5, 16].CanGotoUp();
        graph.nodes[5, 17].CanGotoUp();
        graph.nodes[5, 18].CanGotoRight();
        graph.nodes[6, 18].CanGotoDown();
        graph.nodes[6, 17].CanGotoDown();
        graph.nodes[6, 16].CanGotoDown();
        graph.nodes[6, 15].CanGotoLeft();
        graph.nodes[8, 15].CanGotoLeft();
        graph.nodes[7, 15].CanGotoUp();
        graph.nodes[7, 16].CanGotoUp();
        graph.nodes[7, 17].CanGotoUp();
        graph.nodes[7, 18].CanGotoRight();
        graph.nodes[8, 18].CanGotoDown();
        graph.nodes[8, 17].CanGotoDown();
        graph.nodes[8, 16].CanGotoDown();

        // 오른쪽 우회 통로
        graph.nodes[11, 6].CanGotoRight();
        graph.nodes[12, 6].CanGotoRight();
        graph.nodes[13, 6].CanGotoDown();
        graph.nodes[13, 5].CanGotoDown();
        graph.nodes[13, 4].CanGotoDown();
        graph.nodes[13, 3].CanGotoDown();
        graph.nodes[13, 2].CanGotoDown();
        graph.nodes[13, 1].CanGotoDown();
        graph.nodes[13, 0].CanGotoRight();
        graph.nodes[14, 0].CanGotoUp();
        graph.nodes[14, 1].CanGotoUp();
        graph.nodes[14, 2].CanGotoUp();
        graph.nodes[14, 3].CanGotoUp();
        graph.nodes[14, 4].CanGotoUp();
        graph.nodes[14, 5].CanGotoLeft();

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
