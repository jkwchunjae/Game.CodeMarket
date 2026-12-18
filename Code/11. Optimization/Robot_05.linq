<Query Kind="Statements">
  <Namespace>System.Threading.Tasks</Namespace>
</Query>

#load "../basecode"
#load "./StaticData"
#load "./StoreMap"
#load "./PathManager"
#load "./DeliveryRobot"

var staticData = new StaticData();
var storeMap = new StoreMap(staticData);
var pathManager = new PathManager();

var init = new DeliveryRobotInit
{
    MyProducts =
    [
        // en: common
        // ko: 일반 상품
        Product.Pumpkin,
        Product.Soda,
        Product.Beer,
        Product.Bread,
        Product.Wine,
        
        // en: premium
        // ko: 프리미엄 상품
        Product.Lobster,
        Product.Cognac,
        Product.Caviar,
        
        // en: spring
        // ko: 봄
        Product.Fertilizer,
        Product.Eastercake,
        Product.Tulips,
        
        // en: summer
        // ko: 여름
        Product.Watermelon,
        Product.Strawberry,
        Product.Icecream,
        
        // en: autumn
        // ko: 가을
        Product.Jam,
        Product.Mask,
        Product.Honey,
        
        // en: winter
        // ko: 겨울
        Product.Tangerine,
        Product.Fireworks,
        Product.Tree,
    ],
    GarageY = 11,
};

var deliveryRobot = new DeliveryRobot(init, staticData, storeMap, pathManager);

deliveryRobot.Run();

    