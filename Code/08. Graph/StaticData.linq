<Query Kind="Program">
  <Namespace>System.Threading.Tasks</Namespace>
</Query>

#load "../basecode"

record EntityProductPair(Entity Entity, Product Product);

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
    EntityProductPair[] GetEntityProductPair();
    /// <summary>
    /// en: Whether the display can accept this product.<br />
    /// ko: 상품을 넣을 수 있는 진열대인가?
    /// </summary>
    bool IsProduct(Entity entity);
    /// <summary>
    /// en: Get the products that can be placed on displays.<br />
    /// ko: 진열대에 진열할 수 있는 상품을 구한다.
    /// </summary>
    Product GetProductFromEntity(Entity entity);
    /// <summary>
    /// en: Find a display that can hold the product.<br />
    /// ko: 상품을 진열할 수 있는 진열대를 구한다.
    /// </summary>
    Entity GetEntityFromProduct(Product product);
}
class StaticData : IStaticData
{
    private readonly Dictionary<Entity, Product> _entityProductPairDic;
    private readonly Dictionary<Product, Entity> _productEntityPairDic;

    public StaticData()
    {
        _entityProductPairDic = GetEntityProductPair()
            .ToDictionary(x => x.Entity, x => x.Product);
        _productEntityPairDic = GetEntityProductPair()
            .ToDictionary(x => x.Product, x => x.Entity);
    }
    public Product[] AvailableProducts()
    {
        return GetEntityProductPair()
            .Select(x => x.Product)
            .ToArray();
    }

    public EntityProductPair[] GetEntityProductPair()
    {
        return [
            new EntityProductPair(Entity.TomatoTable, Product.Tomato),
            new EntityProductPair(Entity.PumpkinTable, Product.Pumpkin),
            new EntityProductPair(Entity.BreadShelf, Product.Bread),
            new EntityProductPair(Entity.Fridge, Product.Soda),
            new EntityProductPair(Entity.MilkStand, Product.Milk),
            new EntityProductPair(Entity.BeerFridge, Product.Beer),
            new EntityProductPair(Entity.FertilizerTable, Product.Fertilizer),
            new EntityProductPair(Entity.CigaretteStand, Product.Cigarettes),
            new EntityProductPair(Entity.EasterTable, Product.Eastercake),
            new EntityProductPair(Entity.WineStand, Product.Wine),
            new EntityProductPair(Entity.TruffleFridge, Product.Truffle),
            new EntityProductPair(Entity.WatermelonTable, Product.Watermelon),
            new EntityProductPair(Entity.TangerineTable, Product.Tangerine),
            new EntityProductPair(Entity.JamTable, Product.Jam),
            new EntityProductPair(Entity.StrawberryStand, Product.Strawberry),
            new EntityProductPair(Entity.FireworksStand, Product.Fireworks),
            new EntityProductPair(Entity.MaskStand, Product.Mask),
            new EntityProductPair(Entity.TulipCounter, Product.Tulips),
            new EntityProductPair(Entity.MeatFridge, Product.Steak),
            new EntityProductPair(Entity.WhiskyCabinet, Product.Whisky),
            new EntityProductPair(Entity.LobsterFridge, Product.Lobster),
            new EntityProductPair(Entity.VendingMachine, Product.Chocolate),
            new EntityProductPair(Entity.PopcornMachine, Product.Popcorn),
            new EntityProductPair(Entity.TreeStand, Product.Tree),
            new EntityProductPair(Entity.CognacCabinet, Product.Cognac),
            new EntityProductPair(Entity.IceCreamCounter, Product.Icecream),
            new EntityProductPair(Entity.HoneyStall, Product.Honey),
            new EntityProductPair(Entity.CaviarFridge, Product.Caviar),
            //new EntityProductPair(Entity.CoffeeMachine, Product.Coffee),
        ];
    }
    public bool IsProduct(Entity entity)
    {
        return _entityProductPairDic.ContainsKey(entity);
    }
    public Product GetProductFromEntity(Entity entity)
    {
        return _entityProductPairDic[entity];
    }
    public Entity GetEntityFromProduct(Product product)
    {
        return _productEntityPairDic[product];
    }
}