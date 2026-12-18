<Query Kind="Program">
  <Namespace>System.Threading.Tasks</Namespace>
</Query>

#load "../basecode"
#load "./StoreMap"
#load "./PathManager"
#load "./StaticData"
#load "./RobotBase"

class ShelfData
{
    public Product Product { get; private set; }
    public int Capacity { get; private set; }
    public MyCell ShelfPosition { get; private set; }
    public List<MyCell> Cells { get; private set; }
    public ShelfData(MyCell shelfPosition, MyCell cell, Product product, int capacity)
    {
        ShelfPosition = shelfPosition;
        Cells = new List<MyCell>();
        Cells.Add(cell);
        Product = product;
        Capacity = capacity;
    }
}
class DeliveryRobot : RobotBase
{
    private List<ShelfData> _shelfs = new();

    public DeliveryRobot(IStaticData staticData, IStoreMap map, IPathManager pathManager)
        : base(staticData, map, pathManager)
    {
    }
    /// <summary>
    /// en: MainLoop<br />
    /// ko: 메인 루프
    /// </summary>
    public void Run()
    {
        // en: Traverse the route and collect shelf objects.
        // ko: 한 바퀴 돌면서 선박 객체를 가져온다.
        // en: Do this once at startup and repeat it later as needed.
        // ko: 일단 시작 할 때 한 번만 하고, 그 이후에 필요하면 또 하자.
        CollectShelfs();
        while (true)
        {
            // en: Delivery request
            // ko: 배송 요청
            if (CallDelivery())
            {
                // en: Move to the front of the garage.
                // ko: 차고 앞으로 이동
                GotoGarage();
                // en: Unload
                // ko: 하차
                PickFromTruck();
                // en: Put the items on the shelf.
                // ko: 선반에 넣는다.
                PutToShelf();
            }
            else
            {
                GotoGarage();
                if (store.IsTruckHere() && robot.IsAtTruck())
                {
                    PickFromTruck();
                    PutToShelf();
                }
                robot.Move(Direction.Right);
                robot.Move(Direction.Left);
            }
        }
    }

    /// <summary>
    /// en: Traverse the route and collect shelf objects.<br />
    /// ko: 한 바퀴 돌면서 선반 객체를 가져온다.
    /// </summary>
    public void CollectShelfs()
    {
        _shelfs.Clear();
        var cells = _map.GetShelfCells();
        if (_path.ContainsInCell(cells, MyCell) == false)
        {
            // en: Return to the starting position if the robot is off the route entirely.
            // ko: 경로에서 완전히 벗어나있으면 일단 시작 위치로 이동한다.
            Goto(cells[0]);
        }
        CellProductPair? prevCell = null;
        ShelfData? prevShelfData = null;
        foreach (var cell in cells)
        {
            // en: Move first!
            // ko: 일단 이동!
            Goto(cell);
            if (_map.IsFrontOfShelf(cell))
            {
                // en: The robot reached the shelf.
                // ko: 선반 앞에 도착했다.
                var cellData = _map.GetCellProductPair(cell);
                if (prevCell != null && prevShelfData != null && IsDuplicatedShelf(prevCell, cellData!))
                {
                    // en: Skip it if it duplicates the previous entry.
                    // ko: 앞과 중복이면 넘어간다.
                    prevCell = cellData;
                    prevShelfData.Cells.Add(cell);
                    continue;
                }
                // en: Face the shelf.
                // ko: 선반을 바라본다.
                robot.Turn(cellData!.Direction);
                var shelf = robot.GetShelf();
                var shelfCapacity = shelf.GetCapacity();
                var entity = _static.GetEntityFromProduct(cellData.Product);
                var shelfData = new ShelfData(cellData.ShelfPosition, cell, cellData.Product, shelf.GetCapacity());
                _shelfs.Add(shelfData);
                prevCell = cellData;
                prevShelfData = shelfData;
            }
        }
    }
    private bool IsDuplicatedShelf(CellProductPair cell1, CellProductPair cell2)
    {
        // en: Treat adjacent cells with the same entity as duplicates.
        // ko: 인접해 있고, 같은 entity면 중복이라고 하자.
        return cell1.Product == cell2.Product &&
            Math.Abs(cell1.Cell.X - cell2.Cell.X) + Math.Abs(cell1.Y - cell2.Y) == 1;
    }
    
    /// <summary>
    /// en: Go to the front of the garage.<br />
    /// ko: 차고 앞으로 간다.
    /// </summary>
    private void GotoGarage()
    {
        var target = new MyCell(store.GetGarageX(), store.GetGarageY());
        Goto(target);
        robot.Turn(store.GetGarageSide());
    }
    record ShelfOrder(Product Product, int Stock, int Capacity, double Random);
    /// <summary>
    /// en: Request a delivery.<br />
    /// ko: 배송 요청한다.
    /// </summary>
    private bool CallDelivery()
    {
        if (store.IsTruckAway() == false)
            return false;

        // en: Order items with the most vacant slots first.
        // ko: 빈 공간이 많은 순으로 주문한다.
        // en: Randomize the order when the number of vacant slots ties.
        // ko: 빈 공간이 같다면 랜덤을 사용해서 순서를 섞는다.
        var orderShelfs = _shelfs
            .Select(x => new ShelfOrder(x.Product, store.GetStock(x.ShelfPosition.X, x.ShelfPosition.Y), x.Capacity, Random.Shared.Next()))
            // en: Handle shelves with more vacant slots first, prioritizing empty shelves.
            // ko: 많이 비어있는 것 먼저 처리한다. 완전 비어 있으면 우선순위를 높인다.
            .OrderByDescending(x => (x.Stock == 0 ? 999 : (x.Capacity - x.Stock)))
            .ThenBy(x => x.Random)
            .ToArray();

        robot.GetList().Clear();
        foreach (var shelfOrder in orderShelfs)
        {
            // en: Request at most three units of each product so no one product takes up most of the order.
            // ko: 한 상품당 최대 3개만 신청하자. (한 상품이 너무 독점하지 않도록 방지)
            var deliveryCount = Math.Min(3, shelfOrder.Capacity - shelfOrder.Stock);
            for (var i = 0; i < deliveryCount; i++)
            {
                if (robot.GetList().Count() < store.GetTruckCapacity())
                {
                    robot.GetList().Add(shelfOrder.Product);
                }
            }
        }
        if (robot.GetList().Any())
        {
            store.CallDelivery(robot.GetList());
            return true;
        }
        else
        {
            return false;
        }
    }
    /// <summary>
    /// en: Unload the truck. Return true if all items were removed, or false if some remain.<br />
    /// ko: 트럭에서 물건을 내린다. 다 꺼냈으면 true 남았으면 false
    /// </summary>
    private bool PickFromTruck()
    {
        while (true)
        {
            if (store.IsTruckHere())
            {
                GotoGarage();
                if (robot.IsAtTruck())
                {
                    break;
                }
                else
                {
                    robot.Move(Direction.Right);
                    robot.Move(Direction.Left);
                }
            }
            else
            {
                robot.Move(Direction.Right);
                robot.Move(Direction.Left);
            }
        }
        var allProducts = robot.GetDelivery();
        foreach (var item in allProducts)
        {
            if (robot.Pick(item) == false)
            {
                return false;
            }
        }
        return true;
    }
    /// <summary>
    /// en: Put the items on the shelf.<br />
    /// ko: 선반에 물건을 넣는다.
    /// </summary>
    private void PutToShelf()
    {
        var carriedItems = robot.GetCarried();
        var targetProducts = carriedItems.Distinct();
        // en: Find the shelf's location.
        // ko: 선반의 위치를 찾는다.
        var targetShelfs = _shelfs
            .Where(shelf => targetProducts.Contains(shelf.Product))
            .ToArray();
        var targetCells = targetShelfs.Select(x => x.Cells[0]).ToArray();
        var paths = _path.GetPathTraverse(MyCell, targetCells);
        foreach (var cell in paths)
        {
            Goto(cell);
            if (targetCells.Contains(cell))
            {
                var cellProductPair = _map.GetCellProductPair(cell);
                var product = cellProductPair.Product;
                robot.Turn(cellProductPair.Direction);
                
                while (robot.Has(product))
                {
                    // en: The loop runs indefinitely if the shelf fills up and cannot take any more items.
                    // ko: 선반이 꽉 차서 더 이상 못 넣는 경우 무한루프에 빠진다.
                    // en: This will probably be rare.
                    // ko: 그런데 이런 일은 잘 없을 것 같다.
                    // en: Revisit this when there are two delivery robots.
                    // ko: 배송로봇이 2명이 될 때 생각해보자.
                    robot.PutOnShelf(product);
                }
            }
        }
    }
}