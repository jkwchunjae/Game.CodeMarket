# Robot API (25 functions)

[한국어](Robot-API.ko.md)

The signatures come from the game DLL's scripting registrations. The Korean descriptions draw on the existing translation table.

| Command | Return type | Kind | Description |
|---|---|---|---|
| `move(Direction direction)` | `boolean` | Action | Moves one tile in the given direction. Returns `false` if the path is blocked. |
| `turn(Direction direction)` | `void` | Action | Turns in place to face the given direction. |
| `getX()` | `int` | Query | The x coordinate of the robot's tile. |
| `getY()` | `int` | Query | The y coordinate of the robot's tile. |
| `getFacing()` | `Direction` | Query | The direction the robot is facing. |
| `getNumber()` | `int` | Query | The number of the robot running this code. The first robot is 1 and the second is 2. |
| `canMove(Direction direction)` | `boolean` | Query | Whether the robot can move in that direction. The tile must exist and be free of objects, customers, and other robots. |
| `look(Direction direction)` | `Entity` | Query | The entity on the adjacent tile in the given direction, or `null` if the tile is empty. |
| `isFacing(Entity entity)` | `boolean` | Query | Whether the given entity is on the tile immediately ahead of the robot. |
| `pick(Product product)` | `boolean` | Action | Picks up one item from the display in front of the robot or from the truck at the garage door. Returns `false` if the item is unavailable or the robot's hands are full. |
| `getLoad()` | `int` | Query | The number of items currently carried. |
| `getCapacity()` | `int` | Query | The number of items the robot can carry at once. Increase it through the Upgrades menu. |
| `has(Product product)` | `boolean` | Query | Whether the robot is carrying this product. |
| `getCarried()` | `List<Product>` | Query | A list of items currently carried, one entry per item, in pickup order. Returns an empty list if the robot is carrying nothing. Changes to this copy do not affect the items the robot is carrying. |
| `getList()` | `List<Product>` | Query | The robot's own editable list. It persists between runs and is saved with the game. View it in the robot panel and edit it using the list button. |
| `isAtPickup()` | `boolean` | Query | Whether the robot faces a display from a valid pickup tile. The robot can pick up or place items only from those tiles. For tables, use an adjacent tile. For shelves and refrigerators, use a tile along the front. |
| `getShelf()` | `Shelf` | Query | The display immediately in front of the robot (a table, shelf, or refrigerator). Returns `null` when there is no product display there. |
| `putOnShelf(Product product)` | `boolean` | Action | Places a carried item on the display in front of the robot. Returns `false` if the robot is not carrying that product or the display is full. If the display is missing or intended for another product, an error stops the program. |
| `isAtTruck()` | `boolean` | Query | Whether a truck with open doors is in the garage and the robot stands in front of and faces the garage door. Use `robot.pick` to unload an item from this position. |
| `getDelivery()` | `List<Product>` | Query | A list of items remaining in the truck, with one entry per item. Returns an empty list if the robot is out of position. Check with `robot.isAtTruck()`. |
| `isAtRegister()` | `boolean` | Query | Whether the robot stands behind the register facing its screen, where it can take orders. |
| `getCustomer()` | `Customer` | Query | The customer waiting at the register screen where the robot stands. Returns `null` if the robot is out of position or no customer is there. Use `isAdult()` to check the customer's age group. |
| `takeOrder()` | `Order` | Action | Takes the order of the customer at this register. Returns `null` if the robot is not at the screen or no customer is there. |
| `isAtBag()` | `boolean` | Query | Whether the robot stands behind the register facing the bag, where it can bag items. |
| `putInBag(Product product)` | `boolean` | Action | Places a carried item in the customer's bag. Returns `false` if the robot is out of position, is not carrying the product, or the customer does not need it. |
