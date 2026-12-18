# Season API (0 functions, 4 constants)

[한국어](Season-API.ko.md)

An enum representing in-game seasons. The definitions were verified against `GameScripting.Seasons`, `World.Season`, and the seasonal data in `ProductCatalog`.

| Java constant | C# constant | Season | Products available to order only in this season |
|---|---|---|---|
| `Season.SUMMER` | `Season.Summer` | Summer | `Product.WATERMELON`, `Product.STRAWBERRY`, `Product.ICECREAM` |
| `Season.AUTUMN` | `Season.Autumn` | Autumn | `Product.HONEY`, `Product.JAM`, `Product.MASK` |
| `Season.WINTER` | `Season.Winter` | Winter | `Product.TANGERINE`, `Product.FIREWORKS`, `Product.TREE` |
| `Season.SPRING` | `Season.Spring` | Spring | `Product.TULIPS`, `Product.EASTERCAKE`, `Product.FERTILIZER` |

## Checking seasons and ordering products

Use `store.getSeason()` to check the current season. The cycle is summer, autumn, winter, then spring, with 10 days per season. `product.getSeason()` returns the product's season, or `null` for year-round products. Use `product.isInSeason()` to check whether you can order it now.

Out-of-season products are excluded from deliveries, and attempting to order them incurs a $10 fine per item. Year-round products can be ordered in any season.

```csharp
Season current = store.GetSeason();
Season? required = Product.Tomato.GetSeason(); // null because tomatoes are available year-round
bool canOrderNow = Product.Tomato.IsInSeason();
```
