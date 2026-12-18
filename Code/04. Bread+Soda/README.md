# Bread and Soda!

[한국어](README.ko.md)

![Game.CodeMarket](image.png)

I made a costly mistake here.   
I misjudged what I needed to buy.

One of the first things I struggled with was the difference between unlocking a product and buying a fixture from the shop.   
The bread upgrade is enough to sell bread.   
The bread display is optional.   
I thought it was required and bought it.   
That left me short on cash for the soda upgrade, so I bought it late.

Customer satisfaction dropped, and that lowered my income.   
The drop in income made it harder to catch up.

The current code takes bread from the display and requests soda deliveries as orders come in.

## Current Level of Automation

The store is fully automated.   
The robot's behavior is starting to look sensible.

```
while (true)
{
    Take an order.
    If there is no order:
        Check the delivery area for items to pick up.
        (Skip the trip if the truck has not arrived.)
        If items are available, put them on the shelves.
        Otherwise, request enough to replenish the shelves.
    If there is an order:
        while (there are still items to fill)
        {
            Put anything already in hand into the basket.
            Take items from the shelves and put them in the basket.
            Check for items at the delivery area.
            If none are available, request the missing quantities.
            Otherwise, fill the basket and put the rest on the shelves.
        }
}
```

## What I Bought Next

Alcohol unlocks at the next level.   
The game restricts alcohol sales by time of day and customer age.   
I bought the upgrades that expose the time and let the robot check a customer's age.

![계산대,시계](image-1.png)

- **Register** lets the robot recognize the checkout area. Use `robot.isAtRegister()` and `robot.isAtBag()` to check whether it's behind the register or the bag. Use `robot.getCustomer()` to get the customer and check whether they're an adult, then use `robot.takeOrder()` to take the order.
- **Clock** exposes the time and date through `store.getHour()`, `store.getMinute()`, and `store.getDay()`, so the robot can stop selling alcohol at night.

## Upgrades That Can Wait

![코드 업그레이드 현황](image-2.png)

`ArrayList`, `class`, `extends` (inheritance), and `import` (references to other files)   
I can probably get by without these for now.   
They might come in handy once I have more robots.

[(Prev) 03. Tomato+Pumpkin (auto)](../03.%20Tomato+Pumpkin%20%28auto%29/README.md)   
[(Next) 05. Adult](../05.%20Adult/README.md)
