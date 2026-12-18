# Cell API (3 functions)

[한국어](Cell-API.ko.md)

A coordinate object representing one tile in the store. The signatures and behavior were verified against `CellCommands` and `CellApi`. The Korean descriptions draw on the existing translation table.

Use `store.getCashierCell(x, y)`, `store.getPackerCell(x, y)`, `store.find(entity)`, or `store.findAll(entity)` to obtain cells. The first three methods can return `null` when no tile matches, so check the result before using it.

| Command | Return type | Kind | Description |
|---|---|---|---|
| `getX()` | `int` | Query | The tile's x coordinate |
| `getY()` | `int` | Query | The tile's y coordinate |
| `equals(Object other)` | `boolean` | Query | Whether the two objects represent the same tile. Compare `Cell` objects with `equals`. |

## Coordinates and equality

The leftmost tile at the entrance has coordinates (0, 0). The x coordinate increases to the right, and y increases from the entrance toward the back wall. To compare tile coordinates, use `equals` in Java or `Equals` in C#. Object comparison with `==` does not establish that two tiles share coordinates.

`equals` returns `true` when the other object is a `Cell` and both coordinates match. It returns `false` for `null` or other types. The string representation is `(x, y)`.

## C# signatures

```csharp
int GetX();
int GetY();
bool Equals(object other);
```

```csharp
Cell cell = store.Find(Entity.Register);
if (cell != null)
{
    int x = cell.GetX();
    int y = cell.GetY();
}
```
