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
        //new PickConfig(Product.Pumpkin, 5, 10),
        new PickConfig(Product.Soda, 5, 10),
        new PickConfig(Product.Beer, 5, 10),
        new PickConfig(Product.Wine, 2, 10),
        new PickConfig(Product.Tomato, 3, 10),
        new PickConfig(Product.Bread, 3, 10),
        //new PickConfig(Product.Milk, 5, 10),
        //new PickConfig(Product.Cigarettes, 5, 10),
        
        // premium
        new PickConfig(Product.Steak, 1, 9),
        new PickConfig(Product.Whisky, 1, 9),
        
        // spring
        new PickConfig(Product.Tulips, 5, 9),
        
        // summer
        new PickConfig(Product.Icecream, 5, 9),
        
        // autumn
        new PickConfig(Product.Honey, 5, 9),
        
        // winter
        new PickConfig(Product.Tree, 6, 99),
    ],
};

var servingRobot = new ServingRobot(init, storeMap, pathManager);

servingRobot.Run();

