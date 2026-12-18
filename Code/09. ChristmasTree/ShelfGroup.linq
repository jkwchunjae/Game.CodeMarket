<Query Kind="Program">
  <Namespace>System.Threading.Tasks</Namespace>
</Query>

#load "../basecode"
#load "./StaticData"

record MyCell(int X, int Y)
{
    public bool Equal(MyCell cell)
    {
        return X == cell.X && Y == cell.Y;
    }

    public string ToStr()
    {
        return $"({X}, {Y})";
    }
}
/// <summary>
/// en: Face Direction from Position to pick up or put down Product.<br />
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
    /// en: Whether the shelf occupies these coordinates or can be accessed from them.<br />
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
/// en: An area containing a group of displays, usually assigned to one robot.<br />
/// ko: 상점이 모여있는 단위. 보통 로봇 하나가 담당한다.
/// </summary>
class ShelfGroup
{
    private readonly ShelfData[] _shelfs;
    public ShelfData[] Shelfs => _shelfs;

    /// <summary>
    /// en: Top entrance (upper left).<br />
    /// ko: 상단 입구 (좌측 상단)
    /// </summary>
    public MyCell TopEnter { get; private set; }
    /// <summary>
    /// en: Bottom entrance (lower right).<br />
    /// ko: 하단 입구 (우측 하단)
    /// </summary>
    public MyCell BottomEnter { get; private set; }
    /// <summary>
    /// en: Products in this shelf group. The assigned delivery robot unloads only these products, and the serving robot offers only these products to customers.<br />
    /// ko: 이 선반 그룹에 있는 상품들 (이 그룹 담당 배송 로봇은 이 상품만 트럭에서 꺼내고, 서빙 로봇은 이 상품만 고객에게 제공한다.)
    /// </summary>
    public Product[] TargetProducts { get; private set; }

    public ShelfGroup(ShelfData[] shelfs)
    {
        _shelfs = shelfs;
        
        MyCell[] pickupCells = shelfs.SelectMany(s => s.Pickup.Select(p => p.Position)).ToArray();

        // en: top enter
        // ko: 상단 입구
        var leftX = pickupCells.Min(p => p.X);
        var topY = pickupCells.Max(p => p.Y);
        TopEnter = new MyCell(leftX, topY);
        // en: bottom enter
        // ko: 하단 입구
        var rightX = pickupCells.Max(p => p.X);
        var bottomY = pickupCells.Min(p => p.Y);
        BottomEnter = new MyCell(rightX, bottomY);

        TargetProducts = shelfs.Select(x => x.ProductData.Product)
            .Distinct().OfType<Product>()
            .ToArray();
    }
    
    #region Get BottomShelfs: 서빙 로봇 접근을 위해 하단 선반을 반환한다.
    // en: The bottom two shelves.
    // ko: 아래 2개 선반
    public ShelfData[] MostBottomShelfs()
    {
        List<ShelfData> result = new();
        // en: left
        // ko: 왼쪽
        var leftX = TopEnter.X;
        for (var y = BottomEnter.Y; y <= BottomEnter.Y + 1; y++)
        {
            var shelf = FindShelf(leftX, y);
            if (shelf != null)
            {
                result.Add(shelf);
                if (shelf.Size == 2)
                    y++;
            }
        }
        // en: right
        // ko: 오른쪽
        var rightX = leftX + 1;
        for (var y = BottomEnter.Y; y <= BottomEnter.Y + 1; y++)
        {
            var shelf = FindShelf(rightX, y);
            if (shelf != null)
            {
                result.Add(shelf);
                if (shelf.Size == 2)
                    y++;
            }
        }
        
        return result.ToArray();
    }
    // en: Shelves on rows 3 and 4.
    // ko: 3-4 행 선반
    public ShelfData[] SecondBottomShelfs()
    {
        List<ShelfData> result = new();
        // en: left
        // ko: 왼쪽
        var leftX = TopEnter.X;
        for (var y = BottomEnter.Y; y <= BottomEnter.Y + 3; y++)
        {
            var shelf = FindShelf(leftX, y);
            if (shelf != null)
            {
                if (y >= BottomEnter.Y + 2)
                    result.Add(shelf);
                if (shelf.Size == 2)
                    y++;
            }
        }
        // en: right
        // ko: 오른쪽
        var rightX = leftX + 1;
        for (var y = BottomEnter.Y; y <= BottomEnter.Y + 3; y++)
        {
            var shelf = FindShelf(rightX, y);
            if (shelf != null)
            {
                if (y >= BottomEnter.Y + 2)
                    result.Add(shelf);
                if (shelf.Size == 2)
                    y++;
            }
        }

        return result.ToArray();
    }
    #endregion

    /// <summary>
    /// en: Check whether this group contains any of the products.<br />
    /// ko: products중 하나라도 이 그룹에 포함되어 있는지 체크
    /// </summary>
    public bool ContainsProducts(Product[] products)
    {
        return TargetProducts.Any(product => products.Contains(product));
    }
    /// <summary>
    /// en: Whether a shelf can hold this product.<br />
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
    /// en: Whether this shelf group can hold all units of this product.<br />
    /// ko: 이 상품을 모두 이 선반그룹에 넣을 수 있나?
    /// </summary>
    public bool CanPutToShelfWithCount(Dictionary<Product, int> items)
    {
        return items.Any() && items.All(i => EmptyCount(i.Key) >= i.Value);
    }
    /// <summary>
    /// en: Whether some of these items can be picked up.<br />
    /// ko: 이 중 일부를 가져올 수 있는가?
    /// </summary>
    public bool CanPickWithCount(Dictionary<Product, int> items)
    {
        return items.Any(product => Stock(product.Key) > 0);
    }
    /// <summary>
    /// en: How many slots are vacant for this product?<br />
    /// ko: 이 상품이 얼마나 비어있나?
    /// </summary>.
    public int EmptyCount(Product product)
    {
        return _shelfs.Where(s => s.Product == product).Sum(s => s.EmptyCount);
    }
    public int Stock(Product product)
    {
        return _shelfs.Where(s => s.Product == product).Sum(s => s.Stock);
    }

    public ShelfData? FindShelf(int x, int y)
    {
        return _shelfs.FirstOrDefault(shelf => shelf.IsRelated(x, y));
    }

    #region Traverse: 배달/서빙 로봇이 이동할 경로 계산
    
    public ShelfData[] TraverseForDelivery()
    {
        var list = new List<ShelfData>();
        for (var y = TopEnter.Y; y >= BottomEnter.Y; y--)
        {
            var x = TopEnter.X;
            var shelf = FindShelf(x, y);
            if (shelf != null)
            {
                list.Add(shelf);
                if (shelf.Size == 2)
                    y--;
            }
        }
        for (var y = BottomEnter.Y; y <= TopEnter.Y; y++)
        {
            var x = BottomEnter.X;
            var shelf = FindShelf(x, y);
            if (shelf != null)
            {
                list.Add(shelf);
                if (shelf.Size == 2)
                    y++;
            }
        }
        return list.ToArray();
    }

    /// <summary>
    /// en: Return a route for the serving robot based on the requested items and shelf stock.<br />
    /// ko: 서빙 로봇을 위한 경로 반환. 필요한 물품을 받은 뒤 선반 재고를 고려해서 경로를 반환한다.
    /// </summary>
    public ShelfData[] TraverseForServing(Dictionary<Product, int> order)
    {
        order = order.ToDictionary(o => o.Key, o => o.Value); // en: copy
        // ko: 복사본을 만든다.
        var turnY = 0;
        
        #region calc turnY: 어디까지 돌고올지 계산한다.
        // en: Check stock starting from the bottom of the shelf group.
        // ko: 선반 하단 부터 재고 파악한다.
        var leftX = TopEnter.X;
        var rightX = BottomEnter.X;
        for (var y = BottomEnter.Y; y <= TopEnter.Y; y++)
        {
            // en: The shelves on the left and right may contain the same product.
            // ko: left right가 같은 상품일 수도 있다.
            var leftShelf = FindShelf(leftX, y);
            if (leftShelf != null)
            {
                if (order.TryGetValue(leftShelf.Product, out var leftOrderCount))
                {
                    // en: Stop at the shelf if it has at least one item.
                    // ko: 선반에 뭐라도 하나라도 있으면 들러야 한다.
                    if (leftShelf.Stock > 0 && leftOrderCount > 0)
                    {
                        // en: Update the number of items needed.
                        // ko: 필요한 상품 수 업데이트.
                        order[leftShelf.Product] = Math.Max(0, leftOrderCount - leftShelf.Stock);
                        turnY = y;
                    }
                }
            }
            var rightShelf = FindShelf(rightX, y);
            if (rightShelf != null)
            {
                if (order.TryGetValue(rightShelf.Product, out var rightOrderCount))
                {
                    // en: Stop at the shelf if it has at least one item.
                    // ko: 선반에 뭐라도 하나라도 있으면 들러야 한다.
                    if (rightShelf.Stock > 0 && rightOrderCount > 0)
                    {
                        // en: Update the number of items needed.
                        // ko: 필요한 상품 수 업데이트.
                        order[rightShelf.Product] = Math.Max(0, rightOrderCount - rightShelf.Stock);
                        turnY = y;
                    }
                }
            }
        }
        #endregion

        if (turnY == 0)
        {
            // en: There is nothing to pick up on these shelves.
            // ko: 이 선반 목록에선 집을게 없다.
            return [];
        }
        
        var list = new List<ShelfData>();
        for (var y = BottomEnter.Y; y <= turnY; y++)
        {
            var x = BottomEnter.X;
            var shelf = FindShelf(x, y);
            if (shelf != null)
            {
                list.Add(shelf);
                if (shelf.Size == 2)
                    y++;
            }
        }
        for (var y = turnY; y >= BottomEnter.Y; y--)
        {
            var x = TopEnter.X;
            var shelf = FindShelf(x, y);
            if (shelf != null)
            {
                list.Add(shelf);
                if (shelf.Size == 2)
                    y--;
            }
        }
        
        return list.ToArray();
    }
    #endregion
}
