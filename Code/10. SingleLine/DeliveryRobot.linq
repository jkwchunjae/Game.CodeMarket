<Query Kind="Program">
  <Namespace>System.Threading.Tasks</Namespace>
</Query>

#load "../basecode"
#load "./Types"
#load "./ShelfGroup"
#load "./StoreMap"
#load "./PathManager"
#load "./StaticData"
#load "./RobotBase"

class DeliveryRobotInit
{
    public int[] MyShelfGroups { get; set; }
    public int GarageX { get; set; }
}
class DeliveryRobot : RobotBase
{
    private readonly ShelfData[] _shelfs;
    private readonly ShelfGroup[] _myShelfGroups;
    private readonly MyCell _garageCell;
    private readonly Product[] _myProducts;

    public DeliveryRobot(DeliveryRobotInit init, IStaticData staticData, IStoreMap map, IPathManager pathManager)
        : base(map, pathManager)
    {
        _myShelfGroups = init.MyShelfGroups
            .Select(index => map.GetShelfGroup(index))
            .ToArray();
        _garageCell = new MyCell(init.GarageX, store.GetGarageY());
        _myProducts = _myShelfGroups
            .SelectMany(group => group.TargetProducts)
            .ToArray();
        _shelfs = map.GetAllShelfGroup(0)
            .SelectMany(group => group.Shelfs)
            .ToArray();
        Console.Error.WriteLine($"MyProduct: {string.Join(", ", _myProducts)}");
    }
    /// <summary>
    /// en: MainLoop<br/>
    /// ko: 메인 루프
    /// </summary>
    public void Run()
    {
        // en: Make one pass without collecting shelf objects.
        // ko: 한 바퀴 돌면서 선박 객체를 가져오지 않는다.
        // en: Moved everything to StaticData because there are no upgrades left.
        // ko: 더 이상 업그레이드 할게 없어서 StaticData로 다 옮겼다.
        while (true)
        {
            // en: Request a delivery.
            // ko: 배송 요청
            if (CallDelivery())
            {
                // en: Move in front of the garage.
                // ko: 차고 앞으로 이동
                GotoGarage();
                // en: Unload the truck.
                // ko: 하차
                if (PickFromTruck())
                {
                    // en: Put the items on the shelf.
                    // ko: 선반에 넣는다.
                    PutToShelf();
                }
            }
            else
            {
                GotoGarage();
                if (store.IsTruckHere() && robot.IsAtTruck())
                {
                    if (PickFromTruck())
                    {
                        PutToShelf();
                        GotoGarage();
                    }
                }
            }
        }
    }

    /// <summary>
    /// en: Moves in front of the garage.<br/>
    /// ko: 차고 앞으로 간다.
    /// </summary>
    private void GotoGarage()
    {
        Goto(_garageCell);
        robot.Turn(store.GetGarageSide());
    }

    #region CallDelivery: 배송 요청
    /// <summary>
    /// en: Requests a delivery.<br/>
    /// ko: 배송 요청한다.
    /// </summary>
    private bool CallDelivery()
    {
        if (store.IsTruckAway() == false)
            return false;

        // en: Order for shelves with the most free space first.
        // ko: 빈 공간이 많은 순으로 주문한다.
        // en: Randomize the order among shelves with the same amount of free space.
        // ko: 빈 공간이 같다면 랜덤을 사용해서 순서를 섞는다.

        if (store.IsTruckAway() == false)
            return false;

        robot.GetList().Clear();
        foreach (var shelf in _shelfs)
        {
            var deliveryCount = shelf.EmptyCount;
            if (shelf.Product.GetSeason() != null && shelf.Product.IsInSeason())
            {
                // en: Order seasonal products up to the shelf's capacity.
                // ko: 시즌 상품은 용량 만큼 주문한다.
                deliveryCount = shelf.Capacity;
            }
            if (robot.Has(shelf.Product))
            {
                // en: Skip ordering items already in hand.
                // ko: 내가 들고있는건 주문할 필요 없다.
                var myCount = this.GetCarried(shelf.Product);
                deliveryCount = Math.Max(0, deliveryCount - myCount);
            }
            AddProductIfPossibleWithCount(shelf.Product, deliveryCount);

            if (store.IsTruckAway() == false)
                return false;
        }
        // en: If the order includes bread
        // ko: 빵이 주문내역에 있으면
        //if (robot.GetList().Count(x => x == Product.Bread) > 0)
        //{
        //    AddProductIfPossibleWithCount(Product.Bread, 1);
        //}
        //if (store.GetSeason() == Season.Spring)
        //{
        //    AddProductIfPossibleWithCount(Product.Fertilizer, 2);
        //}
        if (robot.GetList().Any() && store.IsTruckAway())
        {
            store.CallDelivery(robot.GetList());
            return true;
        }
        else
        {
            return false;
        }
    }
    void AddProductIfPossibleWithCount(Product product, int count)
    {
        for (var i = 0; i < count; i++)
        {
            if (product.GetSeason() == null || product.GetSeason() == store.GetSeason())
            {
                if (robot.GetList().Count() < store.GetTruckCapacity())
                {
                    robot.GetList().Add(product);
                }
            }
        }
    }
    #endregion
    
    #region PickFromTruck: 트럭에서 물건을 내린다.
    /// <summary>
    /// en: Unloads the truck and returns the list of shelves for the unloaded items.<br/>
    /// ko: 트럭에서 물건을 내린다. 트럭에서 꺼낸 물건이 포함된 선반 목록
    /// </summary>
    private bool PickFromTruck()
    {
        #region waiting truck
        while (true)
        {
            GotoGarage();
            if (store.IsTruckHere())
            {
                if (robot.IsAtTruck())
                {
                    break;
                }
            }
        }
        #endregion
        
        var allProducts = robot.GetDelivery();
        var deliveryCounts = allProducts
            .GroupBy(product => product)
            .ToDictionary(x => x.Key, x => x.Count());
        var myCarried = robot.GetCarried()
            .GroupBy(product => product)
            .ToDictionary(x => x.Key, x => x.Count());
        var emptyCounts = _myShelfGroups
            .SelectMany(x => x.EmptyCountAll())
            .GroupBy(x => x.Key)
            .ToDictionary(x => x.Key, x => x.Sum(e => e.Value) + (x.Key.GetSeason() != null && x.Key.IsInSeason() ? 3 : 0));
        
        foreach (var (product, deliveryCount) in deliveryCounts)
        {
            if (this.IsFull)
                break;
            if (emptyCounts.TryGetValue(product, out var emptyCount))
            {
                var myC = myCarried.TryGetValue(product, out var m) ? m : 0;
                // en: Quantity needed on the shelf: 5
                // ko: 선반에 필요한양: 5
                // en: Items in hand: 2
                // ko: 내가 손에 들고 있는 것: 2
                // en: Delivered quantity: 6
                // ko: 배송 된 양: 6
                // en: pickCount: 3 = min(6, 5 - 2)
                // ko: 집을 수량(pickCount): 3 = min(6, 5 - 2)
                var pickCount = Math.Min(deliveryCount, emptyCount - myC);
                for (var i = 0; i < pickCount; i++)
                {
                    if (this.IsFull)
                        break;
                    robot.Pick(product);
                }
            }
        }

        return robot.GetLoad() > 0;
    }
    #endregion
    
    #region PutToShelf: 선반에 물건을 넣는다.
    /// <summary>
    /// en: Puts items on the shelf.<br/>
    /// ko: 선반에 물건을 넣는다.
    /// </summary>
    private void PutToShelf()
    {
        foreach (var group in _myShelfGroups)
        {
            Goto(group.Enter);
            foreach (var cell in group.TraverseForDelivery())
            {
                this.Goto(cell);

                foreach (var shelf in group.FindShelf(cell))
                {
                    if (shelf.IsFull)
                        continue;

                    while (robot.Has(shelf.Product))
                    {
                        // en: When the shelf is full
                        // ko: 선반이 꽉 찬 경우
                        if (shelf.IsFull)
                            break;

                        this.Turn(shelf.PickDirection);

                        // en: Otherwise, the operation failed.
                        // ko: 그 외 실패.
                        if (robot.PutOnShelf(shelf.Product) == false)
                        {
                            // en: The robot has items in hand, but the shelf is full.
                            // ko: 로봇 손엔 있는데 선반에 꽉 찬 경우
                            break;
                        }
                    }
                }
            }

            // en: Try requesting a delivery along the way. Continue if the request fails.
            // ko: 중간중간 배송 요청을 한다. (실패해도 그만이고, 요청하면 좋은거고)

            if (store.IsTruckHere())
            {
                store.SendTruckAway();
            }
            CallDelivery();
        }
    }
    #endregion
}
