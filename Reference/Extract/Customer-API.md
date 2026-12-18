# Customer API (2 functions)

[한국어](Customer-API.ko.md)

An object representing a customer at a register. The signatures and behavior were verified against `CustomerCommands` and `CustomerApi`. The Korean descriptions draw on the existing translation table.

`robot.getCustomer()` returns the customer at the register screen where the robot takes orders. It returns `null` if the robot is out of position or no customer is there. `store.getWaitingCustomer()` returns the customer who will leave soonest among customers whose orders have yet to be taken, regardless of the robot's location. It returns `null` if no such customer exists.

| Command | Return type | Kind | Description |
|---|---|---|---|
| `isAdult()` | `boolean` | Query | Whether the customer is an adult. Use `order.remove` to remove age-restricted products such as alcohol and cigarettes from a child's order (`product.isAdultsOnly()`). Bagging age-restricted products for a child incurs a $150 fine per item. |
| `getPatience()` | `int` | Query | Seconds the customer will remain at the register while waiting for the robot to take their order (`robot.takeOrder()`). Once the order is taken, the countdown stops and the customer continues to wait. Too little time may remain for the robot to reach the register. |

## Usage requirements

To take an order and stop the countdown, the robot must stand in front of and face the register screen when it calls `robot.takeOrder()`.

When `isAdult()` returns `false`, remove any unbagged products for which `product.isAdultsOnly()` returns `true` using `order.remove(product)`.

## C# signatures

```csharp
bool IsAdult();
int GetPatience();
```

```csharp
Customer customer = robot.GetCustomer();
if (customer != null)
{
    bool adult = customer.IsAdult();
    int seconds = customer.GetPatience();
    Order order = robot.TakeOrder();
}
```
