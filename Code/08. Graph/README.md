# Graph

[한국어](README.ko.md)

In [07. Refactoring 1](../07.%20Refactoring%201/README.md), I hardcoded the robots' movements.   
I could have improved the routing then, but I left it hardcoded for that pass,   
so I could focus on getting the robots working.

## Traffic Flow

![동선 설계](image-2.png)

The hatched areas are registers, shelves, or fridges.   
Robots can only move counterclockwise around each loop.   

## Implementing the Graph

```csharp
// These interfaces handle pathfinding for the store grid.
interface IGraph
{
    INode GetNode(int x, int y);
}

interface INode
{
    int X { get; }
    int Y { get; }

    /// A non-null node means the robot can move up.
    INode? Up { get; set; }
    INode? Down { get; set; }
    INode? Left { get; set; }
    INode? Right { get; set; }
    INode[] Next { get; }
}
```

I build `IGraph` from `IStoreMap`.   
The store layout follows a few rules.   
Those rules make the nodes easy to generate.

* Registers line the bottom of the store.
* Shelves and fridges are spaced two tiles apart.   
  This lets the robots move counterclockwise.
* The delivery robot follows the same counterclockwise route.

## Testing

Run [TestNode.linq](./TestNode.linq) to test the graph.

![alt text](image.png)

This was my first time testing with LINQPad.   
The `o` characters mark the cells the robots can travel through.   
Using interfaces for the main models made it easy to write tests.   
The game provides a `store` object,   
and I can substitute a test store as shown below.   
With a bit more work, I should be able to test the delivery and serving robots as well.

```csharp
store = new TestStore();
class TestStore : Store
{
    public List<Cell> FindAll(Entity entity)
    {
        return entity switch
        {
            Entity.Register => [new C(2, 0), new C(5, 0)],
            Entity.Bag => [new C(3, 0), new C(6, 0)],
            _ => [],
        };
    }
    public int GetWidth() => 12;
    public int GetHeight() => 11;
    public int GetGarageX() => 4;
    public int GetGarageY() => GetHeight() - 1;
    public bool IsFree(int x, int y) => true;
}
```

## Moving the Robots

When it came time to write the movement logic, I wasn't sure where to start.   

### Delivery Robot

I plan to keep the existing approach.   
I'll add a few basic rules.   

The vending machines are the tricky part.   
Customers can buy things from them,   
so the machines sit near the customers.   
I'm still figuring out how to route the delivery robot around them.

### Serving Robots

I want to assign each serving robot its own area.   
It would look something like `new ServingRobot(ShelfList shelfList)`.   
Each robot would bring products from its area to any register.

## Could the Robots Predict Orders?

A robot could fill an order faster if it were already carrying what the customer wanted.   
What if the robot picked up some items before the customer arrived?

[(Prev) 07. Refactoring 1](../07.%20Refactoring%201/README.md)   
[(Next) 09. ChristmasTree](../09.%20ChristmasTree/README.md)
