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
    public Product[] MyProducts { get; set; }
    public int GarageY { get; set; }
}
class DeliveryRobot : RobotBase
{
    private readonly ShelfData[] _shelfs;
    private readonly ShelfGroup[] _myShelfGroups;
    private readonly MyCell _garageCell;
    private readonly Product[] _myProducts;

    /// <summary>
    /// en: Did this robot pick up items from the right side of the garage? Wait for the robot on the left to pick up its items.<br/>
    /// ko: 차고 오른쪽에서 물건을 집었나? 왼쪽 유저가 물건을 집을 때 까지 기다려야한다.
    /// </summary>
    private bool TopRobot = false;
    /// <summary></summary>
    private bool BottomRobot => !TopRobot;
    
    private int _deliveredCount = 0;
    private int _pickCount = 0;

    public DeliveryRobot(DeliveryRobotInit init, IStaticData staticData, IStoreMap map, IPathManager pathManager)
        : base(map, pathManager)
    {
        _myShelfGroups = new [] { 0, 1 }
            .Select(index => map.GetShelfGroup(index))
            .ToArray();
        _garageCell = new MyCell(store.GetGarageX(), init.GarageY);
        _myProducts = init.MyProducts;
        _shelfs = map.GetAllShelfGroup(0)
            .SelectMany(group => group.Shelfs)
            .ToArray();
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
                    // en: The upper robot must wait for the lower robot.
                    // ko: 위쪽 유저라면 아랫쪽 유저를 기다려야한다.
                    WaitBottomRobot();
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
                        WaitBottomRobot();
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
        if (robot.GetX() == store.GetGarageX() && robot.GetY() == _garageCell.Y + 1)
        {
            // en: When the robot is already on the right at the start.
            // ko: 이미 우측에 위치한 경우. (초기에)
            TopRobot = true;
            robot.Turn(store.GetGarageSide());
            return;
        }

        Goto(_garageCell);
        if (robot.CanMove(Direction.Up))
        {
            robot.Move(Direction.Up);
            TopRobot = true;
        }
        else
        {
            TopRobot = false;
        }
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
        foreach (var shelf in _shelfs.OrderBy(s => s.Stock))
        {
            var deliveryCount = shelf.EmptyCount;
            if (shelf.Product.GetSeason() != null && shelf.Product.IsInSeason())
            {
                // en: Order seasonal products up to the shelf's capacity.
                // ko: 시즌 상품은 용량 만큼 주문한다.
                deliveryCount = shelf.Capacity;
            }
            if (shelf.Product == Product.Bread)
            {
                deliveryCount = 8;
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
        if (robot.GetList().Any() && store.IsTruckAway())
        {
            store.CallDelivery(robot.GetList());
            //Console.Error.WriteLine("CallDelivery");
            //foreach (var (product, count) in robot.GetList().GroupBy(x => x).ToDictionary(x => x.Key, x => x.Count()))
            //{
            //    Console.Error.WriteLine($"{product}: {count}");
            //}
            //Console.Error.WriteLine($"Total: {robot.GetList().Count()}");
            return true;
        }
        else
        {
            return false;
        }
    }
    void AddProductIfPossibleWithCount(Product product, int count)
    {
        for (var i = 0; i < Math.Min(6, count); i++)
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
        _deliveredCount = allProducts.Count();
        var myCarried = robot.GetCarried()
            .GroupBy(product => product)
            .ToDictionary(x => x.Key, x => x.Count());
        var shelfStocks = _myShelfGroups
            .SelectMany(x => x.StockAll())
            .GroupBy(x => x.Key)
            .ToDictionary(x => x.Key, x => x.Sum(e => e.Value));
        var emptyCounts = _myShelfGroups
            .SelectMany(x => x.EmptyCountAll())
            .GroupBy(x => x.Key)
            //.ToDictionary(x => x.Key, x => x.Sum(e => e.Value) + (x.Key.GetSeason() != null && x.Key.IsInSeason() ? 3 : 0))
            .ToDictionary(x => x.Key, x => x.Sum(e => e.Value))
            .ToDictionary(x => x.Key, x => x.Value);
        var deliveryCounts = allProducts
            .GroupBy(product => product)
            .ToDictionary(x => x.Key, x => x.Count())
            .OrderBy(x => shelfStocks[x.Key]) // en: Pick from the shelves with the lowest stock first.
            // ko: 재고가 없는 순으로 담는다.
            .ToDictionary(x => x.Key, x => x.Value);

        _pickCount = 0;
        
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
                    if (robot.Pick(product))
                    {
                        _pickCount += 1;
                    }
                    else
                    {
                        break;
                    }
                }
            }
        }


        //Console.Error.WriteLine("Carried");
        //foreach (var (product, count) in robot.GetCarried().GroupBy(x => x).ToDictionary(x => x.Key, x => x.Count()))
        //{
        //    Console.Error.WriteLine($"{product}: {count}");
        //}
        //Console.Error.WriteLine($"Total: {robot.GetLoad()}");

        return robot.GetLoad() > 0;
    }

    private void WaitBottomRobot()
    {
        if (BottomRobot)
            return;

        // en: Compare the delivered quantity, the quantity picked up by this robot, and the quantity still on the truck to tell whether the robot on the left picked up items.
        // ko: 트럭이 가져온 물건수, 내가 집은 물건수, 지금 트럭에 남아있는 물건 수를 보면 왼쪽 로봇이 집어갔는지 알 수 있다.
        while (true)
        {
            // en: When the truck is absent, no check is needed. The robot on the left will leave soon too.
            // ko: 트럭이 여기 없으면 생각할 것이 없다. 왼쪽 유저도 곧 출발할거다.
            if (store.IsTruckHere() == false)
                break;
            
            var currentTruckCount = robot.GetDelivery().Count();
            
            if (_deliveredCount - _pickCount != currentTruckCount)
            {
                // en: The counts differ! The robot on the left picked up the items.
                // ko: 다르다! 왼쪽 로봇이 집어갔다!
                if (robot.CanMove(Direction.Down))
                {
                    // en: Once leftward movement is possible, the robot on the left has finished picking up items and left.
                    // ko: 왼쪽으로 갈 수 있어야 왼쪽 유저가 집어서 떠난 것이다.
                    break;
                }
            }
        }
        
        TopRobot = false;
        store.SendTruckAway();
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
                CallDelivery();
            }

            // en: Try requesting a delivery along the way. Continue if the request fails.
            // ko: 중간중간 배송 요청을 한다. (실패해도 그만이고, 요청하면 좋은거고)

            //if (store.IsTruckHere())
            //{
            //    store.SendTruckAway();
            //}
            //CallDelivery();
        }
    }
    #endregion
}
