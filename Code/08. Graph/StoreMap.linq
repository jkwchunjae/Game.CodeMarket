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
/// en: Face Direction from Cell to pick up Product.<br />
/// ko: Cell에서 Direction방향을 보면 Product를 잡을 수 있다
/// </summary>
record CellProductPair(MyCell ShelfPosition, MyCell Cell, Product Product, Direction Direction)
{
    public int X => Cell.X;
    public int Y => Cell.Y;
    public int Stock => store.GetStock(ShelfPosition.X, ShelfPosition.Y);

    public bool ShelfIsEmpty()
    {
        return Stock == 0;
    }
}

/// <summary>
/// en: An area containing a group of displays, usually assigned to one robot.<br />
/// ko: 상점이 모여있는 단위. 보통 로봇 하나가 담당한다.
/// </summary>
class ShelfGroup
{
    private readonly CellProductPair[] _pairs;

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

    public ShelfGroup(CellProductPair[] pairs)
    {
        _pairs = pairs;

        // en: top enter
        // ko: 상단 입구
        var leftX = pairs.Min(p => p.Cell.X);
        var topY = pairs.Max(p => p.Cell.Y);
        TopEnter = new MyCell(leftX, topY);
        // en: bottom enter
        // ko: 하단 입구
        var rightX = pairs.Max(p => p.Cell.X);
        var bottomY = pairs.Min(p => p.Cell.Y);
        BottomEnter = new MyCell(rightX, bottomY);

        TargetProducts = pairs.Select(x => x.Product).Distinct().OfType<Product>().ToArray();
    }

    /// <summary>
    /// en: Check whether this group contains any of the products.<br />
    /// ko: products중 하나라도 이 그룹에 포함되어 있는지 체크
    /// </summary>
    public bool ContainsProducts(Product[] products)
    {
        return _pairs.Any(x => products.Contains(x.Product));
    }

    public CellProductPair? FindPair(int x, int y)
    {
        return _pairs.FirstOrDefault(pair => pair.Cell.X == x && pair.Cell.Y == y);
    }

    public CellProductPair[] TraverseForDelivery()
    {
        var list = new List<CellProductPair>();
        for (var y = TopEnter.Y; y >= BottomEnter.Y; y--)
        {
            var x = TopEnter.X;
            CellProductPair? pair = FindPair(x, y);
            if (pair != null)
            {
                list.Add(pair);
            }
        }
        for (var y = BottomEnter.Y; y <= TopEnter.Y; y++)
        {
            var x = BottomEnter.X;
            CellProductPair? pair = FindPair(x, y);
            if (pair != null)
            {
                list.Add(pair);
            }
        }
        return list.ToArray();
    }

    /// <summary>
    /// en: Return a route for the serving robot based on the requested items and shelf stock.<br />
    /// ko: 서빙 로봇을 위한 경로 반환. 필요한 물품을 받은 뒤 선반 재고를 고려해서 경로를 반환한다.
    /// </summary>
    public CellProductPair[] TraverseForServing(Dictionary<Product, int> order)
    {
        order = order.ToDictionary(o => o.Key, o => o.Value); // en: copy
        // ko: 복사본을 만든다.
        var turnY = 0;
        
        // en: Check stock starting from the bottom of the shelf group.
        // ko: 선반 하단 부터 재고 파악한다.
        var leftX = TopEnter.X;
        var rightX = BottomEnter.X;
        for (var y = BottomEnter.Y; y <= TopEnter.Y; y++)
        {
            // en: The shelves on the left and right may contain the same product.
            // ko: left right가 같은 상품일 수도 있다.
            var leftShelf = TryGetShelfPair(leftX, y);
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
            var rightShelf = TryGetShelfPair(rightX, y);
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
        if (turnY == 0)
        {
            // en: There is nothing to pick up on these shelves.
            // ko: 이 선반 목록에선 집을게 없다.
            return [];
        }
        
        var list = new List<CellProductPair>();
        for (var y = BottomEnter.Y; y <= turnY; y++)
        {
            var x = BottomEnter.X;
            CellProductPair? pair = FindPair(x, y);
            if (pair != null)
            {
                list.Add(pair);
            }
        }
        for (var y = turnY; y >= BottomEnter.Y; y--)
        {
            var x = TopEnter.X;
            CellProductPair? pair = FindPair(x, y);
            if (pair != null)
            {
                list.Add(pair);
            }
        }
        
        return list.ToArray();
    }
    
    CellProductPair TryGetShelfPair(int x, int y)
    {
        return _pairs.FirstOrDefault(pair => pair.X == x && pair.Y == y);
    }
}

interface IStoreMap
{
    /// <summary>
    /// en: Position the robot can reach to unload items from the truck.<br />
    /// ko: 트럭에서 물건을 받을 수 있는 위치 (로봇이 갈 수 있다)
    /// </summary>
    //MyCell GarageCell { get; }
    /// en: Location of the register itself (the cashier's standing position is separate).
    /// ko: 계산대의 위치. (로봇이 갈 수 있는 캐셔의 위치가 아니다.)
    MyCell[] Registers { get; }

    /// <summary>
    /// en: Cells from which the robot can stock or pick from the shelf. Use this list to build the graph.<br />
    /// ko: 선반에 접근할 수 있는 셀 목록. 여기에서 넣고 뺄 수 있다. Graph를 만들 때 사용한다.
    /// </summary>
    MyCell[] GetFrontOfShelfCells();
    /// <summary>
    /// en: Return the list of shelf groups.<br />
    /// ko: 선반 그룹 목록을 반환한다.
    /// </summary>
    ShelfGroup[] GetAllShelfGroup(int startIndex);
    /// <summary>
    /// en: Return the list of shelf groups.<br />
    /// ko: 선반 그룹 목록을 반환한다.
    /// </summary>
    ShelfGroup GetShelfGroup(int index);
}
class StoreMap : IStoreMap
{
    private readonly IStaticData _static;
    private readonly List<CellProductPair> _cellProductList;
    private readonly ShelfGroup[] _shelfs;

    public MyCell GarageCell => new MyCell(store.GetGarageX(), store.GetGarageY());
    public MyCell[] Registers => store.FindAll(Entity.Register)
        .Select(x => new MyCell(x.GetX(), x.GetY()))
        .ToArray();

    public StoreMap(IStaticData staticData)
    {
        _static = staticData;
        _cellProductList = CreateCellData(_static);
        _shelfs = SplitShelfGroup();
    }

    #region Create Cell Product Pair
    private List<CellProductPair> CreateCellData(IStaticData staticData)
    {
        List<CellProductPair> cellProductList = new();
        for (var x = 0; x < store.GetWidth(); x++)
        {
            for (var y = 0; y < store.GetHeight(); y++)
            {
                var entity = store.GetEntity(x, y);
                if (entity != null && staticData.IsProduct(entity.Value))
                {
                    var product = staticData.GetProductFromEntity(entity.Value);
                    var pickupData = GetPickupData(x, y, product);
                    cellProductList.Add(pickupData);
                }
            }
        }
        return cellProductList;
    }

    /// <summary>
    /// en: Get the cells from which the robot can pick up items from the display at (x, y).<br />
    /// ko: (x, y) 진열대에서 물건을 집을 수 있는 셀을 구한다.
    /// </summary>
    private CellProductPair GetPickupData(int x, int y, Product product)
    {
        // en: Items can only be picked up from the left or right of the display.
        // ko: 진열대의 왼쪽이나 오른쪽에서만 집을 수 있다.
        if (IsPickupCell(x - 1, y, product))
        {
            return new(new MyCell(x, y), new MyCell(x - 1, y), product, Direction.Right);
        }
        if (IsPickupCell(x + 1, y, product))
        {
            return new(new MyCell(x, y), new MyCell(x + 1, y), product, Direction.Left);
        }
        Console.Error.WriteLine($"{x}, {x}, {product}");
        return null;
    }
    /// <summary>
    /// en: Check whether the robot can pick up an item from (x, y).<br />
    /// ko: (x, y)에서 물건을 집을 수 있는지 확인한다.
    /// </summary>
    private bool IsPickupCell(int x, int y, Product product)
    {
        var isInStore = x >= 0 && x < store.GetWidth()
            && y >= 0 && y < store.GetHeight();

        if (isInStore)
        {
            var directions = store.GetPickupDirections(x, y, product);
            return directions.Count() > 0;
        }
        else
        {
            return false;
        }
    }
    #endregion

    public MyCell[] GetFrontOfShelfCells()
    {
        return _cellProductList
            .Select(x => x.Cell)
            .ToArray();
    }

    #region ShelfGroup
    private ShelfGroup[] SplitShelfGroup()
    {
        List<List<CellProductPair>> items = new List<List<CellProductPair>>();
        foreach (var data in _cellProductList)
        {
            var line = items.FirstOrDefault(line => Math.Abs(line[0].Cell.X - data.Cell.X) <= 1);
            if (line == default(List<CellProductPair>))
            {
                items.Add(new List<CellProductPair> { data });
            }
            else
            {
                line.Add(data);
            }
        }
        return items
            .Select(line => new ShelfGroup(line.ToArray()))
            .OrderBy(line => line.TopEnter.X)
            .ToArray();
    }
    public ShelfGroup[] GetAllShelfGroup(int startIndex)
    {
        List<ShelfGroup> shelfs = new List<ShelfGroup>();
        for (var i = 0; i < _shelfs.Count(); i++)
        {
            var index = (i + startIndex) % _shelfs.Count();
            shelfs.Add(_shelfs[index]);
        }
        return shelfs.ToArray();
    }
    public ShelfGroup GetShelfGroup(int index)
    {
        return _shelfs[index];
    }
    #endregion
}


