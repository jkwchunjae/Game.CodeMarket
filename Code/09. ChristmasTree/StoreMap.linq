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

/// <summary>상점이 모여있는 단위. 보통 로봇 하나가 담당한다.</summary>
class ShelfGroup
{
    private readonly ShelfData[] _shelfs;

    /// <summary>상단 입구 (좌측 상단)</summary>
    public MyCell TopEnter { get; private set; }
    /// <summary>하단 입구 (우측 하단)</summary>
    public MyCell BottomEnter { get; private set; }
    /// <summary>이 선반 그룹에 있는 상품들 (이 그룹 담당 배송 로봇은 이 상품만 트럭에서 꺼내고, 서빙 로봇은 이 상품만 고객에게 제공한다.)</summary>
    public Product[] TargetProducts { get; private set; }

    public ShelfGroup(ShelfData[] shelfs)
    {
        _shelfs = shelfs;
        
        MyCell[] pickupCells = shelfs.SelectMany(s => s.Pickup.Select(p => p.Position)).ToArray();

        // top enter
        var leftX = pickupCells.Min(p => p.X);
        var topY = pickupCells.Max(p => p.Y);
        TopEnter = new MyCell(leftX, topY);
        // bottom enter
        var rightX = pickupCells.Max(p => p.X);
        var bottomY = pickupCells.Min(p => p.Y);
        BottomEnter = new MyCell(rightX, bottomY);

        TargetProducts = shelfs.Select(x => x.ProductData.Product)
            .Distinct().OfType<Product>()
            .ToArray();
    }

    /// <summary>products중 하나라도 이 그룹에 포함되어 있는지 체크</summary>
    public bool ContainsProducts(Product[] products)
    {
        return TargetProducts.Any(product => products.Contains(product));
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

    /// <summary>서빙 로봇을 위한 경로 반환. 필요한 물품을 받은 뒤 선반 재고를 고려해서 경로를 반환한다.</summary>
    public ShelfData[] TraverseForServing(Dictionary<Product, int> order)
    {
        order = order.ToDictionary(o => o.Key, o => o.Value); // copy
        var turnY = 0;
        
        #region calc turnY: 어디까지 돌고올지 계산한다.
        // 선반 하단 부터 재고 파악한다.
        var leftX = TopEnter.X;
        var rightX = BottomEnter.X;
        for (var y = BottomEnter.Y; y <= TopEnter.Y; y++)
        {
            // left right가 같은 상품일 수도 있다.
            var leftShelf = FindShelf(leftX, y);
            if (leftShelf != null)
            {
                if (order.TryGetValue(leftShelf.Product, out var leftOrderCount))
                {
                    // 선반에 뭐라도 하나라도 있으면 들러야 한다.
                    if (leftShelf.Stock > 0 && leftOrderCount > 0)
                    {
                        // 필요한 상품 수 업데이트.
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
                    // 선반에 뭐라도 하나라도 있으면 들러야 한다.
                    if (rightShelf.Stock > 0 && rightOrderCount > 0)
                    {
                        // 필요한 상품 수 업데이트.
                        order[rightShelf.Product] = Math.Max(0, rightOrderCount - rightShelf.Stock);
                        turnY = y;
                    }
                }
            }
        }
        #endregion

        if (turnY == 0)
        {
            // 이 선반 목록에선 집을게 없다.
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

interface IStoreMap
{
    /// <summary>트럭에서 물건을 받을 수 있는 위치 (로봇이 갈 수 있다)</summary>
    //MyCell GarageCell { get; }
    /// 계산대의 위치. (로봇이 갈 수 있는 캐셔의 위치가 아니다.)
    MyCell[] Registers { get; }

    /// <summary> 선반에 접근할 수 있는 셀 목록. 여기에서 넣고 뺄 수 있다. Graph를 만들 때 사용한다. </summary>
    MyCell[] GetFrontOfShelfCells();
    /// <sumamry> 선반 그룹 목록을 반환한다. </summary>
    ShelfGroup[] GetAllShelfGroup(int startIndex);
    /// <sumamry> 선반 그룹 목록을 반환한다. </summary>
    ShelfGroup GetShelfGroup(int index);
}
class StoreMap : IStoreMap
{
    private readonly IStaticData _static;
    private readonly List<ShelfData> _shelfs;
    private readonly ShelfGroup[] _shelfGroups;

    public MyCell GarageCell => new MyCell(store.GetGarageX(), store.GetGarageY());
    public MyCell[] Registers => store.FindAll(Entity.Register)
        .Select(x => new MyCell(x.GetX(), x.GetY()))
        .ToArray();

    public StoreMap(IStaticData staticData)
    {
        _static = staticData;
        _shelfs = CreateShelfData(_static);
        _shelfGroups = SplitShelfGroup(_shelfs);
    }

    #region Create Cell Product Pair
    private List<ShelfData> CreateShelfData(IStaticData staticData)
    {
        List<ShelfData> shelfList = new();
        for (var x = 0; x < store.GetWidth(); x++)
        {
            for (var y = 0; y < store.GetHeight(); y++)
            {
                var entity = store.GetEntity(x, y);
                if (entity != null && staticData.IsProduct(entity.Value))
                {
                    var productData = staticData.GetProductData(entity.Value);
                    var shelfData = GetShelfData(x, y, productData);
                    shelfList.Add(shelfData);
                    
                    if (productData.ShelfSize == 2)
                        y++; // 2칸짜리 선반은 건너띈다.
                }
            }
        }
        return shelfList;
    }

    /// <summary>(x, y) 진열대에서 물건을 집을 수 있는 셀을 구한다.</summary>
    private ShelfData GetShelfData(int x, int y, ProductData productData)
    {
        // 선반은 항상 세로로 놓여져있다.
        var shelfPositions = productData.ShelfSize == 1 ? new MyCell[] { new(x, y) } : new MyCell[] { new (x, y), new(x, y + 1) };
        
        // 진열대의 왼쪽이나 오른쪽에서만 집을 수 있다.
        if (IsPickupCell(x - 1, y, productData.Product))
        {
            var pickups = productData.ShelfSize == 1
                ? new PickupData[] { new PickupData(productData.Product, new(x - 1, y), Direction.Right) }
                : new PickupData[] {
                    new PickupData(productData.Product, new(x - 1, y), Direction.Right),
                    new PickupData(productData.Product, new(x - 1, y + 1), Direction.Right),
                };
            return new ShelfData(productData, shelfPositions, pickups);
        }
        if (IsPickupCell(x + 1, y, productData.Product))
        {
            var pickups = productData.ShelfSize == 1
                ? new PickupData[] { new PickupData(productData.Product, new(x + 1, y), Direction.Left) }
                : new PickupData[] {
                    new PickupData(productData.Product, new(x + 1, y), Direction.Left),
                    new PickupData(productData.Product, new(x + 1, y + 1), Direction.Left),
                };
            return new ShelfData(productData, shelfPositions, pickups);
        }
        return null;
    }
    /// <summary>(x, y)에서 물건을 집을 수 있는지 확인한다.</summary>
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
        return _shelfs
            .SelectMany(x => x.Pickup.Select(p => p.Position))
            .ToArray();
    }

    #region ShelfGroup
    private ShelfGroup[] SplitShelfGroup(List<ShelfData> shelfs)
    {
        List<List<ShelfData>> items = new List<List<ShelfData>>();
        foreach (var shelf in _shelfs)
        {
            var line = items.FirstOrDefault(line => Math.Abs(line[0].Pickup[0].Position.X - shelf.Pickup[0].Position.X) <= 1);
            if (line == default(List<ShelfData>))
            {
                items.Add(new List<ShelfData> { shelf });
            }
            else
            {
                line.Add(shelf);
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
        for (var i = 0; i < _shelfGroups.Count(); i++)
        {
            var index = (i + startIndex) % _shelfGroups.Count();
            shelfs.Add(_shelfGroups[index]);
        }
        return shelfs.ToArray();
    }
    public ShelfGroup GetShelfGroup(int index)
    {
        return _shelfGroups[index];
    }
    #endregion
}


