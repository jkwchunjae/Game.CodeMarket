# Code Market Game API

[한국어](README.ko.md)

This reference covers 10 game-specific types exposed to scripts in the installed Unity game's managed DLL. The documentation cross-checks registered signatures, enum members, the product catalog, and the relevant implementation. It omits IL instructions and internal Unity methods.

| Type | Documentation | Game-specific functions | Constants |
|---|---|---|---|
| Robot | [Robot-API.md](Robot-API.md) | 25 | — |
| Store | [Store-API.md](Store-API.md) | 28 | — |
| Order | [Order-API.md](Order-API.md) | 7 | — |
| Cell | [Cell-API.md](Cell-API.md) | 3 | — |
| Shelf | [Shelf-API.md](Shelf-API.md) | 5 | — |
| Customer | [Customer-API.md](Customer-API.md) | 2 | — |
| Entity | [Entity-API.md](Entity-API.md) | 0 | 45 |
| Product | [Product-API.md](Product-API.md) | 11 | 29 |
| Direction | [Direction-API.md](Direction-API.md) | 0 | 4 |
| Season | [Season-API.md](Season-API.md) | 0 | 4 |

There are 81 game-specific functions in total. The counts exclude common operations on objects, enums, and collections. The Java, C#, and C++ standard libraries are outside the scope of this reference.

## Notation and Types

To match the existing `Robot`, `Store`, and `Order` docs, this reference keeps the registered signatures in Java notation, such as `getX()`, `boolean`, and `String`. The newer object API docs also include C# signatures. C# methods start with an uppercase letter, as in `GetX()` and `IsFull()`, and use types such as `bool`, `string`, and `object`. Constant tables use the registered Java names unless indicated otherwise.

`Cell`, `Shelf`, `Customer`, and `Order` are object types that can be `null` when a lookup returns no result. `Entity`, `Direction`, `Season`, and `Product` are enums. APIs that can return `null` use nullable C# types such as `Entity?`, `Direction?`, and `Season?`.

`Entity` identifies a kind of store object, while `Shelf` represents a specific display or shelf. The two types share no interface or inheritance relationship. `Cell` represents a position on the store grid.

## Sources

- App at `/Users/jkwchunjae/Library/Application Support/Steam/steamapps/common/Code Market/Code Market.app`
- Displayed app version `1.0`
- Analysis date 2026-11-19
- Primary source `Contents/Resources/Data/Managed/JavaMarket.dll`
- Registration paths checked in `GameScripting`, `CellCommands`, `ShelfCommands`, `CustomerCommands`, and `CsGame`
- Enum and product data from `StoreObjectType`, `World.Product`, `World.Season`, and `ProductCatalog`
- Korean descriptions from the repository's `KoreanPatch/ko.json`, with constant descriptions and usage conditions checked against the registration data and implementation
- Analyzed DLL SHA-256 `5443c6638051230fea62bb51023c92d34c5a291aa6ba48cccbef9c984861e326`

Prices, categories, and constant lists reflect this DLL and may change in future game updates.
