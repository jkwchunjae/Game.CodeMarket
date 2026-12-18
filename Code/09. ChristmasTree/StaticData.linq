<Query Kind="Program">
  <Namespace>System.Threading.Tasks</Namespace>
</Query>

#load "../basecode"

record ProductData(Entity Entity, Product Product, int ShelfSize, int ShelfCapacity);

interface IStaticData
{
    /// <summary>
    /// en: Get the list of products currently available for sale.<br />
    /// ko: 지금 내가 판매할 수 있는 상품 목록을 구한다.
    /// </summary>
    Product[] AvailableProducts();
    /// <summary>
    /// en: Get the display and product pairs.<br />
    /// ko: 진열대와 상품의 짝을 구한다.
    /// </summary>
    ProductData[] GetEntityProductPair();
    /// <summary>
    /// en: Whether the display can accept this product.<br />
    /// ko: 상품을 넣을 수 있는 진열대인가?
    /// </summary>
    bool IsProduct(Entity entity);
    /// <summary>
    /// en: Find a display that can hold the product.<br />
    /// ko: 상품을 진열할 수 있는 진열대를 구한다.
    /// </summary>
    ProductData GetProductData(Entity entity);
}
class StaticData : IStaticData
{
    private readonly Dictionary<Entity, ProductData> _entityProductPairDic;
    private readonly Dictionary<Product, ProductData> _productEntityPairDic;

    public StaticData()
    {
        _entityProductPairDic = GetEntityProductPair()
            .ToDictionary(x => x.Entity);
        _productEntityPairDic = GetEntityProductPair()
            .ToDictionary(x => x.Product);
    }
    public Product[] AvailableProducts()
    {
        return GetEntityProductPair()
            .Select(x => x.Product)
            .ToArray();
    }

    public ProductData[] GetEntityProductPair()
    {
        return [
            new ProductData(Entity.TomatoTable, Product.Tomato, 1, 9),
            new ProductData(Entity.PumpkinTable, Product.Pumpkin, 1, 9),
            new ProductData(Entity.BreadShelf, Product.Bread, 2, 8),
            new ProductData(Entity.Fridge, Product.Soda, 1, 25),
            new ProductData(Entity.MilkStand, Product.Milk, 1, 12),
            new ProductData(Entity.BeerFridge, Product.Beer, 1, 12),
            new ProductData(Entity.FertilizerTable, Product.Fertilizer, 1, 4),
            new ProductData(Entity.CigaretteStand, Product.Cigarettes, 1, 9),
            new ProductData(Entity.EasterTable, Product.Eastercake, 1, 8),
            new ProductData(Entity.WineStand, Product.Wine, 2, 24),
            new ProductData(Entity.TruffleFridge, Product.Truffle, 2, 3),
            new ProductData(Entity.WatermelonTable, Product.Watermelon, 1, 9),
            new ProductData(Entity.TangerineTable, Product.Tangerine, 1, 14),
            new ProductData(Entity.JamTable, Product.Jam, 1, 9),
            new ProductData(Entity.StrawberryStand, Product.Strawberry, 1, 8),
            new ProductData(Entity.FireworksStand, Product.Fireworks, 1, 8),
            new ProductData(Entity.MaskStand, Product.Mask, 1, 8),
            new ProductData(Entity.TulipCounter, Product.Tulips, 2, 8),
            new ProductData(Entity.MeatFridge, Product.Steak, 2, 3),
            new ProductData(Entity.WhiskyCabinet, Product.Whisky, 1, 9),
            new ProductData(Entity.LobsterFridge, Product.Lobster, 2, 3),
            new ProductData(Entity.VendingMachine, Product.Chocolate, 1, 20),
            new ProductData(Entity.PopcornMachine, Product.Popcorn, 1, 6),
            new ProductData(Entity.TreeStand, Product.Tree, 2, 2),
            new ProductData(Entity.CognacCabinet, Product.Cognac, 1, 9),
            new ProductData(Entity.IceCreamCounter, Product.Icecream, 2, 5),
            new ProductData(Entity.HoneyStall, Product.Honey, 1, 6),
            new ProductData(Entity.CaviarFridge, Product.Caviar, 2, 3),
            //new EntityProductPair(Entity.CoffeeMachine, Product.Coffee),
        ];
    }
    public bool IsProduct(Entity entity)
    {
        return _entityProductPairDic.ContainsKey(entity);
    }
    public ProductData GetProductData(Entity entity)
    {
        return _entityProductPairDic[entity];
    }
}