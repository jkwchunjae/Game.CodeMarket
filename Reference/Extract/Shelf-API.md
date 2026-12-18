# Shelf API (5 functions)

[한국어](Shelf-API.ko.md)

An object representing the display, table, shelf, or refrigerator directly in front of the robot. The signatures and behavior were verified against `ShelfCommands` and `ShelfApi`. The Korean descriptions draw on the existing translation table.

Use `robot.getShelf()` to obtain it. The method returns `null` if there is no product display in front of the robot. Use `robot.pick(product)` and `robot.putOnShelf(product)` to pick up or place products.

| Command | Return type | Kind | Description |
|---|---|---|---|
| `getProduct()` | `Product` | Query | The product this display holds. The display accepts only this product. |
| `getCount()` | `int` | Query | The current number of items on the display. The method raises an error unless the robot is in front of it. To check stock remotely, use `store.getStock(x, y)` from the Search upgrade. |
| `getCapacity()` | `int` | Query | The number of items the display holds when full. |
| `isFull()` | `boolean` | Query | Whether the display is full. Use this only when the robot is in front of it. |
| `isEmpty()` | `boolean` | Query | Whether the display is empty. Use this only when the robot is in front of it. |

## Usage requirements

For `getCount()`, `isFull()`, and `isEmpty()`, the robot must face the display from a pickup tile. Calling one of these methods on a saved object from another location raises an error. `getProduct()` and `getCapacity()` work from any location.

Use `store.getStock(x, y)` from the Search upgrade to check a distant display. `getCapacity()` reports how many items the display can hold.

## C# signatures

```csharp
Product GetProduct();
int GetCount();
int GetCapacity();
bool IsFull();
bool IsEmpty();
```

```csharp
Shelf shelf = robot.GetShelf();
if (shelf != null && robot.IsAtPickup() && !shelf.IsEmpty())
{
    robot.Pick(shelf.GetProduct());
}
```
