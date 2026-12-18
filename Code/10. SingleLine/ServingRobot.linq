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

class ServingRobotInit
{
    public int[] MyShelfGroups { get; set; }
}

class ServingRobot : RobotBase
{
    private readonly int[] _myShelfGroups;
    private readonly HashSet<Product> _myProducts;

    // en: Number of items the robot needs to pick from shelves to fill the order
    // ko: 주문 중에서 내가 선반에 가서 담아야 하는 상품 수
    //private readonly Dictionary<Product, int> _remainProducts = new Dictionary<Product, int>();
    
    public ServingRobot(ServingRobotInit init, IStoreMap map, IPathManager pathManager)
        : base(map, pathManager)
    {
        _myShelfGroups = init.MyShelfGroups;
        _myProducts = init.MyShelfGroups
            .SelectMany(index => map.GetShelfGroup(index).TargetProducts)
            .ToHashSet();

        Console.Error.WriteLine($"MyProduct: {string.Join(", ", _myProducts)}");
    }
    /// <summary>
    /// en: MainLoop<br/>
    /// ko: 메인 루프
    /// </summary>
    public void Run()
    {
        // en: Visit every register. Bag any items already in hand immediately.
        // ko: 계산대를 모두 돈다. (내가 들고 있던게 있으면 바로 담는다.)
        // en: Merge all the lists.
        // ko: 목록을 다 합친다.
        // en: Visit the shelves in reverse order and pick up all the required items.
        // ko: 선반에 가서 다 담는다. (역순으로 돈다.)
        // en: Put the items in the bag and send the customer on their way.
        // ko: 가방에 담아서 보낸다.
        while (true)
        {
            // en: Visit every register.
            // ko: 계산대를 모두 돈다.
            var totalOrderProducts = TakeAllOrders();

            if (totalOrderProducts.Any())
            {
                // en: Visit the shelves in reverse order and pick up all the required items.
                // ko: 선반에 가서 다 담는다. (역순으로 간다)
                foreach (var groupIndex in _myShelfGroups)
                {
                    PickFromShelf(groupIndex, totalOrderProducts);
                }

                // en: 3. Put the items in the bag and send the customer on their way.
                // ko: 3. 가방에 담아서 보낸다.
                //foreach (var registerCell in _map.Registers)
                //{
                //    MoveAndPutInBag(registerCell);
                //}
            }
        }
    }
    
    #region 계산대에서 주문을 받는다.
    Dictionary<Product, int> TakeAllOrders()
    {
        var totalOrderProducts = new Dictionary<Product, int>();
        foreach (var register in _map.Registers)
        {
            var currentOrderProducts = MoveAndTakeOrder(register);
            foreach (var (product, count) in currentOrderProducts)
            {
                totalOrderProducts[product] = totalOrderProducts.TryGetValue(product, out var totalCount) ? totalCount + count : count;
            }
        }
        var newOrders = AddMoreProduct(totalOrderProducts);
        return newOrders;
    }
    /// <summary>
    /// en: Takes a customer order, bags items already in hand, and returns the unfilled part of the order.<br/>
    /// ko: 고객의 주문을 받는다. 내 손에 있는 건 먼저 지급한다. 지급하고도 남은것을 반환한다.
    /// </summary>
    Dictionary<Product, int> MoveAndTakeOrder(MyCell registerCell)
    {
        var orderProducts = new Dictionary<Product, int>();
        GotoCasher(registerCell);
        var order = TakeOrder();
        while (order == null)
        {
            // en: Keep waiting for a customer until an order is taken.
            // ko: 주문받기 성공할 때 까지 계속 고객을 기다린다.
            order = TakeOrder();
        }
        if (order != null)
        {
            GotoFrontOfBag(registerCell);
            PutInBag(order);
            foreach (var item in order.GetProducts())
            {
                if (_myProducts.Contains(item))
                {
                    var remainCount = order.GetRemaining(item);
                    if (remainCount > 0)
                    {
                        orderProducts[item] = remainCount + (orderProducts.TryGetValue(item, out var count) ? count : 0);
                    }
                }
            }
        }
        return orderProducts;
    }
    /// <summary>
    /// en: Try carrying more than the order requires. Take five of each from the first row and three of each from the second.<br/>
    /// ko: 주문 받은 것 보다 더 들고 있어보자. 첫 줄 5개씩, 두번째 줄 3개씩
    /// </summary>
    Dictionary<Product, int> AddMoreProduct(Dictionary<Product, int> totalOrders)
    {
        Dictionary<Product, int> newProducts = new Dictionary<Product, int>(totalOrders);
        
        foreach (var shelfGroupIndex in _myShelfGroups)
        {
            var shelfGroup = _map.GetShelfGroup(shelfGroupIndex);

            foreach (var shelf in shelfGroup.MostBottomShelfs())
            {
                if (shelf.Product.IsElite() || shelf.Product.IsPremium())
                {
                    // en: nothing
                    // ko: 아무 동작도 하지 않음
                }
                else if (shelf.Product.GetSeason() == null)
                {
                    newProducts[shelf.Product] = newProducts.TryGetValue(shelf.Product, out var count) ? (count > 5 ? count : 5) : 5;
                }
                else if (shelf.Product.IsInSeason())
                {
                    newProducts[shelf.Product] = newProducts.TryGetValue(shelf.Product, out var count) ? count + 3 : 3;
                }
            }
            foreach (var shelf in shelfGroup.SecondBottomShelfs())
            {
                if (shelf.Product.IsElite() || shelf.Product.IsPremium())
                {
                    // en: nothing
                    // ko: 아무 동작도 하지 않음
                }
                else if (shelf.Product.GetSeason() == null)
                {
                    newProducts[shelf.Product] = newProducts.TryGetValue(shelf.Product, out var count) ? (count > 3 ? count : 3) : 3;
                }
                else if (shelf.Product.IsInSeason())
                {
                    newProducts[shelf.Product] = newProducts.TryGetValue(shelf.Product, out var count) ? count + 3 : 3;
                }
            }
        }
        
        if (store.GetSeason() == Season.Winter)
        {
            newProducts[Product.Tree] = 6;
        }

        return newProducts;
    }
    #endregion
    
    #region 선반에 가서 담는다. PickFromShelf
    void PickFromShelf(int shelfGroupIndex, Dictionary<Product, int> totalOrderProducts)
    {
        var shelfGroup = _map.GetShelfGroup(shelfGroupIndex);
        foreach (var cell in shelfGroup.TraverseForServing())
        {
            Goto(cell);
            if (this.IsFull)
                return;

            foreach (var shelf in shelfGroup.FindShelf(cell))
            {
                GotoShelf(shelf);

                if (totalOrderProducts.TryGetValue(shelf.Product, out var remainCount))
                {
                    if (HasEnoughProducts(shelf.Product, remainCount))
                        continue;
                    if (shelf.IsEmpty)
                        continue;

                    this.Turn(shelf.PickDirection);
                    while (true)
                    {
                        if (this.IsFull)
                            break;
                        if (HasEnoughProducts(shelf.Product, remainCount))
                            break;
                        if (shelf.IsEmpty)
                            break;
                        if (robot.Pick(shelf.Product) == false)
                        {
                            Console.Error.WriteLine($"product: {shelf.Product}, cell: {shelf.Pickup[0].Position.ToStr()}, shelf: {shelf.Positions[0].ToStr()}");
                            break;
                        }
                    }
                }
            }
        }
    }
    
    /// <summary>
    /// en: Is the robot carrying the requested count?<br/>
    /// ko: 로봇이 count만큼 들고 있는가?
    /// </summary>
    bool HasEnoughProducts(Product product, int count)
    {
        return robot.GetCarried().Count(x => x == product) >= count;
    }

    #endregion

    #region PutInBag: 봉투에 주문한 상품을 담는다.
    /// <summary>
    /// en: Puts the ordered products in the bag.<br/>
    /// ko: 봉투에 주문한 상품을 담는다.
    /// </summary>
    void MoveAndPutInBag(MyCell registerCell)
    {
        // en: Move to the register.
        // ko: 계산대로 이동
        GotoCasher(registerCell);
        // en: Check the order again.
        // ko: 주문을 한 번더 확인
        var order = TakeOrder();
        if (order != null)
        {
            // en: Move in front of the shopping bag.
            // ko: 장바구니 앞으로 이동
            GotoFrontOfBag(registerCell);
            
            // en: Bag the items.
            // ko: 물건을 담는다.
            PutInBag(order);
        }
    }
    
    Dictionary<Product, int> PutInBag(Order order)
    {
        var putItems = new Dictionary<Product, int>();
        foreach (var item in order.GetProducts())
        {
            while (order.GetRemaining(item) > 0 && robot.Has(item))
            {
                robot.PutInBag(item);
                putItems[item] = putItems.TryGetValue(item, out var count) ? count + 1 : 1;
            }
        }
        return putItems;
    }
    #endregion

    #region TakeOrder
    private Order? TakeOrder()
    {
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
    /// en: Some products can only be ordered during a particular season. Remove out-of-season products from the order.<br/>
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
    
    #region Goto
    void GotoCasher(MyCell registerCell)
    {
        Goto(new MyCell(registerCell.X, registerCell.Y + 1));
        robot.Turn(Direction.Down);
    }
    void GotoFrontOfBag(MyCell registerCell)
    {
        Goto(new MyCell(registerCell.X + 1, registerCell.Y + 1));
        robot.Turn(Direction.Down);
    }
    #endregion
}
