<Query Kind="Statements">
  <Namespace>System.Threading.Tasks</Namespace>
</Query>

#load "../basecode"

record RobotInit(int Number, Dictionary<Product, int> PickConfig);

class RobotBase
{
    private readonly int _robotNumber;
    private readonly Dictionary<Product, int> _pickConfig;
    private readonly string _move = "RRRRRULLLLLD";
    //private readonly string _move = "RRRRRRRRRULLLLLLLLLD";
    private int _moveIndex;
    private readonly Dictionary<Product, int> _remainProducts = new();

    public RobotBase(RobotInit init)
    {
        _robotNumber = init.Number;
        _pickConfig = init.PickConfig
            .Where(x => x.Value > 0)
            .ToDictionary(x => x.Key, x => x.Value);
        _moveIndex = CalcFirstMoveIndex();
    }
    
    private int CalcFirstMoveIndex()
    {
        var x = robot.GetX();
        var y = robot.GetY();
        
        if (y == 2)
        {
            return x;
        }
        else
        {
            return _move.Length - x - 1;
        }
    }
    
    public void Run()
    {
        while (true)
        {
            // en: Keep looping through the route.
            // ko: 계속 순회한다.
            // en: Take an order when in front of a register.
            // ko: 계산대 앞이면 주문을 받는다.
            // en: Fill the order when in front of the bag.
            // ko: 봉투 앞이면 주문을 처리한다.
            // en: Unload items when in front of the truck.
            // ko: 트럭 앞이면 물건을 꺼낸다.
            TakeOrderAndPutInBag();
            GotoGarage();
            PickFromTruck();
        }
    }
    
    #region Order and put in bag
    private void TakeOrderAndPutInBag()
    {
        if (IsFrontOfRegister())
        {
            var order = TakeOrder();
            MoveNext();
            PutInBag(order);
            SaveRemainProduct(order);
            MoveNext();
        }
        else if (IsFrontOfBag())
        {
            MoveNext();
        }
    }
    private bool IsFrontOfRegister()
    {
        return robot.GetY() == 2 && robot.GetX() % 2 == 0;
    }
    private bool IsFrontOfBag()
    {
        return robot.GetY() == 2 && robot.GetX() % 2 == 1;
    }
    #region TakeOrder
    private Order TakeOrder()
    {
        robot.Turn(Direction.Down);

        var order = robot.TakeOrder();
        var customer = robot.GetCustomer();
        if (order != null)
        {
            RemoveAlcoholWhenNight(order);
            RemoveWhenNotSeason(order);
            if (customer != null)
            {
                RemoveAdultOnlyProduct(order, customer);
            }
        }
        return order;
    }

    /// <summary>
    /// en: Minors cannot buy beer or cigarettes.<br/>
    /// ko: 미성년자는 맥주, 담배를 살 수 없다.
    /// </summary>
    void RemoveAdultOnlyProduct(Order order, Customer customer)
    {
        if (IsKids(customer))
        {
            RemoveItem(order, item => item.IsAdultsOnly());
        }
    }
    bool IsKids(Customer customer)
    {
        if (customer != null)
        {
            if (customer.IsAdult() == false)
            {
                return true;
            }
        }
        return false;
    }
    /// <summary>
    /// en: Alcohol sales are prohibited at night.<br/>
    /// ko: 밤에는 주류를 판매하면 안된다.
    /// </summary>
    void RemoveAlcoholWhenNight(Order order)
    {
        if (IsAlcoholAllowedTime() == false)
        {
            RemoveItem(order, item => item.IsAlcohol());
        }
    }
    bool IsAlcoholAllowedTime()
    {
        var hour = store.GetHour();
        if (hour >= 6)
        {
            if (hour < 22)
            {
                return true;
            }
        }
        return false;
    }
    /// <summary>
    /// en: Some products can be ordered only in specific seasons. Remove out-of-season products from the order.<br/>
    /// ko: 특정 계절에만 주문할 수 있는 상품이 있다. 계절에 맞지 않으면 주문에서 뺀다.
    /// </summary>
    void RemoveWhenNotSeason(Order order)
    {
        RemoveItem(order, item =>
        {
            return robot.Has(item) == false && item.IsInSeason() == false;
        });
    }
    void RemoveItem(Order order, Func<Product, bool> condition)
    {
        var products = order.GetProducts();
        foreach (var item in products)
        {
            if (condition(item))
            {
                order.Remove(item);
            }
        }
    }
    #endregion
    private void PutInBag(Order order)
    {
        if (order == null)
            return;

        // en: Put down any carried items that can fill the order.
        // ko: 내가 가지고 있는 것 중에 줄 수 있는게 있으면 내려놓는다.
        robot.Turn(Direction.Down);
        foreach (var item in order.GetProducts())
        {
            while (order.GetRemaining(item) > 0 && robot.Has(item))
            {
                robot.PutInBag(item);
            }
        }
    }
    
    private void SaveRemainProduct(Order order)
    {
        if (order == null)
            return;
            
        if (robot.GetX() <= 1)
        {
            _remainProducts.Clear();
        }
        foreach (var product in order.GetProducts())
        {
            var remain = order.GetRemaining(product);
            if (remain > 0)
            {
                _remainProducts[product] = _remainProducts.GetValueOrDefault(product, 0) + remain;
            }
        }
    }

    #endregion

    #region Goto Garage
    private void GotoGarage()
    {
        if (robot.GetY() != 3)
            return;

        while (robot.GetX() != 0)
            MoveNext();
    }
    #endregion
    
    #region Pick from Truck
    private void PickFromTruck()
    {
        // en: Pick up the quantities in PickConfig.
        // ko: PickConfig만큼 집는다.
        // en: Subtract the items already held before picking up more.
        // ko: 내 손에 있는 것은 빼고 집는다.
        // en: If on the upper tile, move to the lower tile whenever it is free.
        // ko: 내가 위 칸이면 아래 칸이 비어있으면 되도록 아래 칸으로 간다.
        
        if (robot.GetX() != 0)
            return;
            
        var carried = robot.GetCarried()
            .GroupBy(p => p)
            .ToDictionary(x => x.Key, x => x.Count());
        
        var pickCount = 0;
        foreach (var (product, count) in _pickConfig)
        {
            if (store.IsTruckHere() == false)
                break;
            if (product.IsInSeason() == false)
                continue;

            // en: Quantity to unload from the truck
            // ko: 트럭에서 꺼내야 할 수량
            var needCount = count - carried.GetValueOrDefault(product, 0);
            
            for (var i = 0; i < needCount; i++)
            {
                var delivered = robot.GetDelivery();
                if (delivered.Contains(product))
                {
                    if (robot.Pick(product))
                    {
                        pickCount += 1;
                    }
                    else
                    {
                        break;
                    }
                }
                else
                {
                    break;
                }
            }
            
            if (robot.GetY() == 3 && robot.CanMove(Direction.Down))
            {
                MoveNext();
                robot.Turn(Direction.Left);
            }
        }
        if (CanTruckAway(pickCount))
        {
            if (store.IsTruckHere())
            {
                store.SendTruckAway();
            }
        }
        CallDelivery();
        if (robot.GetY() == 3)
        {
            MoveNext();
        }
    }
    private bool CanTruckAway(int pickCount)
    {
        if (robot.GetLoad() == robot.GetCapacity())
            return false; // en: If this robot is full, there is stock for the next robot to pick up.
            // ko: 내가 꽉 찾다는 뜻은 다음 로봇이 가져갈 게 있다.
            
        if (pickCount < 4)
            return true;
            
        return false;
    }
    #endregion

    #region CallDelivery
    private readonly Dictionary<Product, int> _deliveryInfo = new Dictionary<Product, int>
    {
        // en: premium
        // ko: 프리미엄 상품
        [Product.Truffle] = 1,
        [Product.Steak] = 1,
        [Product.Whisky] = 1,
        [Product.Lobster] = 1,
        [Product.Cognac] = 1,
        [Product.Caviar] = 1,

        // en: spring
        // ko: 봄
        [Product.Fertilizer] = 5,
        [Product.Eastercake] = 5,
        [Product.Tulips] = 5,

        // en: summer
        // ko: 여름
        [Product.Watermelon] = 5,
        [Product.Strawberry] = 5,
        [Product.Icecream] = 5,

        // en: autumn
        // ko: 가을
        [Product.Jam] = 5,
        [Product.Mask] = 5,
        [Product.Honey] = 5,

        // en: winter
        // ko: 겨울
        [Product.Tangerine] = 5,
        [Product.Fireworks] = 5,
        [Product.Tree] = 5,

        // en: common
        // ko: 일반 상품
        [Product.Pumpkin] = 4,
        [Product.Soda] = 4,
        [Product.Beer] = 4,
        [Product.Bread] = 5,
        [Product.Wine] = 3,
        [Product.Tomato] = 4,
        [Product.Milk] = 4,
        [Product.Cigarettes] = 4,
    };
    public void CallDelivery()
    {
        if (store.IsTruckAway() == false)
            return;
            
        
        robot.GetList().Clear();
        foreach (var (product, count) in _remainProducts)
        {
            if (product.IsInSeason())
            {
                for (var i = 0; i < count + 5; i++)
                {
                    if (robot.GetList().Count() >= store.GetTruckCapacity())
                        break;
                    robot.GetList().Add(product);
                }
            }
        }
        foreach (var (product, count) in _deliveryInfo)
        {
            if (product.IsInSeason())
            {
                var alreadyStored = _remainProducts.GetValueOrDefault(product, 0);
                for (var i = 0; i < Math.Max(0, count - alreadyStored); i++)
                {
                    if (robot.GetList().Count() >= store.GetTruckCapacity())
                        break;
                    robot.GetList().Add(product);
                }
            }
        }
        if (store.CallDelivery(robot.GetList()))
        {
            //Console.Error.WriteLine("CallDelivery");
            //Console.Error.WriteLine("");
            //foreach (var (product, count) in robot.GetList().GroupBy(p => p).Select(g => (g.Key, g.Count())))
            //{
            //    Console.Error.WriteLine($"{product} ---------- {count}");
            //}
            //Console.Error.WriteLine("");
            //Console.Error.WriteLine("");
        }
    }
    #endregion
    
    #region Move
    private void MoveNext()
    {
        Direction direction = _move[_moveIndex] switch
        {
            'U' => Direction.Up,
            'D' => Direction.Down,
            'L' => Direction.Left,
            'R' => Direction.Right,
            _ => throw new InvalidOperationException(),
        };

        while (!robot.CanMove(direction) || !robot.Move(direction))
        {
        }
        _moveIndex = (_moveIndex + 1) % _move.Length;
    }
    
    #endregion
}