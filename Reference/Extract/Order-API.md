# Order API (7 functions)

[한국어](Order-API.ko.md)

The signatures come from the game DLL's scripting registrations. The Korean descriptions draw on the existing translation table.

| Command | Return type | Kind | Description |
|---|---|---|---|
| `getProducts()` | `List<Product>` | Query | Returns the distinct products in the order, in the order the customer requested them. |
| `getCount(Product product)` | `int` | Query | The quantity requested for the product. Returns 0 if the product is absent from the order. |
| `getRemaining(Product product)` | `int` | Query | The quantity of the given product still to be bagged. |
| `getTotal()` | `int` | Query | The total quantity of products in the order. |
| `isDone()` | `boolean` | Query | Whether all items have been bagged. The customer pays and leaves when the bag is complete. |
| `remove(Product product)` | `boolean` | Action | Removes all unbagged units of this product from the order. Already bagged items remain in the order and are paid for. Use `removeRemaining()` to remove every remaining product. Returns `false` if there is nothing to remove. When no items remain to be bagged, the customer pays for the bagged items and leaves, or leaves empty-handed if the bag is empty. |
| `removeRemaining()` | `boolean` | Action | Removes all unbagged items from the order. Already bagged items remain in the order and are paid for. Returns `false` if there is nothing to remove. The customer pays for the bagged items and leaves, or leaves empty-handed if the bag is empty. |
