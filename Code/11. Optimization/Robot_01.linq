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
        // common
        new PickConfig(Product.Pumpkin, 6, 10),
        //new PickConfig(Product.Soda, 5, 10),
        //new PickConfig(Product.Beer, 5, 10),
        //new PickConfig(Product.Wine, 0, 10),
        //new PickConfig(Product.Tomato, 5, 10),
        //new PickConfig(Product.Bread, 5, 10),
        new PickConfig(Product.Milk, 6, 10),
        new PickConfig(Product.Cigarettes, 6, 10),
        
        // premium
        new PickConfig(Product.Lobster, 0, 9),
        new PickConfig(Product.Cognac, 0, 9),
        
        // spring
        new PickConfig(Product.Fertilizer, 5, 9),
        
        // summer
        new PickConfig(Product.Watermelon, 5, 9),
        
        // autumn
        new PickConfig(Product.Jam, 5, 9),
        
        // winter
        new PickConfig(Product.Tangerine, 5, 9),
    ],
};

var servingRobot = new ServingRobot(init, storeMap, pathManager);

servingRobot.Run();
