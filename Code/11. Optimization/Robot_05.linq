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
        // common
        Product.Pumpkin,
        Product.Soda,
        Product.Beer,
        Product.Wine,
        
        // premium
        Product.Lobster,
        Product.Cognac,
        Product.Caviar,
        
        // spring
        Product.Fertilizer,
        Product.Eastercake,
        Product.Tulips,
        
        // summer
        Product.Watermelon,
        Product.Strawberry,
        Product.Icecream,
        
        // autumn
        Product.Jam,
        Product.Mask,
        Product.Honey,
        
        // winter
        Product.Tangerine,
        Product.Fireworks,
        Product.Tree,
    ],
    GarageX = 5,
};

var deliveryRobot = new DeliveryRobot(init, staticData, storeMap, pathManager);

deliveryRobot.Run();

    