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
        new PickConfig(Product.Pumpkin, 2, 10),
        //new PickConfig(Product.Soda, 5, 10),
        //new PickConfig(Product.Beer, 5, 10),
        //new PickConfig(Product.Wine, 0, 10),
        new PickConfig(Product.Tomato, 4, 10),
        new PickConfig(Product.Bread, 4, 10),
        new PickConfig(Product.Milk, 3, 10),
        new PickConfig(Product.Cigarettes, 3, 10),
        
        // premium
        new PickConfig(Product.Caviar, 1, 9),
        new PickConfig(Product.Truffle, 1, 9),
        
        // spring
        new PickConfig(Product.Eastercake, 4, 9),
        //new PickConfig(Product.Fertilizer, 4, 8),
        
        // summer
        new PickConfig(Product.Strawberry, 5, 9),
        
        // autumn
        new PickConfig(Product.Mask, 5, 9),
        
        // winter
        new PickConfig(Product.Fireworks, 5, 9),
    ],
};

var servingRobot = new ServingRobot(init, storeMap, pathManager);

servingRobot.Run();

