<Query Kind="Program">
  <Namespace>System.Threading.Tasks</Namespace>
</Query>

#load "../basecode"
#load "./StaticData"
#load "./ShelfGroup"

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
                        y++; // en: Skip the second tile of a two-tile shelf.
                        // ko: 2칸짜리 선반은 건너띈다.
                }
            }
        }
        return shelfList;
    }

    /// <summary>
    /// en: Get the cells from which the robot can pick up items from the display at (x, y).<br />
    /// ko: (x, y) 진열대에서 물건을 집을 수 있는 셀을 구한다.
    /// </summary>
    private ShelfData GetShelfData(int x, int y, ProductData productData)
    {
        // en: Shelves are always oriented vertically.
        // ko: 선반은 항상 세로로 놓여져있다.
        var shelfPositions = productData.ShelfSize == 1 ? new MyCell[] { new MyCell(x, y) } : new MyCell[] { new MyCell (x, y), new MyCell(x, y + 1) };
        
        // en: Items can only be picked up from the left or right of the display.
        // ko: 진열대의 왼쪽이나 오른쪽에서만 집을 수 있다.
        if (IsPickupCell(x - 1, y, productData.Product))
        {
            var pickups = productData.ShelfSize == 1
                ? new PickupData[] { new PickupData(productData.Product, new MyCell(x - 1, y), Direction.Right) }
                : new PickupData[] {
                    new PickupData(productData.Product, new MyCell(x - 1, y), Direction.Right),
                    new PickupData(productData.Product, new MyCell(x - 1, y + 1), Direction.Right),
                };
            return new ShelfData(productData, shelfPositions, pickups);
        }
        if (IsPickupCell(x + 1, y, productData.Product))
        {
            var pickups = productData.ShelfSize == 1
                ? new PickupData[] { new PickupData(productData.Product, new MyCell(x + 1, y), Direction.Left) }
                : new PickupData[] {
                    new PickupData(productData.Product, new MyCell(x + 1, y), Direction.Left),
                    new PickupData(productData.Product, new MyCell(x + 1, y + 1), Direction.Left),
                };
            return new ShelfData(productData, shelfPositions, pickups);
        }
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


