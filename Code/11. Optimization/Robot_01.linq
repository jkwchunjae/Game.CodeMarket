<Query Kind="Statements">
  <Namespace>System.Threading.Tasks</Namespace>
</Query>

#load "../basecode"
#load "./StaticData"
#load "./StoreMap"
#load "./PathManager"
#load "./ServingRobot"

var staticData = new StaticData();
var storeMap = new StoreMap(staticData);
var pathManager = new PathManager();

var init = new ServingRobotInit
{
    PickConfig =
    [
        // en: common
        // ko: 일반 상품
        new PickConfig(Product.Pumpkin, 4, 10),
        new PickConfig(Product.Soda, 2, 10),
        new PickConfig(Product.Beer, 1, 10),
        new PickConfig(Product.Wine, 1, 10),
        //new PickConfig(Product.Tomato, 5, 10),
        //new PickConfig(Product.Bread, 5, 10),
        new PickConfig(Product.Milk, 4, 10),
        new PickConfig(Product.Cigarettes, 4, 10),
        
        // en: premium
        // ko: 프리미엄 상품
        new PickConfig(Product.Lobster, 1, 9),
        new PickConfig(Product.Cognac, 1, 9),
        
        // en: spring
        // ko: 봄
        new PickConfig(Product.Fertilizer, 5, 9),
        
        // en: summer
        // ko: 여름
        new PickConfig(Product.Watermelon, 5, 9),
        
        // en: autumn
        // ko: 가을
        new PickConfig(Product.Jam, 5, 9),
        
        // en: winter
        // ko: 겨울
        new PickConfig(Product.Tangerine, 5, 9),
    ],
};

var servingRobot = new ServingRobot(init, storeMap, pathManager);

servingRobot.Run();
