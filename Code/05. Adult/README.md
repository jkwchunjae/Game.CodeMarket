# Beer and Milk

[한국어](README.ko.md)

![Game.CodeMarket](image.png)

I unlocked milk first.   
I held off on buying the milk fridge.   
I requested a delivery whenever a customer ordered milk.

When building the delivery request, I check the customer's order for milk,   
then add however much milk is still needed.

```
/// <summary>Replenish low shelf stock and request any milk in the order.</summary>
void CallDeliveryNotEnoughFromShelfWithOrder(Order order)
{
    if (store.IsTruckAway())
    {
        robot.GetList().Clear();

        if (order.GetRemaining(Product.Milk) > 0)
        {
            for (var i = 0; i < order.GetRemaining(Product.Milk); i++)
            {
                robot.GetList().Add(Product.Milk);
            }
        }

        CountingNotEnoughFromShelf(Product.Tomato);
        CountingNotEnoughFromShelf(Product.Pumpkin);
        CountingNotEnoughFromShelf(Product.Bread);
        CountingNotEnoughFromShelf(Product.Soda);

        CallDelivery();
        robot.GetList().Clear();
    }
}
```

## Register and Clock Upgrades

Selling beer to kids causes trouble in the game, so I upgraded the register first.   
I added an age check immediately after taking an order.

```
// main loop
// Take an order.
var order = TakeOrder();
if (order != null) // If there is an order
{
    var customer = GetCustomer();
    RemoveAdultOnlyProduct(order, customer);
    // ...
}

/// <summary>Minors cannot buy beer or tobacco.</summary>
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
```

While writing this, I learned that the game also bans alcohol sales at night.   
That explains why I wasn't making money.   
I used nested conditions because I hadn't unlocked `and`.   
I also discovered that lambdas work.   
I used a `Func<Product, bool>` predicate in `RemoveItem`.

```
/// <summary>Alcohol sales are prohibited at night.</summary>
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
```

## Upgrade Priorities

I focused on upgrades that would bring in more money.   

![매장 업그레이드](image-1.png)

I skipped the code upgrades.   
I still can't use `class`, `List`, or `switch`.   
I'm getting by comfortably.   

![코드 업그레이드](image-2.png)

I'll buy service upgrades as I level up,   
and place decorations whenever I can to boost income.

![alt text](image-3.png)

[(Prev) 04. Bread+Soda](../04.%20Bread+Soda/README.md)   
[(Next) 06. Money, Season](../06.%20Money,%20Season/README.md)
