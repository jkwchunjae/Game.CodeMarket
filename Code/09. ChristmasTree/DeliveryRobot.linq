<Query Kind="Program">
  <Namespace>System.Threading.Tasks</Namespace>
</Query>

#load "../basecode"
#load "./ShelfGroup"
#load "./StoreMap"
#load "./PathManager"
#load "./StaticData"
#load "./RobotBase"

class DeliveryRobotInit
{
    public int StartIndex { get; set; }
    public int[] MyShelfGroups { get; set; }
    public int GarageX { get; set; }
}
class DeliveryRobot : RobotBase
{
    private readonly ShelfData[] _shelfs;
    private readonly int _startIndex;
    private readonly int[] _myShelfGroups;
    private readonly MyCell _garageCell;
    private readonly Product[] _myProducts;
    private readonly Dictionary<int, Product[]> _myProductsByIndex;

    private int _lastDeliveryShelfGroup = 0;

    public DeliveryRobot(DeliveryRobotInit init, IStaticData staticData, IStoreMap map, IPathManager pathManager)
        : base(staticData, map, pathManager)
    {
        _startIndex = init.StartIndex;
        _myShelfGroups = init.MyShelfGroups;
        _garageCell = new MyCell(init.GarageX, store.GetGarageY());
        _myProducts = _myShelfGroups
            .Select(index => map.GetShelfGroup(index))
            .SelectMany(group => group.TargetProducts)
            .ToArray();
        _myProductsByIndex = _myShelfGroups
            .ToDictionary(index => index, index => map.GetShelfGroup(index).TargetProducts);
        _shelfs = map.GetAllShelfGroup(0)
            .SelectMany(group => group.Shelfs)
            .ToArray();
        _lastDeliveryShelfGroup = _myShelfGroups[0];
        Console.Error.WriteLine($"MyProduct: {string.Join(", ", _myProducts)}");
    }
    /// <summary>
    /// en: MainLoop<br />
    /// ko: 메인 루프
    /// </summary>
    public void Run()
    {
        // en: Traverse the route without collecting shelf objects.
        // ko: 한 바퀴 돌면서 선박 객체를 가져오지 않는다.
        // en: Everything was moved to StaticData once there were no more upgrades left.
        // ko: 더 이상 업그레이드 할게 없어서 StaticData로 다 옮겼다.
        while (true)
        {
            // en: Delivery request
            // ko: 배송 요청
            if (store.IsTruckHere())
            {
                store.SendTruckAway();
            }
            if (CallDelivery())
            {
                // en: Move to the front of the garage.
                // ko: 차고 앞으로 이동
                GotoGarage();
                // en: Unload
                // ko: 하차
                var targetShelfIndexes = PickFromTruck();
                if (targetShelfIndexes.Any())
                {
                    robot.Move(Direction.Down);
                    // en: Put the items on the shelf.
                    // ko: 선반에 넣는다.
                    PutToShelf(targetShelfIndexes);
                }
            }
            else
            {
                GotoGarage();
                if (store.IsTruckHere() && robot.IsAtTruck())
                {
                    var targetShelfIndexes = PickFromTruck();
                    if (targetShelfIndexes.Any())
                    {
                        robot.Move(Direction.Down);
                        PutToShelf(targetShelfIndexes);
                        GotoGarage();
                    }
                }
            }
        }
    }

    /// <summary>
    /// en: Go to the front of the garage.<br />
    /// ko: 차고 앞으로 간다.
    /// </summary>
    private void GotoGarage()
    {
        Goto(_garageCell);
        robot.Turn(store.GetGarageSide());
    }

    #region CallDelivery: 배송 요청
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

        if (store.IsTruckAway() == false)
            return false;

        robot.GetList().Clear();
        foreach (var shelf in _shelfs)
        {
            // en: Request at most three units of each product so no one product takes up most of the order.
            // ko: 한 상품당 최대 3개만 신청하자. (한 상품이 너무 독점하지 않도록 방지)
            //var deliveryCount = Math.Min(5, shelfOrder.Capacity - shelfOrder.Stock);
            var deliveryCount = shelf.EmptyCount;
            if (robot.Has(shelf.Product))
            {
                // en: Skip items the robot already holds when placing a delivery order.
                // ko: 내가 들고있는건 주문할 필요 없다.
                var myCount = this.GetCarried(shelf.Product);
                deliveryCount = Math.Max(0, deliveryCount - myCount);
            }
            AddProductIfPossibleWithCount(shelf.Product, deliveryCount);

            if (store.IsTruckAway() == false)
                return false;
        }
        // en: If the order includes bread.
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
    /// en: Unload the truck and return the list of shelves associated with the items unloaded.<br />
    /// ko: 트럭에서 물건을 내린다. 트럭에서 꺼낸 물건이 포함된 선반 목록
    /// </summary>
    private int[] PickFromTruck()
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
        // en: Carry items one shelf at a time if they cannot all fit.
        // ko: 다 들 수 없으면 선반 단위로 나눠서 들자.
        var myProductCount = allProducts.Count(p => _myProducts.Contains(p));
        var myRemainCount = robot.GetCapacity() - robot.GetLoad();
        var canPickAll = myRemainCount > myProductCount;
        
        if (myProductCount == 0)
        {
            // en: What if there is nothing to pick up?
            // ko: 내가 들게 없으면?
            return [];
        }
        else if (canPickAll)
        {
            #region 전부 다 들 수 있는 경우
            // en: The robot can carry everything.
            // ko: 전부 다 들 수 있는 경우.
            foreach (var item in allProducts)
            {
                if (this.IsFull)
                    break;

                if (_myProducts.Contains(item))
                {
                    var shelfEmptyCount = _shelfs.Sum(s => s.EmptyCount);
                    var myCarried = this.GetCarried(item);
                    if (myCarried >= shelfEmptyCount)
                        continue; // en: The robot already carries enough to fill the vacant shelf slots.
                        // ko: 선반에 비어있는 수량을 이미 내가 다 들었다.

                    if (robot.Pick(item) == false)
                        break;
                }
            }
            var pickItems = robot.GetCarried()
                .GroupBy(x => x)
                .ToDictionary(x => x.Key, x => x.Count());
            foreach (var index in _myShelfGroups)
            {
                // en: Return this value if every item picked up belongs to this shelf group.
                // ko: 내가 집은 상품이 모두 이 선반 그룹이면 이 값을 반환한다.
                var group = _map.GetShelfGroup(index);
                if (group.CanPutToShelfWithCount(pickItems))
                {
                    _lastDeliveryShelfGroup = index;
                    return GetShelfIndexByMyCarried();
                }
            }

            _lastDeliveryShelfGroup = _myShelfGroups[0];
            return GetShelfIndexByMyCarried();
            #endregion
        }
        else
        {
            #region 다 못 드는 경우. 선반 별로 나눠 들자.
            // en: Carry items by shelf if they cannot all fit.
            // ko: 다 못 드는 경우. 선반 별로 들자.
            for (var i = 0; i < _myShelfGroups.Count(); i++)
            {
                var shelfIndex = (i + _lastDeliveryShelfGroup - _myShelfGroups[0] + 1) % _myShelfGroups.Count() + _myShelfGroups[0];
                var group = _map.GetShelfGroup(shelfIndex);
                if (group.CanPutToShelf(allProducts.Distinct().ToArray()))
                {
                    foreach (var item in allProducts)
                    {
                        if (this.IsFull)
                            break;
                        if (_myProducts.Contains(item) == false)
                            continue;

                        var shelfEmptyCount = group.Shelfs.Sum(s => s.EmptyCount);
                        var myCarried = this.GetCarried(item);
                        if (myCarried >= shelfEmptyCount)
                            continue;
                            
                        if (robot.Pick(item) == false)
                        {
                            _lastDeliveryShelfGroup = shelfIndex;
                            return GetShelfIndexByMyCarried();
                        }
                    }
                    _lastDeliveryShelfGroup = shelfIndex;
                    return GetShelfIndexByMyCarried();
                }
            }
            throw new Exception("배달 로봇이 트럭에서 상품을 꺼내는 중 문제가 발생했습니다.");
            #endregion
        }
    }
    private int[] GetShelfIndexByMyCarried()
    {
        var products = robot.GetCarried().Distinct().ToArray();
        return _myShelfGroups
            .Where(index => _map.GetShelfGroup(index).CanPutToShelf(products))
            .ToArray();
    }
    #endregion
    
    #region PutToShelf: 선반에 물건을 넣는다.
    /// <summary>
    /// en: Put the items on the shelf.<br />
    /// ko: 선반에 물건을 넣는다.
    /// </summary>
    private void PutToShelf(int[] targetShelfIndexes /* en: Shelf groups assigned to this robot's route
       * ko: 내가 돌아야 하는 선반 그룹 */)
    {
        var carriedItems = robot.GetCarried();
        var targetProducts = carriedItems.Distinct().ToArray();
        
        // en: Select the assigned shelf groups that need a visit.
        // ko: 내가 담당해야 할 선반그룹 중에서 방문해야 할 선반 그룹을 고른다.
        var targetGroups = targetShelfIndexes
            .Select(index => _map.GetShelfGroup(index))
            .Where(group => group.CanPutToShelf(targetProducts))
            .ToArray();
            
        foreach (var group in targetGroups)
        {
            Goto(group.TopEnter);
            foreach (var shelf in group.TraverseForDelivery())
            {
                this.GotoShelf(shelf);
                
                if (shelf.IsFull)
                    continue;

                while (robot.Has(shelf.Product))
                {
                    // en: The shelf is full.
                    // ko: 선반이 꽉 찬 경우
                    if (shelf.IsFull)
                        break;
                    
                    this.Turn(shelf.PickDirection);
                    
                    // en: Otherwise, return failure.
                    // ko: 그 외 실패.
                    if (robot.PutOnShelf(shelf.Product) == false)
                    {
                        // en: The robot is holding items and the shelf is full.
                        // ko: 로봇 손엔 있는데 선반에 꽉 찬 경우
                        break;
                    }
                }
            }

            // en: Request deliveries periodically. It is fine if a request fails.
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
