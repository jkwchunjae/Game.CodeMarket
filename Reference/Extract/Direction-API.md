# Direction API (0 functions, 4 constants)

[한국어](Direction-API.ko.md)

An enum representing directions on the store grid. The direction mapping was verified against `GameScripting.Directions` and `ToVector`. Directions stay relative to the store when the camera rotates.

| Java constant | C# constant | Coordinate change | Meaning |
|---|---|---|---|
| `Direction.UP` | `Direction.Up` | x unchanged, y + 1 | From the entrance toward the back wall |
| `Direction.DOWN` | `Direction.Down` | x unchanged, y - 1 | Toward the entrance |
| `Direction.LEFT` | `Direction.Left` | x - 1, y unchanged | Left relative to the store |
| `Direction.RIGHT` | `Direction.Right` | x + 1, y unchanged | Right relative to the store |

## Where to use directions

Pass a direction to `robot.move(direction)`, `robot.turn(direction)`, `robot.canMove(direction)`, or `robot.look(direction)`. Use `robot.getFacing()` to get the current direction, `store.getGarageSide()` for the direction toward the garage door, and `store.getPickupDirections(x, y, product)` for the directions from which the robot can pick up a product.

`store.getRegisterSide(x, y)` returns `null` when there is no register. In C#, receive the result as `Direction?` and check it before use.

```csharp
Direction? side = store.GetRegisterSide(x, y);
if (side != null)
{
    robot.Turn(side.Value);
}
```
