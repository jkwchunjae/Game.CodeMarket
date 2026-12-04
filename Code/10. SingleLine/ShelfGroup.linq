<Query Kind="Program">
  <Namespace>System.Threading.Tasks</Namespace>
</Query>

#load "../basecode"
#load "./Types"
#load "./StaticData"

/// <summary>Position에서 Direction을 바라보면 Product를 집을 수 있다. (또는 놓을 수 있다)</summary>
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
    
    /// <summary>선반이 이 좌표이거나 이 좌표에서 이 선반에 접근할 수 있거나.</summary>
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
/// 선반이 모여있는 단위. 보통 로봇 하나가 담당한다.
/// 선반은 가운데 블럭 하나를 두고 마주보고 있다.
/// 로봇은 한 번에 양쪽 선반에 모두 접근해서 물건을 고를 수 있다.
/// 0: 위에서 아래로
/// 1: 아래서 위로
/// 2: 위에서 아래로
/// 3: 아래서 위로
/// 4: 아래서 위로
/// </summary>
class ShelfGroup
{
    private readonly ShelfData[] _shelfs;
    public ShelfData[] Shelfs => _shelfs;
    private readonly ShelfData[] _leftShelfs;
    private readonly ShelfData[] _rightShelfs;
    private readonly MyCell[] _walkway;
    private readonly Dictionary<int /* y */, ShelfData[]> _shelfsByY;

    public int Index { get; private set; }
    /// <summary>입구</summary>
    public MyCell Enter { get; private set; }
    /// <summary>출구</summary>
    public MyCell Exit { get; private set; }
    public MyCell Bottom { get; private set; }
    /// <summary>이 선반 그룹에 있는 상품들 (이 그룹 담당 배송 로봇은 이 상품만 트럭에서 꺼내고, 서빙 로봇은 이 상품만 고객에게 제공한다.)</summary>
    public Product[] TargetProducts { get; private set; }
    
    /// <summary>일방 통행 방향</summary>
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
    // 아래 2개 선반
    public ShelfData[] MostBottomShelfs()
    {
        List<ShelfData> result = new();
        // left
        var leftX = Bottom.X - 1;
        for (var y = Bottom.Y; y <= Bottom.Y + 1; y++)
        {
            if (!_shelfsByY.ContainsKey(y))
                continue;
            foreach (var shelf in _shelfsByY[y])
            {
                result.Add(shelf);
                if (shelf.Size == 2)
                    y++;
            }
        }
        // right
        var rightX = Bottom.X + 1;
        for (var y = Bottom.Y; y <= Bottom.Y + 1; y++)
        {
            if (!_shelfsByY.ContainsKey(y))
                continue;
            foreach (var shelf in _shelfsByY[y])
            {
                result.Add(shelf);
                if (shelf.Size == 2)
                    y++;
            }
        }
        
        return result.ToArray();
    }
    // 3-4 행 선반
    public ShelfData[] SecondBottomShelfs()
    {
        List<ShelfData> result = new();
        // left
        var leftX = Bottom.X - 1;
        for (var y = Bottom.Y; y <= Bottom.Y + 3; y++)
        {
            if (!_shelfsByY.ContainsKey(y))
                continue;
            foreach (var shelf in _shelfsByY[y])
            {
                if (y >= Bottom.Y + 2)
                    result.Add(shelf);
                if (shelf.Size == 2)
                    y++;
            }
        }
        // right
        var rightX = Bottom.X + 1;
        for (var y = Bottom.Y; y <= Bottom.Y + 3; y++)
        {
            if (!_shelfsByY.ContainsKey(y))
                continue;
            foreach (var shelf in _shelfsByY[y])
            {
                if (y >= Bottom.Y + 2)
                    result.Add(shelf);
                if (shelf.Size == 2)
                    y++;
            }
        }

        return result.ToArray();
    }
    #endregion

    /// <summary>products중 하나라도 이 그룹에 포함되어 있는지 체크</summary>
    public bool ContainsProducts(Product[] products)
    {
        return TargetProducts.Any(product => products.Contains(product));
    }
    /// <summary>이 상품을 넣을 수 있는 선반이 있나?</summary>
    public bool CanPutToShelf(Product[] products)
    {
        return products.Any(CanPutToShelfByProduct);
    }
    private bool CanPutToShelfByProduct(Product product)
    {
        return _shelfs.Any(s => s.Product == product && !s.IsFull);
    }
    /// <summary>이 상품을 모두 이 선반그룹에 넣을 수 있나?</summary>
    public bool CanPutToShelfWithCount(Dictionary<Product, int> items)
    {
        return items.Any() && items.All(i => EmptyCount(i.Key) >= i.Value);
    }
    /// <summary>이 중 일부를 가져올 수 있는가?</summary>
    public bool CanPickWithCount(Dictionary<Product, int> items)
    {
        return items.Any(product => Stock(product.Key) > 0);
    }
    /// <summary>이 그룹에서 빈 상품의 수 전부</summary>
    public Dictionary<Product, int> EmptyCountAll()
    {
        return _shelfs
            .GroupBy(x => x.Product)
            .ToDictionary(x => x.Key, x => x.Sum(e => e.EmptyCount));
    }
    /// <summary>이 상품이 얼마나 비어있나?</summary>.
    public int EmptyCount(Product product)
    {
        return _shelfs.Where(s => s.Product == product).Sum(s => s.EmptyCount);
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

    /// <summary>서빙 로봇을 위한 경로 반환. 필요한 물품을 받은 뒤 선반 재고를 고려해서 경로를 반환한다.</summary>
    public MyCell[] TraverseForServing()
    {
        return _walkway;
    }
    #endregion
}
