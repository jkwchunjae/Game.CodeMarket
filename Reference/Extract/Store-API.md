# Store API (28 functions)

[한국어](Store-API.ko.md)

The signatures come from the game DLL's scripting registrations. The Korean descriptions draw on the existing translation table.

| Command | Return type | Kind | Description |
|---|---|---|---|
| `getWidth()` | `int` | Query | The store width in tiles along the x axis. |
| `getHeight()` | `int` | Query | The store depth in tiles along the y axis, from the front wall to the back wall. |
| `isFree(int x, int y)` | `boolean` | Query | Whether tile `(x, y)` is within the store and empty. |
| `getEntity(int x, int y)` | `Entity` | Query | The entity on tile `(x, y)`, or `null` if the tile is empty or outside the store. In-bounds coordinates range from 0 to `getWidth() - 1` for x and 0 to `getHeight() - 1` for y. |
| `getCashierCell(int x, int y)` | `Cell` | Query | The tile behind the register screen, opposite the customer, where the robot takes orders. Supply the coordinates of the register screen or bag and face the direction returned by `store.getRegisterSide(x, y)`. Returns `null` if there is no register or an object blocks the tile behind the screen. |
| `getPackerCell(int x, int y)` | `Cell` | Query | The tile behind the bag where the robot packs items for the register at `(x, y)`. Face the direction returned by `store.getRegisterSide(x, y)`. Returns `null` if there is no register or an object blocks the tile behind the bag. |
| `getRegisterSide(int x, int y)` | `Direction` | Query | The direction to face when standing behind the register at `(x, y)`. For both the screen and the bag, face the register on the customer's side. Returns `null` if there is no register. |
| `getRegisterNumber(int x, int y)` | `int` | Query | The number of the register whose screen or bag occupies tile `(x, y)`. The panel shows a number from 1 to 4. A register receives the lowest unused number when installed and keeps that number when moved. Returns 0 if there is no register. |
| `getStock(int x, int y)` | `int` | Query | The number of items in the object at `(x, y)`. Returns 0 if there are no items or the tile is outside the store. |
| `find(Entity entity)` | `Cell` | Query | The first tile occupied by the given entity. Searches rows in y order and each row from left to right. Returns `null` if there is no match. |
| `findAll(Entity entity)` | `List<Cell>` | Query | All tiles occupied by the given entity, in the same order as `find`. Includes both tiles of two-tile displays such as the bread shelf. A register's screen is `REGISTER` and its bag is `BAG`. |
| `getPickupDirections(int x, int y, Product product)` | `List<Direction>` | Query | The directions the robot can face to pick up the product from tile `(x, y)`. Usually one direction is available. Between displays for the same product, both directions are available. Returns an empty list if the product cannot be picked up from the tile. |
| `getHour()` | `int` | Query | The in-game hour, from 0 to 23. One in-game day lasts 10 minutes in real time. |
| `getMinute()` | `int` | Query | The in-game minute, from 0 to 59. |
| `getDay()` | `int` | Query | The current in-game day, starting at 1. |
| `getSeason()` | `Season` | Query | The current season (`Season.SUMMER`, `AUTUMN`, `WINTER`, or `SPRING`). Each season lasts 10 days. Seasonal products can be ordered only in their season. |
| `getWaitingCustomer()` | `Customer` | Query | The customer who will leave soonest among customers whose orders have yet to be taken, or `null` if none are waiting. Use `customer.getPatience()` from any robot location to check whether there is time to reach the customer. |
| `getMoney()` | `int` | Query | The store's current cash balance. |
| `getBuyPrice(Product product)` | `int` | Query | The cost to order one unit. The base cost is half the selling price and can be reduced by the Purchase Discount upgrade. |
| `getTruckCapacity()` | `int` | Query | The truck's carrying capacity and the maximum number of items per delivery request. |
| `callDelivery(List<Product> goods)` | `boolean` | Action | Requests a delivery and charges for it immediately. Each list entry represents one item. Out-of-season products do not arrive and incur a $10 fine per item. Returns `false` if the truck is busy, the list is empty, or funds are insufficient. The reason appears above the robot. Exceeding the truck capacity raises an error, so split oversized orders. |
| `getRemaining(Product product)` | `int` | Query | The number of units of this product that have yet to be unloaded from the requested delivery. The count is available during travel and while the truck is in the garage. Returns 0 if all units are unloaded or there is no delivery request. This is the truck equivalent of the order's `getRemaining`. |
| `isTruckHere()` | `boolean` | Query | Whether the truck is in the garage. The doors may still be opening just after arrival. Use `robot.isAtTruck()` to check whether unloading can begin. |
| `isTruckAway()` | `boolean` | Query | Whether the truck is idle and available to call again, with no truck traveling or parked in the garage. |
| `getGarageX()` | `int` | Query | The x coordinate of the tile in front of the garage door. From this tile, face the door to unload. If one of the two tiles in front of the door is blocked, the method uses the other tile. |
| `getGarageY()` | `int` | Query | The y coordinate of the same tile in front of the garage door. |
| `getGarageSide()` | `Direction` | Query | The direction to face from the pickup tile toward the garage door. |
| `sendTruckAway()` | `boolean` | Action | Sends a partially unloaded truck away and refunds the remaining items. An empty truck leaves automatically. Returns `false` if there is no truck in the garage. |
