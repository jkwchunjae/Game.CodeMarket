# Christmas Trees

[한국어](README.ko.md)

Christmas trees are a problem in winter. Orders for them pour in, and winter also brings orders for expensive drinks. I wondered whether winter could be my best season for sales.

**I can't give up on winter.**

![alt text](image.png)

## Each Christmas Tree Takes Up One Tile

That takes up a lot of space, but I needed a reliable supply. I dedicated the far-right side of the store to Christmas tree displays.

## Refactoring

The code used to model the store from the robot's point of view, with a `CellProductPair` for every cell the robot passed. A two-tile shelf had two objects. I removed `CellProductPair` entirely.

### Modeling Shelves

I introduced `ShelfData`, with one object per shelf even when it spans two tiles.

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

The picture shows five shelf groups. Each group is an area a robot can enter and loop through.

Combining the groups with `ShelfData` lets me see how much stock remains in each group and how far the robot needs to go to pick up the quantity it needs.

## Daisies

![alt text](image-1.png)

Daisies offer the best value. I want to make the layout and routes as compact as possible, then fill the spare space with daisies.

## Rank 17!

![alt text](image-2.png)

[(Prev) 08. Graph](../08.%20Graph/README.md)   
[(Next) 10. SingleLine](../10.%20SingleLine/README.md)
