# Entity API (0 functions, 45 constants)

[한국어](Entity-API.ko.md)

An enum representing the **type** of object installed in the store. It has no object instances or shared base interface. The definitions were verified against the `GameScripting.Enums` registration path, `StoreObjectType`, `EntityName`, and `EntityNameAt`.

`store.getEntity(x, y)` and `robot.look(direction)` return the type of object on the corresponding tile, or `null` if the tile is empty. Pass the type you want to search for or compare to `store.find(entity)`, `store.findAll(entity)`, and `robot.isFacing(entity)`. To check stock or other details of a specific display, use the [Shelf API](Shelf-API.md) or `store.getStock(x, y)`.

## Constants

The table uses the same Java registration names as the existing API docs. The API registers 44 constants with names derived from `StoreObjectType` and adds `BAG` for the register bag.

| Constant | Meaning | Related product |
|---|---|---|
| `Entity.BREAD_SHELF` | Bread shelf | `Product.BREAD` |
| `Entity.REGISTER` | Register screen | — |
| `Entity.FRIDGE` | Soda refrigerator | `Product.SODA` |
| `Entity.PUMPKIN_TABLE` | Pumpkin crate | `Product.PUMPKIN` |
| `Entity.PLANT` | Potted plant | — |
| `Entity.BOXES` | Stack of boxes | — |
| `Entity.FLOWER` | Flower | — |
| `Entity.TOMATO_TABLE` | Tomato stand | `Product.TOMATO` |
| `Entity.BEER_FRIDGE` | Beer refrigerator | `Product.BEER` |
| `Entity.CIGARETTE_STAND` | Cigarette stand | `Product.CIGARETTES` |
| `Entity.WINE_STAND` | Wine stand | `Product.WINE` |
| `Entity.MILK_STAND` | Milk stand | `Product.MILK` |
| `Entity.TULIP_COUNTER` | Tulip counter | `Product.TULIPS` |
| `Entity.HONEY_STALL` | Honey stall | `Product.HONEY` |
| `Entity.WATERMELON_TABLE` | Watermelon table | `Product.WATERMELON` |
| `Entity.TANGERINE_TABLE` | Tangerine table | `Product.TANGERINE` |
| `Entity.STRAWBERRY_STAND` | Strawberry stand | `Product.STRAWBERRY` |
| `Entity.EASTER_TABLE` | Easter cake table | `Product.EASTERCAKE` |
| `Entity.FIREWORKS_STAND` | Fireworks stand | `Product.FIREWORKS` |
| `Entity.TREE_STAND` | Christmas tree stand | `Product.TREE` |
| `Entity.SIGN_BOARD` | Signboard | — |
| `Entity.PALM_TREE` | Palm tree | — |
| `Entity.FAN_PALM` | Fan palm | — |
| `Entity.MONSTERA` | Fern (internal type name `Monstera`) | — |
| `Entity.DRACAENA` | Dracaena | — |
| `Entity.MEAT_FRIDGE` | Refrigerated steak display | `Product.STEAK` |
| `Entity.TRUFFLE_FRIDGE` | Refrigerated truffle display | `Product.TRUFFLE` |
| `Entity.CAVIAR_FRIDGE` | Refrigerated caviar display | `Product.CAVIAR` |
| `Entity.LOBSTER_FRIDGE` | Refrigerated lobster display | `Product.LOBSTER` |
| `Entity.VENDING_MACHINE` | Chocolate vending machine | `Product.CHOCOLATE` |
| `Entity.POPCORN_MACHINE` | Popcorn machine | `Product.POPCORN` |
| `Entity.COFFEE_MACHINE` | Coffee machine | `Product.COFFEE` |
| `Entity.CHRISTMAS_TREE` | Decorative Christmas tree | — |
| `Entity.ICE_CREAM_COUNTER` | Ice cream counter | `Product.ICECREAM` |
| `Entity.JAM_TABLE` | Jam table | `Product.JAM` |
| `Entity.FERTILIZER_TABLE` | Fertilizer table | `Product.FERTILIZER` |
| `Entity.MASK_STAND` | Mask stand | `Product.MASK` |
| `Entity.WHISKY_CABINET` | Premium whisky cabinet | `Product.WHISKY` |
| `Entity.COGNAC_CABINET` | Elite cognac cabinet | `Product.COGNAC` |
| `Entity.AQUARIUM` | Aquarium | — |
| `Entity.WATER_COOLER` | Water cooler and heater | — |
| `Entity.BALLOONS` | Balloons | — |
| `Entity.FORTUNE_WHEEL` | Fortune wheel | — |
| `Entity.DAISIES` | Daisies | — |
| `Entity.BAG` | Bag on the second register tile | — |

## Registers and empty tiles

The register screen occupies an `Entity.REGISTER` tile, and the bag occupies an `Entity.BAG` tile. `store.findAll(Entity.REGISTER)` finds the screen tiles, and `store.findAll(Entity.BAG)` finds the bag tiles. Objects that span multiple tiles can return the same type at multiple coordinates.

`null` represents an empty tile or an unsuccessful lookup and is outside the `Entity` constants. A return value of 0 from `GetRegisterNumber(x, y)` is independent of the `Entity` enum. Displays of the same type share an `Entity` value. Use `Cell` to tell their locations apart.

## C# example

In C#, use names such as `Entity.Register`, `Entity.Bag`, and `Entity.TomatoTable`. `store.GetEntity(...)` returns `Entity?` so it can represent an empty tile.

```csharp
Entity? entity = store.GetEntity(robot.GetX(), robot.GetY());
List<Cell> shelves = store.FindAll(Entity.TomatoTable);
bool facingBag = robot.IsFacing(Entity.Bag);
```
