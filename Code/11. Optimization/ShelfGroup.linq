<Query Kind="Program">
  <Namespace>System.Threading.Tasks</Namespace>
</Query>

#load "../basecode"
#load "./Types"
#load "./StaticData"

/// <summary>
/// en: At Position, face Direction to pick up or put down Product.<br/>
/// ko: Position에서 Direction을 바라보면 Product를 집을 수 있다. (또는 놓을 수 있다)
/// </summary>
record PickupData(Product Product, MyCell Position, Direction Direction);
record ShelfData(ProductData ProductData, MyCell[] Positions, PickupData[] Pickup)
{
    public Product Product => ProductData.Product;
    public int Size => ProductData.ShelfSize;
    public int Capacity => ProductData.ShelfCapacity;
    public int Stock => store.GetStock(Positions[0].X, Positions[0].Y);
    public int EmptyCount => ProductData.ShelfCapacity - Stock;
    public bool IsEmpty => Stock == 0;
    public bool IsFull => Stock >= ProductData.ShelfCapacity;
    public Direction PickDirection => Pickup[0].Direction;
    
    /// <summary>
    /// en: The shelf is at this coordinate or can be reached from it.<br/>
    /// ko: 선반이 이 좌표이거나 이 좌표에서 이 선반에 접근할 수 있거나.
    /// </summary>
    public bool IsRelated(int x, int y)
    {
        if (Positions.Any(p => p.X == x && p.Y == y))
            return true;
        if (Pickup.Any(p => p.Position.X == x && p.Position.Y == y))
            return true;
        return false;
    }
}

/// <summary>
/// en: A group of shelves typically assigned to one robot.
/// ko: 선반이 모여있는 단위. 보통 로봇 하나가 담당한다.
/// en: The shelves face each other across a one-cell aisle.
/// ko: 선반은 가운데 블럭 하나를 두고 마주보고 있다.
/// en: The robot can reach shelves on both sides to pick items.
/// ko: 로봇은 한 번에 양쪽 선반에 모두 접근해서 물건을 고를 수 있다.
/// en: 0: Top to bottom
/// ko: 0: 위에서 아래로
/// en: 1: Bottom to top
/// ko: 1: 아래서 위로
/// en: 2: Top to bottom
/// ko: 2: 위에서 아래로
/// en: 3: Bottom to top
/// ko: 3: 아래서 위로
/// en: 4: Bottom to top
/// ko: 4: 아래서 위로
/// </summary>
class ShelfGroup
{
    private readonly ShelfData[] _shelfs;
    public ShelfData[] Shelfs => _shelfs;
    private readonly ShelfData[] _leftShelfs;
    private readonly ShelfData[] _rightShelfs;
    private readonly ShelfData[] _bottomShelfs;
    private readonly ShelfData[] _secondShelfs;
    private readonly MyCell[] _walkway;
    private readonly Dictionary<int /* y */, ShelfData[]> _shelfsByY;

    public int Index { get; private set; }
    /// <summary>
    /// en: Entrance<br/>
    /// ko: 입구
    /// </summary>
    public MyCell Enter { get; private set; }
    /// <summary>
    /// en: Exit<br/>
    /// ko: 출구
    /// </summary>
    public MyCell Exit { get; private set; }
    public MyCell Bottom { get; private set; }
    /// <summary>
    /// en: Products in this shelf group. The assigned delivery robot unloads only these products, and the serving robot offers only these products to customers.<br/>
    /// ko: 이 선반 그룹에 있는 상품들 (이 그룹 담당 배송 로봇은 이 상품만 트럭에서 꺼내고, 서빙 로봇은 이 상품만 고객에게 제공한다.)
    /// </summary>
    public Product[] TargetProducts { get; private set; }
    
    /// <summary>
    /// en: One-way direction<br/>
    /// ko: 일방 통행 방향
    /// </summary>
    public Direction WalkDirection { get; private set; }

    public ShelfGroup(int index, ShelfData[] shelfs)
    {
        Index = index;
        _shelfs = shelfs;
        
        WalkDirection = index == 0 || index == 2 ? Direction.Down : Direction.Up;

        MyCell[] pickupCells = shelfs.SelectMany(s => s.Pickup.Select(p => p.Position)).ToArray();

        var middleX = pickupCells.Min(p => p.X);
        var topY = pickupCells.Max(p => p.Y);
        var bottomY = pickupCells.Min(p => p.Y);
        var top = new MyCell(middleX, topY);
        var bottom = new MyCell(middleX, bottomY);
        Enter = WalkDirection == Direction.Up ? bottom : top;
        Exit = WalkDirection == Direction.Up ? top : bottom;
        Bottom = bottom;
        _walkway = CalcWalkway(Enter, Exit);
        _shelfsByY = _shelfs
            .GroupBy(shelf => shelf.Pickup[0].Position.Y)
            .ToDictionary(x => x.Key, x => x.ToArray());

        TargetProducts = shelfs.Select(x => x.ProductData.Product)
            .Distinct().OfType<Product>()
            .ToArray();
            
        var leftShelfX = shelfs.Min(shelf => shelf.Positions[0].X);
        _leftShelfs = shelfs.Where(shelf => shelf.Positions[0].X == leftShelfX).ToArray();
        _rightShelfs = shelfs.Where(shelf => shelf.Positions[0].X != leftShelfX).ToArray();
        _bottomShelfs = CalcMostBottomShelfs();
        _secondShelfs = CalcSecondBottomShelfs();
    }
    
    private MyCell[] CalcWalkway(MyCell enter, MyCell exit)
    {
        var ys = Enumerable.Range(Math.Min(enter.Y, exit.Y), Math.Abs(enter.Y - exit.Y) + 1);
        
        if (enter.Y < exit.Y)
        {
            return ys
                .Select(y => new MyCell(enter.X, y))
                .ToArray();
        }
        else
        {
            return ys
                .Reverse()
                .Select(y => new MyCell(enter.X, y))
                .ToArray();
        }
        
    }

    #region Get BottomShelfs: 서빙 로봇 접근을 위해 하단 선반을 반환한다.
    // en: The two bottom shelves
    // ko: 아래 2개 선반
    public ShelfData[] CalcMostBottomShelfs()
    {
        _shelfsByY.TryGetValue(Bottom.Y + 0, out var bottomShelfs);
        _shelfsByY.TryGetValue(Bottom.Y + 1, out var secondShelfs);

        return (bottomShelfs ?? [])
            .Concat(secondShelfs ?? [])
            .ToArray();
    }
    // en: Shelves in rows 3 and 4
    // ko: 3-4 행 선반
    public ShelfData[] CalcSecondBottomShelfs()
    {
        _shelfsByY.TryGetValue(Bottom.Y + 2, out var thirdShelfs);
        _shelfsByY.TryGetValue(Bottom.Y + 3, out var fourthShelfs);

        return (thirdShelfs ?? [])
            .Concat(fourthShelfs ?? [])
            .ToArray();
    }
    // en: The two bottom shelves
    // ko: 아래 2개 선반
    public ShelfData[] MostBottomShelfs()
    {
        return _bottomShelfs;
    }
    // en: Shelves in rows 3 and 4
    // ko: 3-4 행 선반
    public ShelfData[] SecondBottomShelfs()
    {
        return _secondShelfs;
    }
    #endregion

    /// <summary>
    /// en: Checks whether this group includes any of the given products.<br/>
    /// ko: products중 하나라도 이 그룹에 포함되어 있는지 체크
    /// </summary>
    public bool ContainsProducts(Product[] products)
    {
        return TargetProducts.Any(product => products.Contains(product));
    }
    /// <summary>
    /// en: Can any shelf hold this product?<br/>
    /// ko: 이 상품을 넣을 수 있는 선반이 있나?
    /// </summary>
    public bool CanPutToShelf(Product[] products)
    {
        return products.Any(CanPutToShelfByProduct);
    }
    private bool CanPutToShelfByProduct(Product product)
    {
        return _shelfs.Any(s => s.Product == product && !s.IsFull);
    }
    /// <summary>
    /// en: Can this shelf group hold all units of this product?<br/>
    /// ko: 이 상품을 모두 이 선반그룹에 넣을 수 있나?
    /// </summary>
    public bool CanPutToShelfWithCount(Dictionary<Product, int> items)
    {
        return items.Any() && items.All(i => EmptyCount(i.Key) >= i.Value);
    }
    /// <summary>
    /// en: Can the robot pick up any of these items?<br/>
    /// ko: 이 중 일부를 가져올 수 있는가?
    /// </summary>
    public bool CanPickWithCount(Dictionary<Product, int> items)
    {
        return items.Any(product => Stock(product.Key) > 0);
    }
    /// <summary>
    /// en: Total number of empty product slots in this group.<br/>
    /// ko: 이 그룹에서 빈 상품의 수 전부
    /// </summary>
    public Dictionary<Product, int> EmptyCountAll()
    {
        return _shelfs
            .GroupBy(x => x.Product)
            .ToDictionary(x => x.Key, x => x.Sum(e => e.EmptyCount));
    }
    /// <summary>
    /// en: How much space is available for this product?<br/>
    /// ko: 이 상품이 얼마나 비어있나?
    /// </summary>.
    public int EmptyCount(Product product)
    {
        return _shelfs.Where(s => s.Product == product).Sum(s => s.EmptyCount);
    }
    public Dictionary<Product, int> StockAll()
    {
        return _shelfs
            .GroupBy(x => x.Product)
            .ToDictionary(x => x.Key, x => x.Sum(e => e.Stock));
    }
    public int Stock(Product product)
    {
        return _shelfs.Where(s => s.Product == product).Sum(s => s.Stock);
    }
    public ShelfData[] FindShelf(MyCell cell)
    {
        if (_shelfsByY.TryGetValue(cell.Y, out var shelfs))
        {
            return shelfs;
        }
        else
        {
            return [];
        }
    }

    #region Traverse: 배달/서빙 로봇이 이동할 경로 계산
    
    public MyCell[] TraverseForDelivery()
    {
        return _walkway;
    }

    /// <summary>
    /// en: Returns a route for the serving robot based on the requested items and the available shelf stock.<br/>
    /// ko: 서빙 로봇을 위한 경로 반환. 필요한 물품을 받은 뒤 선반 재고를 고려해서 경로를 반환한다.
    /// </summary>
    public MyCell[] TraverseForServing()
    {
        return _walkway;
    }
    #endregion
}
