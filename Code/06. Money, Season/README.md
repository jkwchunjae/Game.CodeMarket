# Making Money

[한국어](README.ko.md)

I barely touched the code and focused on earning more.   
I cut costs and increased revenue.

I upgraded the purchase discount, the satisfaction cap, and sales.

## Discount Cards

![매장 업그레이드: 할인카드](image.png)

I bought a lot of discount cards.   
I wanted the expensive hot and cold water dispenser.   
I saved up and bought it once the discounts brought the price down.

## Decorations

![서비스 업그레이드](image-1.png)

I got the water dispenser.   
I found that palm trees offer good value.   
I tend to buy whatever looks promising without calculating every detail.

## Checking the Shelves

Checking the shelves in the same order every time meant the milk at the end rarely got restocked.   
I changed the robot to reverse the order on each pass.

```
if (traverseReverse)
{
    CountingNotEnoughFromShelf(Product.Tomato);
    CountingNotEnoughFromShelf(Product.Pumpkin);
    CountingNotEnoughFromShelf(Product.Bread);
    CountingNotEnoughFromShelf(Product.Beer);
    CountingNotEnoughFromShelf(Product.Soda);
    CountingNotEnoughFromShelf(Product.Milk);
    traverseReverse = false;
}
else
{
    CountingNotEnoughFromShelf(Product.Milk);
    CountingNotEnoughFromShelf(Product.Soda);
    CountingNotEnoughFromShelf(Product.Beer);
    CountingNotEnoughFromShelf(Product.Bread);
    CountingNotEnoughFromShelf(Product.Pumpkin);
    CountingNotEnoughFromShelf(Product.Tomato);
    traverseReverse = true;
}
```

## What If I Could Script Upgrades?

If upgrades could be scripted, I'd probably spend a lot of time crunching the numbers.   
I tried something similar in a developer training game before and enjoyed it.   
Figuring out the most efficient upgrade order took more thought than I expected.

I'd also love to buy and place fixtures through code.

[(Prev) 05. Adult](../05.%20Adult/README.md)   
[(Next) 07. Refactoring 1](../07.%20Refactoring%201/README.md)
