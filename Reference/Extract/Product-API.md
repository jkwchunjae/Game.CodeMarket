# Product API (11 functions, 29 product constants)

[한국어](Product-API.ko.md)

An enum representing product types. The definitions come from the registrations in `GameScripting.ProductMethods`, `ProductMethod`, and `ProductCatalog`. The Korean function descriptions draw on the existing translation table.

For example, use `Product.TOMATO.isInSeason()` in Java or `Product.Tomato.IsInSeason()` in C#. Each enum value identifies a single product type regardless of quantity or individual item.

## Query functions

| Command | Return type | Kind | Description |
|---|---|---|---|
| `isAlcohol()` | `boolean` | Query | Whether the product is alcoholic. Alcohol sales are prohibited from 22:00 to 06:00 in the game. |
| `isAdultsOnly()` | `boolean` | Query | Whether the product is restricted to adults aged 18 or older, such as alcohol or cigarettes. Use `customer.isAdult()` to check whether the customer can buy it. |
| `isPremium()` | `boolean` | Query | Whether the product is premium, such as steak or truffles. It costs more and only some customers buy it. See Premium Demand in the Upgrades menu. |
| `isVending()` | `boolean` | Query | Whether the product is sold from a vending machine, such as chocolate, popcorn, or coffee. Customers buy it directly from the machine instead of ordering at the register. The robot replenishes stock. |
| `isInfinite()` | `boolean` | Query | Whether the product has an infinite supply, such as coffee. Its machine never runs out and needs no restocking. |
| `isElite()` | `boolean` | Query | Whether the product is elite, such as caviar or lobster. Elite products are more expensive than premium products and attract fewer buyers. See Elite Demand in the Upgrades menu. |
| `getPrice()` | `int` | Query | The product's price. Customers pay the price multiplied by the revenue multiplier from revenue upgrades and decorations. The base purchase cost is half the price. |
| `getName()` | `String` | Query | The product name in the game's current language, such as “Beer” in English. |
| `getRack()` | `Entity` | Query | The entity used to display the product. |
| `getSeason()` | `Season` | Query | The season in which the product can be ordered. Returns `null` for year-round products. |
| `isInSeason()` | `boolean` | Query | Whether the product is available to order this season. This is true for year-round products and seasonal products in season. Out-of-season products do not arrive and incur a $10 fine per item. |

`getPrice()` returns the base catalog price. The amount the customer pays includes the store's revenue multiplier, while the delivery cost includes applicable purchase discounts. Use `store.getBuyPrice(product)` to check the current purchase cost.

`getSeason()` returns `null` for year-round products and uses `Season?` in C#. `isInSeason()` checks seasonal eligibility only. Coffee is automatically replenished and needs no deliveries.

## Product constants

The table uses the same Java registration names as the existing API docs. `EASTERCAKE` and `ICECREAM` are spelled without underscores. Prices and categories come from the catalog in the analyzed DLL.

| Constant | Product | Base price | Display entity | Order season | Category |
|---|---|---|---|---|---|
| `Product.TOMATO` | Tomato | $6 | `Entity.TOMATO_TABLE` | Year-round | Standard |
| `Product.PUMPKIN` | Pumpkin | $9 | `Entity.PUMPKIN_TABLE` | Year-round | Standard |
| `Product.BREAD` | Bread | $13 | `Entity.BREAD_SHELF` | Year-round | Standard |
| `Product.SODA` | Soda | $15 | `Entity.FRIDGE` | Year-round | Standard |
| `Product.BEER` | Beer | $25 | `Entity.BEER_FRIDGE` | Year-round | Alcohol, adults only |
| `Product.CIGARETTES` | Cigarettes | $30 | `Entity.CIGARETTE_STAND` | Year-round | Adults only |
| `Product.WINE` | Wine | $85 | `Entity.WINE_STAND` | Year-round | Alcohol, adults only |
| `Product.MILK` | Milk | $17 | `Entity.MILK_STAND` | Year-round | Standard |
| `Product.TULIPS` | Tulips | $80 | `Entity.TULIP_COUNTER` | Spring | Standard |
| `Product.HONEY` | Honey | $45 | `Entity.HONEY_STALL` | Autumn | Standard |
| `Product.WATERMELON` | Watermelon | $32 | `Entity.WATERMELON_TABLE` | Summer | Standard |
| `Product.TANGERINE` | Tangerine | $30 | `Entity.TANGERINE_TABLE` | Winter | Standard |
| `Product.STRAWBERRY` | Strawberry | $75 | `Entity.STRAWBERRY_STAND` | Summer | Standard |
| `Product.EASTERCAKE` | Easter cake | $50 | `Entity.EASTER_TABLE` | Spring | Standard |
| `Product.FIREWORKS` | Fireworks | $55 | `Entity.FIREWORKS_STAND` | Winter | Standard |
| `Product.TREE` | Christmas tree | $80 | `Entity.TREE_STAND` | Winter | Standard |
| `Product.STEAK` | Marbled steak | $100 | `Entity.MEAT_FRIDGE` | Year-round | Premium |
| `Product.TRUFFLE` | Truffle | $125 | `Entity.TRUFFLE_FRIDGE` | Year-round | Premium |
| `Product.CAVIAR` | Black caviar | $180 | `Entity.CAVIAR_FRIDGE` | Year-round | Elite |
| `Product.LOBSTER` | Lobster | $260 | `Entity.LOBSTER_FRIDGE` | Year-round | Elite |
| `Product.CHOCOLATE` | Chocolate | $10 | `Entity.VENDING_MACHINE` | Year-round | Vending |
| `Product.POPCORN` | Popcorn | $20 | `Entity.POPCORN_MACHINE` | Year-round | Vending |
| `Product.COFFEE` | Coffee | $30 | `Entity.COFFEE_MACHINE` | Year-round | Vending, infinite supply |
| `Product.ICECREAM` | Ice cream | $65 | `Entity.ICE_CREAM_COUNTER` | Summer | Standard |
| `Product.JAM` | Jam | $30 | `Entity.JAM_TABLE` | Autumn | Standard |
| `Product.FERTILIZER` | Fertilizer | $35 | `Entity.FERTILIZER_TABLE` | Spring | Standard |
| `Product.MASK` | Mask | $40 | `Entity.MASK_STAND` | Autumn | Standard |
| `Product.WHISKY` | Whisky | $150 | `Entity.WHISKY_CABINET` | Year-round | Alcohol, adults only, premium |
| `Product.COGNAC` | Cognac | $220 | `Entity.COGNAC_CABINET` | Year-round | Alcohol, adults only, elite |

`Product.TREE`, the product, goes on `Entity.TREE_STAND`. `Entity.CHRISTMAS_TREE` is a separate decoration.

## C# signatures

```csharp
bool IsAlcohol();
bool IsAdultsOnly();
bool IsPremium();
bool IsVending();
bool IsInfinite();
bool IsElite();
int GetPrice();
string GetName();
Entity GetRack();
Season? GetSeason();
bool IsInSeason();
```

```csharp
Product product = Product.Tomato;
if (product.IsInSeason())
{
    int buyPrice = store.GetBuyPrice(product);
}
```
