# Christmas Trees

[한국어](README.ko.md)

Christmas trees are a problem in winter.

Orders for them pour in,   
and winter also brings orders for expensive drinks.   
I wondered whether winter could be my best season for sales.

**I can't give up on winter.**

![alt text](image.png)

## Each Christmas Tree Takes Up One Tile

Christmas trees take up a lot of space.   
I set aside a dedicated area for them.

I filled the far-right side of the store with Christmas tree displays.   
I needed a reliable supply.

## Refactoring

The code used to model the store from the robot's point of view.   
It used a `CellProductPair` for every cell the robot passed.   
A two-tile shelf had two objects.   
I removed `CellProductPair` entirely.

### Modeling Shelves

I introduced `ShelfData`.   
Each shelf is one object.   
A two-tile shelf still gets a single object.   

```
record PickupData(Product Product, MyCell Position, Direction Direction);
record ShelfData(ProductData ProductData, MyCell[] Positions, PickupData[] Pickup)
{
    public Product Product => ProductData.Product;
    public int Size => ProductData.ShelfSize;
    public int Capacity => ProductData.ShelfCapacity;
    public int Stock => store.GetStock(Positions[0].X, Positions[0].Y);
    public int EmptyCount => ProductData.ShelfCapacity - Stock;
    public bool IsEmpty => Stock == 0;
    public bool IsFull => Stock >= ProductData.ShelfCapacity;
    public Direction PickDirection => Pickup[0].Direction;
}
```

### Shelf Groups (`ShelfGroup`)

The picture shows five shelf groups.   
Each group is an area a robot can enter and loop through.

Combining the groups with `ShelfData` lets me see how much stock remains in each group.   
That tells me how far the robot needs to go to pick up the quantity it needs.

## Daisies

![alt text](image-1.png)

Daisies offer the best value.   
I want to fill the spare space with daisies.   
To fit more of them, I aim to make the layout and routes as compact as possible.

## Rank 17!

![alt text](image-2.png)

[(Prev) 08. Graph](../08.%20Graph/README.md)   
[(Next) 10. SingleLine](../10.%20SingleLine/README.md)
