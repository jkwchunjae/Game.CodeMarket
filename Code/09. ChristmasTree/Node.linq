<Query Kind="Program">
  <Namespace>System.Threading.Tasks</Namespace>
</Query>

#load "../basecode"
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
// ko: _: 비어 있음 (값 무관)
//
// en: direction: ←→↔↕↑↓
// ko: 방향: ←→↔↕↑↓
/*
en: case1)
ko: 사례 1)


  0 1 2 3 4 5 6 7 8
8 _ _ _ g←g←g←g _ _
        ↓ ↕ ↕ ↑    
7 _ d←d←d←d←d←d _ _
    ↓ ↕ ↕ ↕ ↕ ↑    
6 _ d→d→d→d→d→d _ _
    ↓ ↑     ↓ ↑    
5 _ s↔s _ _ s↔s _ _
    ↓ ↑     ↓ ↑    
4 _ s↔s _ _ s↔s _ _
    ↓ ↑     ↓ ↑    
3 _ s↔s _ _ s↔s _ _
    ↓ ↑     ↓ ↑    
2 _ r←r←r←r←r←r←r←r
    ↓ ↕ ↕ ↕ ↕ ↕ ↕ ↑
1 _ r→r→r→r→r→r→r→r
                   
0 _ _ _ _ _ _ _ _ _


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

        // en: Print from the top row down. For horizontal arrows, check the start and end nodes
        // ko: 위쪽 행부터 출력한다. 수평 화살표는 출발 노드와 도착 노드의
        // en: Check both connections to represent bidirectional links.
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
        /// en: Last x-coordinate inside the rectangle.<br />
        /// ko: 사각형 안쪽 끝 x좌표
        /// </summary>
        public int XEnd => X + Width - 1;
        /// <summary>
        /// en: Last y-coordinate inside the rectangle.<br />
        /// ko: 사각형 안쪽 끝 y좌표
        /// </summary>
        public int YEnd => Y + Height - 1;
    }
    /// <summary>
    /// en: Creates a Graph object.<br />
    /// ko: Graph를 객체를 만드는 함수.
    /// en: Keep Code Market gameplay logic contained within this function.<br />
    /// ko: 코드마켓의 컨텐츠 로직은 이 함수 안에만 존재해야한다.
    /// en: Keep IGraph and INode as graph-only abstractions, independent of gameplay logic.<br />
    /// ko: IGraph, INode에는 컨텐츠 로직이 들어있지 않은 순수 graph객체여야한다.
    /// </summary>
    public static IGraph Create(IStoreMap map)
    {
        var width = store.GetWidth();
        var height = store.GetHeight();

        var graph = new Graph(width, height);

        // en: Height of the shelf area above the registers.
        // ko: 계산대 위쪽만 고려했을 때 진열대가 있는 범위의 높이.
        // en: Vending machines may be below the registers.
        // ko: 계산대 아래쪽에 자판기가 있을 수 있다.
        // en: Leave that case for later.
        // ko: 그것은 당장 고려하지 않는다.
        Rect[] shelfBoxes = CalcShelfBoxes(graph, map);

        // en: Use the register as the reference point.
        // ko: 계산대를 기준으로 생각해야함.
        // en: Multiple registers may be lined up horizontally, with gaps between them.
        // ko: 계산대가 여러개 있을 수 있음. 가로로 죽 늘어선 형태 계산대 간격이 벌어져 있을 수 있음.
        Rect registerBox = CalcRegisterBox(graph, shelfBoxes);

        // en: Find the area in front of the garage and the delivery robot's route area separately.
        // ko: 차고앞, 배달로봇 동선 박스. 각각 구한다.
        Rect garageBox = CalcGarageBox();
        Rect deliveryBox = CalcDeliveryBox(graph, garageBox, shelfBoxes);
        
        MakeRegisterBoxConnection(graph, registerBox);
        MakeShelfBoxesConnection(graph, shelfBoxes);
        MakeDeliveryBoxConnection(graph, garageBox, deliveryBox);
        
        return graph;
    }
    
    #region Calc Box
    #region Shelf Box
    /// en: The shelf area is made up of rectangular groups of shelves, two tiles wide and N tiles tall.
    /// ko: shelf box는 가로2, 세로N 짜리 박스의 묶음이다.
    static Rect[] CalcShelfBoxes(Graph graph, IStoreMap map)
    {
        List<Rect> boxes = new List<Rect>();
        
        foreach (var shelfCell in map.GetFrontOfShelfCells())
        {
            var box = boxes.FirstOrDefault(box => ContainsInShelfBox(box, shelfCell.X, shelfCell.Y));
            if (box is null)
            {
                boxes.Add(new Rect(shelfCell.X, shelfCell.Y, 1, 1));
            }
            else
            {
                boxes[boxes.IndexOf(box)] = UpdateShelfBox(box, shelfCell.X, shelfCell.Y);
            }
        }
        
        foreach (var box in boxes)
        {
            for (var x = box.X; x <= box.XEnd; x++)
                for (var y = box.Y; y <= box.YEnd; y++)
                    graph.nodes[x, y].CellType = "s";
        }

        var maxHeight = boxes.Max(box => box.Height);

        boxes = boxes
            .Select(box => new Rect(box.X, box.Y, box.Width, maxHeight))
            .ToList();
        
        return boxes.ToArray();
    }
    static Rect UpdateShelfBox(Rect box, int x, int y)
    {
        if (box.X != x)
        {
            var newX = Math.Min(box.X, x);
            var newWidth = Math.Max(box.XEnd, x) - newX + 1;
            box = new Rect(newX, box.Y, newWidth, box.Height);
        }
        if (box.Y != y)
        {
            var newY = Math.Min(box.Y, y);
            var newHeight = Math.Max(box.YEnd, y) - newY + 1;
            box = new Rect(box.X, newY, box.Width, newHeight);
        }
        return box;
    }
    /// <summary>
    /// en: Check whether (x, y) falls within the rectangle. Return true if it is treated as part of the same rectangle even when it falls outside the exact bounds.<br />
    /// ko: (x, y)가 box에 포함되는지 체크. 정확히 포함되지 않더라도 같은 box로 판단되면 true
    /// </summary>
    static bool ContainsInShelfBox(Rect box, int x, int y)
    {
        // en: Checking only the x coordinate might be enough.
        // ko: x좌표만 보면 될지도?
        if (Math.Abs(box.X - x) <= 1)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    #endregion
    
    #region Register Box
    static Rect CalcRegisterBox(Graph graph, Rect[] shelfBoxes)
    {
        // en: All registers are on the same row (the same y value).
        // ko: 계산대는 모두 같은 행에 있다. (y값이 같다.)
        List<Cell> registerCells = store.FindAll(Entity.Register)
            .Concat(store.FindAll(Entity.Bag))
            .ToList();

        if (registerCells.Count() == 0)
        {
            throw new InvalidOperationException("계산대를 찾을 수 없습니다. store.FindAll(Entity.Register).Count() == 0.");
        }
        var minX = Math.Min(shelfBoxes.Min(s => s.X), registerCells.Min(c => c.GetX()));
        var maxX = Math.Max(shelfBoxes.Max(s => s.XEnd), registerCells.Max(c => c.GetX()));
        var shelfMinY = shelfBoxes.Min(x => x.Y);
        var registerY = registerCells[0].GetY();
        var y = registerY + 1;
        var height = shelfMinY - registerY - 1;
        var box = new Rect(minX, y, maxX - minX + 1, height);

        for (var x = box.X; x <= box.XEnd; x++)
            for (var yy = box.Y; yy <= box.YEnd; yy++)
                graph.nodes[x, yy].CellType = "r";
        return box;
    }
    #endregion
    
    #region Garage Box
    /// en: A rectangle one tile high and four tiles wide in front of the garage.
    /// ko: 차고 앞 세로1, 가로4짜리 box.
    static Rect CalcGarageBox()
    {
        
        var garageX = store.GetGarageX();
        var garageY = store.GetGarageY();
        
        var x = garageX;
        var width = 1;
        if (store.IsFree(garageX - 1, garageY))
        {
            x = garageX - 1;
            width += 1;
        }
        if (store.IsFree(garageX + 1, garageY))
        {
            width += 1;
        }
        return new Rect(x, garageY, width, 1);
    }
    #endregion
    
    #region Delivery Box
    /// <summary>
    /// en: Area the delivery robot can move through.<br />
    /// ko: 배달 로봇이 움직일 공간
    /// en: It must touch the shelf area below and the garage area above.<br />
    /// ko: 아래로는 선반 박스와 닿아야 하고, 위로는 차고 박스랑 닿아야한다.
    /// </summary>
    static Rect CalcDeliveryBox(Graph graph, Rect garageBox, Rect[] shelfBoxes)
    {
        var minX = Math.Min(garageBox.X, shelfBoxes.Min(s => s.X));
        var maxX = Math.Max(garageBox.X, shelfBoxes.Max(s => s.XEnd));
        var minY = shelfBoxes.Max(s => s.YEnd) + 1;
        var maxY = garageBox.Y - 1;

        var box  = new Rect(minX, minY, maxX - minX + 1, maxY - minY + 1);
        for (var x = box.X; x <= box.XEnd; x++)
            for (var yy = box.Y; yy <= box.YEnd; yy++)
                graph.nodes[x, yy].CellType = "d";
        return box;
    }
    #endregion
    #endregion
    
    #region Make Connection
    #region Register Box
    static void MakeRegisterBoxConnection(Graph graph, Rect registerBox)
    {
        // 2 _ r←r←r←r←r←r←r←r
        //     ↓ ↕ ↕ ↕ ↕ ↕ ↕ ↑
        // 1 _ r→r→r→r→r→r→r→r
        
        // en: One-way traffic to the right on row 1.
        // ko: 1번 행 우측 일방통행
        for (var x = registerBox.X; x <= registerBox.XEnd - 1; x++)
        {
            var y = registerBox.Y;
            graph.nodes[x, y].CanGotoRight();
        }
        // en: One-way traffic to the left on row 2.
        // ko: 2번 행 좌측 일방통행
        for (var x = registerBox.X + 1; x <= registerBox.XEnd; x++)
        {
            var y = registerBox.YEnd;
            graph.nodes[x, y].CanGotoLeft();
        }
        // en: One-way traffic downward in the leftmost column.
        // ko: 가장 좌측 열 아래로 일방통행
        for (var y = registerBox.Y + 1; y <= registerBox.YEnd; y++)
        {
            var x = registerBox.X;
            graph.nodes[x, y].CanGotoDown();
        }
        // en: One-way traffic upward in the rightmost column.
        // ko: 가장 우측 열 위로 일방통행
        for (var y = registerBox.Y; y <= registerBox.YEnd - 1; y++)
        {
            var x = registerBox.XEnd;
            graph.nodes[x, y].CanGotoUp();
        }
        // en: Two-way traffic in the central area.
        // ko: 중앙 영역 양방향 통행
        for (var x = registerBox.X; x <= registerBox.XEnd; x++)
        {
            for (var y = registerBox.Y; y <= registerBox.YEnd; y++)
            {
                // en: Handle the cell above if it is reachable.
                // ko: 위로 올라갈 수 있는 셀 처리
                if (x != registerBox.X && x != registerBox.XEnd && y != registerBox.YEnd)
                {
                    graph.nodes[x, y].CanGotoUp();
                }
                // en: Handle the cell below if it is reachable.
                // ko: 아래로 내려갈 수 있는 셀 처리
                if (x != registerBox.X && x != registerBox.XEnd && y != registerBox.Y)
                {
                    graph.nodes[x, y].CanGotoDown();
                }
                // en: Handle the cell to the left if it is reachable.
                // ko: 왼쪽으로 갈 수 있는 셀 처리
                if (y != registerBox.Y && y != registerBox.YEnd && x != registerBox.X)
                {
                    graph.nodes[x, y].CanGotoLeft();
                }
                // en: Handle the cell to the right if it is reachable.
                // ko: 오른쪽으로 갈 수 있는 셀 처리
                if (y != registerBox.Y && y != registerBox.YEnd && x != registerBox.XEnd)
                {
                    graph.nodes[x, y].CanGotoRight();
                }
            }
        }
    }
    #endregion

    #region Shelf Box
    static void MakeShelfBoxesConnection(Graph graph, Rect[] shelfBoxes)
    {
/*
  0 1 2 3 4 5 6 7 8
6 _ d→d→d→d→d→d _ _
    ↓ ↑     ↓ ↑    
5 _ s↔s _ _ s↔s _ _
    ↓ ↑     ↓ ↑    
4 _ s↔s _ _ s↔s _ _
    ↓ ↑     ↓ ↑    
3 _ s↔s _ _ s↔s _ _
    ↓ ↑     ↓ ↑    
2 _ r←r←r←r←r←r←r←r
*/
        foreach (var shelfBox in shelfBoxes)
        {
            // en: Down on the left and up on the right.
            // ko: 왼쪽은 아래로, 오른쪽은 위로.
            for (var y = shelfBox.Y + 1; y <= shelfBox.YEnd; y++)
            {
                var x = shelfBox.X;
                graph.nodes[x, y].CanGotoDown();
            }
            for (var y = shelfBox.Y; y <= shelfBox.YEnd - 1; y++)
            {
                var x = shelfBox.X + 1;
                graph.nodes[x, y].CanGotoUp();
            }
            // en: Create bidirectional connections within the shelf area.
            // ko: 선반 내부는 양방향으로 연결한다.
            for (var y = shelfBox.Y; y <= shelfBox.YEnd; y++)
            {
                //if (y != shelfBox.YEnd)
                    graph.nodes[shelfBox.X, y].CanGotoRight();
                //if (y != shelfBox.Y)
                    graph.nodes[shelfBox.X + 1, y].CanGotoLeft();
            }

            // en: The lower-left side needs a downward connection to the register area,
            // ko: 왼쪽 아래에선 계산대 박스로 내려갈 수 있어야 하고,
            graph.nodes[shelfBox.X, shelfBox.Y].CanGotoDown();
            // en: The lower-right register area must connect upward to the shelf area.
            // ko: 오른쪽 아래 계산대 박스에선 선반 박스로 올라올 수 있어야 한다.
            graph.nodes[shelfBox.XEnd, shelfBox.Y - 1].CanGotoUp();
            // en: and the upper-left delivery area needs a downward connection to the shelf area.
            // ko: 왼쪽 위 배달 박스에선 선반 박스로 내려올 수 있어야 한다.
            graph.nodes[shelfBox.X, shelfBox.YEnd + 1].CanGotoDown();
            // en: The upper-right side must connect upward to the delivery area.
            // ko: 오른쪽 위에선 배달 박스로 올라갈 수 있어야 한다.
            graph.nodes[shelfBox.XEnd, shelfBox.YEnd].CanGotoUp();
        }
    }
    #endregion
    
    #region Delivery Box
    static void MakeDeliveryBoxConnection(Graph graph, Rect garageBox, Rect deliveryBox)
    {
/*
  0 1 2 3 4 5 6 7 8
8 _ _ _ g←g←g←g _ _
        ↓ ↕ ↕ ↑    
7 _ d←d←d←d←d←d _ _
    ↓ ↕ ↕ ↕ ↕ ↑    
6 _ d→d→d→d→d→d _ _
*/
        // en: The delivery area has the same shape as the register area?
        // ko: 배달 박스 생긴게 계산대 생긴거랑 같다?!
        // en: Reuse it.
        // ko: 재활용하자.
        MakeRegisterBoxConnection(graph, deliveryBox);

        // en: Garage connection
        // ko: 차고 연결
        // en: One-way traffic at both ends.
        // ko: 양쪽 끝 일방통행
        graph.nodes[garageBox.X, garageBox.Y].CanGotoDown();
        graph.nodes[garageBox.XEnd, garageBox.Y - 1].CanGotoUp();
        
        // en: Two-way traffic through the middle. There may be one tile or none, but use a loop so the layout can expand. The original design had four tiles.
        // ko: 중간 양방통행 (한 칸이거나 없거나. 그런데 확장성을 고려해서 for로 해본다. 처음 설계도 4칸이었고..)
        for (var x = garageBox.X + 1; x <= garageBox.XEnd - 1; x++)
        {
            graph.nodes[x, garageBox.Y].CanGotoDown();
            graph.nodes[x, garageBox.Y - 1].CanGotoUp();
        }
        
        // en: One-way traffic to the left inside the garage.
        // ko: 차고 안에서는 왼쪽 일방통행
        for (var x = garageBox.X + 1; x <= garageBox.XEnd; x++)
        {
            graph.nodes[x, garageBox.Y].CanGotoLeft();
        }
    }
    #endregion
    #endregion
}


interface INode
{
    int X { get; }
    int Y { get; }
    string CellType { get; }

    /// en: The robot can move up if a node exists in that direction.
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
