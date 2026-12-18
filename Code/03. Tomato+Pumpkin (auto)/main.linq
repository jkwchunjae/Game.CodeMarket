<Query Kind="Program">
  <Namespace>System.Threading.Tasks</Namespace>
</Query>

#load "../basecode"

void Main()
{
    // en: Take an order.
    // ko: 주문을 받는다.
    //    en: Delivery
    //    ko: 배송
    //    en: If there is an order
    //    ko: 주문이 있으면
    //      en: Put the items already in hand into the bag first.
    //      ko: 내 손에 있는 것을 먼저 넣어준다.
    //      en: Take items from the shelves and give them to the customer.
    //      ko: 선반에서 꺼내서 준다.
    //    en: If there is no order
    //    ko: 주문이 없으면
    //       en: Restock the shelves.
    //       ko: 선반을 채워넣는다.
    //       en: Request a delivery.
    //       ko: 배송 요청을 한다.

    // en: Delivery
    // ko: 배송
    // en: Free space on the shelf
    // ko: 선반에 남는 자리

    while (true)
    {
        // en: Take an order.
        // ko: 주문을 받는다.
        var order = TakeOrder();
        // en: If there is an order
        // ko: 주문이 있으면
        if (order != null)
        {
            // en: Keep working until there are no items left to fill.
            // ko: 남는 것이 있을 때 까지 계속 뭔가 한다.
            while (GetOrderRemaining(order) > 0)
            {
                if (HasSomeItemOrder(order))
                {
                    // en: Put the items already in hand into the bag first.
                    // ko: 일단 손에 있는 것을 먼저 넣어준다.
                    PutInBagWithOrder(order);
                }

                // en: Pick up items from the shelves.
                // ko: 선반에서 가져온다.
                GetFromShelfWithOrder(order);
                if (robot.GetCarried().Count() > 0)
                {
                    // en: Put the items in hand into the basket.
                    // ko: 손에 있는 것을 장바구니에 담는다.
                    PutInBagWithOrder(order);
                }
                if (robot.GetCarried().Count() > 0)
                {
                    // en: Put the items in hand on the shelf.
                    // ko: 손에 있는 것을 선반에 넣는다.
                    PutItemToShelfAll();
                }
                // en: Go to the delivery area and check once for items.
                // ko: 배송지에 가서 한 번만 확인해본다.
                if (PickItemFromDelivery() == 0)
                {
                    CallDeliveryNotEnoughFromShelf();
                }
            }
            order.RemoveRemaining();
        }
        else
        {
            
            // en: Go to the delivery area and check once for items.
            // ko: 배송지에 가서 한 번만 확인해본다.
            if (PickItemFromDelivery() == 0)
            {
                CallDeliveryNotEnoughFromShelf();
            }
        }
    }
}


void CallDeliveryNotEnoughFromShelf()
{
    // en: Put everything on the shelves first, then decide what to do.
    // ko: 일단 다 선반에 넣고 생각하자.
    PutItemToShelfAll();
    // en: The robot may still be carrying items.
    // ko: 아직 손에 있는게 있을 수 있다.
    var beforeCarried = robot.GetCarried().Count();
    robot.GetList().Clear();
    // en: Try to pick up the full quantity. If four are needed and fewer can be picked up, the difference is the shortage.
    // ko: 다 꺼내본다. 4개 꺼내야 하는데 덜 꺼내지면 그 만큼 부족하다는 것이다.
    CountingNotEnoughFromShelf(Product.Tomato, beforeCarried);
    if (robot.GetList().Count() < 3)
    {
        CountingNotEnoughFromShelf(Product.Pumpkin, beforeCarried);
    }
    CallDelivery();
    robot.GetList().Clear();
}

void CountingNotEnoughFromShelf(Product product, int beforeCarried)
{
    GotoShelf(product);
    for (var i = beforeCarried; i < 4; i++)
    {
        if (robot.Pick(product) == false)
        {
            if (robot.GetCapacity() == robot.GetCarried().Count())
            {
                // en: The robot cannot pick up any more items.
                // ko: 로봇이 더 이상 못 집는 경우.
                // en: Skip ordering this product for now.
                // ko: 이 제품은 일단 주문하지 말자.
                // en: Put the items back and stop.
                // ko: 다시 돌려놓고 끝낸다.
                PutItemToShelfWithProduct(product);
                return;
            }
            else
            {
                // en: The shelf has too few items.
                // ko: 선반에 물건이 부족한 경우.
                // en: Does i = 0 mean the shelf was empty?
                // ko: i = 0 이라는 뜻은 선반에 아무것도 없었다는 뜻?
                for (var j = i + 1; j < 4; j++)
                {
                    if (robot.GetList().Count() < 3)
                    {
                        robot.GetList().Add(product);
                    }
                    if (robot.GetList().Count() >= 3)
                    {
                        PutItemToShelfWithProduct(product);
                        return;
                    }
                }
            }
        }
    }
    PutItemToShelfWithProduct(product);
}

/// <summary>
/// en: Put the items the robot is carrying on the shelves.<br/>
/// ko: 내가 가지고 있는 것을 선반에 넣는다.
/// </summary>
void PutItemToShelfAll()
{
    PutItemToShelfWithProduct(Product.Tomato);
    PutItemToShelfWithProduct(Product.Pumpkin);
}

void PutItemToShelfWithProduct(Product product)
{
    GotoShelf(product);
    foreach(var item in robot.GetCarried())
    {
        if (item == product)
        {
            robot.PutOnShelf(product);
        }
    }
}

int PickItemFromDelivery()
{
    var tomato = PickItemFromDeliveryWithProduct(Product.Tomato);
    var pumpkin = PickItemFromDeliveryWithProduct(Product.Pumpkin);
    return tomato + pumpkin;
}
int PickItemFromDeliveryWithProduct(Product product)
{
    GotoDelivery();
    int pickCount = 0;
    for (var i = 0; i < 3; i++)
    {
        if (robot.Pick(product))
        {
            pickCount += 1;
        }
        else
        {
            if (i == 0)
            {
                // en: The delivery truck has not arrived yet.
                // ko: 아직 배송차량이 안 왔다.
                return pickCount;
            }
            // en: The robot is at carrying capacity.
            // ko: 내 손이 꽉차서 더 못 가져오는 경우
            else if (robot.GetCapacity() == robot.GetCarried().Count())
            {
                return pickCount;
            }
            // en: There is nothing else to pick up.
            // ko: 더 이상 받아올게 없다.
            else
            {
            }
        }
    }
    return pickCount;
}

/// <summary>
/// en: Order a delivery of products.<br/>
/// ko: 상품을 배송한다.
/// </summary>
bool CallDelivery()
{
    if (store.CallDelivery(robot.GetList()))
    {
        return true;
    }
    else
    {
        return false;
    }
}

int GetOrderRemaining(Order order)
{
    var tomato = order.GetRemaining(Product.Tomato);
    var pumpkin = order.GetRemaining(Product.Pumpkin);
    return tomato + pumpkin;
}

void GetFromShelfWithOrder(Order order)
{
    GetFromShelfWithProduct(order, Product.Tomato);
    GetFromShelfWithProduct(order, Product.Pumpkin);
}

/// <summary>
/// en: Check whether at least part of the ordered quantity can be picked up from the shelf.<br/>
/// ko: 선반에서 주문한 수량의 일부라도 가져올 수 있는지 본다.
/// </summary>
void GetFromShelfWithProduct(Order order, Product product)
{
    if (order.GetRemaining(product) > 0)
    {
        var result = GetFromShelfWithCount(product, order.GetRemaining(product));
        // en: The robot is at carrying capacity.
        // ko: 손이 가득 찼다.
        if (result == 1)
        {
            // en: The robot has picked up as much as it can carry.
            // ko: 일단 들 수 있는 만큼 들었다.
            return;
        }
        // en: The shelf is empty.
        // ko: 선반이 비었다.
        else if (result == 2)
        {
            // en: Skip this shelf.
            // ko: 그냥 지나간다.
            return;
        }
    }
}

/// <summary>
/// en: Check the stock remaining on the shelf. Return false if the required quantity could not be picked up.<br/>
/// ko: 선반에 남은 수량 확인. 필요한 만큼 못 얻었으면 false
/// </summary>
int GetFromShelfWithCount(Product product, int count)
{
    GotoShelf(product);
    for (var i = 0; i < count; i++)
    {
        if (robot.Pick(product) == false)
        {
            if (robot.GetCapacity() == robot.GetCarried().Count())
            {
                // en: The robot cannot carry any more.
                // ko: 로봇이 더 이상 들 수 없다.
                return 1;
            }
            else
            {
                // en: The shelf is empty.
                // ko: 선반이 비었다.
                return 2;
            }
        }
    }
    // en: The required quantity was picked up!
    // ko: 원하는 만큼 얻었다!
    return 0;
}

/// <summary>
/// en: Check whether the robot is carrying any items from the order.<br/>
/// ko: 주문내역 중 로봇이 가지고 있는게 있는지 본다.
/// </summary>
bool HasSomeItemOrder(Order order)
{
    if (HasSomeItemWithProduct(order, Product.Tomato))
    {
        return true;
    }
    if (HasSomeItemWithProduct(order, Product.Pumpkin))
    {
        return true;
    }
    return false;
}

/// <summary>
/// en: Check whether the robot is carrying any items from the order.<br/>
/// ko: 주문내역 중 로봇이 가지고 있는게 있는지 본다.
/// </summary>
bool HasSomeItemWithProduct(Order order, Product product)
{
    var myCount = 0;
    foreach (var item in robot.GetCarried())
    {
        if (item == product)
        {
            myCount += 1;
        }
    }

    if (order.GetRemaining(product) > 0)
    {
        if (myCount > 0)
        {
            return true;
        }
    }
    // en: Return false if the order does not include product.
    // ko: product를 주문하지 않았으면 false이다.
    return false;
}

/// <summary>
/// en: Check whether the robot is carrying all items in the order.<br/>
/// ko: 주문 내역을 로봇이 전부 가지고 있는지 본다.
/// </summary>
bool HasItemWithOrder(Order order)
{
    if (HasItemProduct(order, Product.Tomato))
    {
        if (HasItemProduct(order, Product.Pumpkin))
        {
            return true;
        }
    }
    return false;
}

/// <summary>
/// en: Check whether the robot is carrying all items in the order.<br/>
/// ko: 주문 내역을 로봇이 전부 가지고 있는지 본다.
/// </summary>
bool HasItemProduct(Order order, Product product)
{
    var myCount = 0;
    foreach (var item in robot.GetCarried())
    {
        if (item == product)
        {
            myCount += 1;
        }
    }

    return myCount >= order.GetRemaining(product);
}

Order TakeOrder()
{
    GotoRegister();
    var order = robot.TakeOrder();
    return order;
}

void PutInBagWithOrder(Order order)
{
    GotoBag();
    PutInBagWithProduct(order, Product.Tomato);
    PutInBagWithProduct(order, Product.Pumpkin);
}

bool PutInBagWithProduct(Order order, Product product)
{
    while (order.GetRemaining(product) > 0)
    {
        if (robot.PutInBag(product) == false)
        {
            return false;
        }
    }
    return true;
}

bool PickGoal(Product product, int goal)
{
    while (true)
    {
        var hasProduct = 0;
        foreach (var carriedItem in robot.GetCarried())
        {
            if (carriedItem == product)
            {
                hasProduct += 1;
            }
        }
        if (hasProduct == goal)
        {
            return true;
        }
        else
        {
            if (robot.Pick(product) == false)
            {
                return false;
            }
        }
    }
}

void GotoDelivery()
{
    Goto(3, 3);
    robot.Turn(Direction.Up);
}

void GotoRegister()
{
    Goto(2, 2);
    robot.Turn(Direction.Down);
}

void GotoBag()
{
    Goto(3, 2);
    robot.Turn(Direction.Down);
}

void GotoShelf(Product product)
{
    if (product == Product.Tomato)
    {
        GotoTomatoShelf();
    }
    else if (product == Product.Pumpkin)
    {
        GotoPumpkinShelf();
    }
}

void GotoTomatoShelf()
{
    Goto(1, 3);
    robot.Turn(Direction.Left);
}

void GotoPumpkinShelf()
{
    Goto(1, 2);
    robot.Turn(Direction.Left);
}

void Goto(int x, int y)
{
    while (robot.GetX() < x)
    {
        robot.Move(Direction.Right);
    }
    while (robot.GetX() > x)
    {
        robot.Move(Direction.Left);
    }
    while (robot.GetY() < y)
    {
        robot.Move(Direction.Up);
    }
    while (robot.GetY() > y)
    {
        robot.Move(Direction.Down);
    }
}