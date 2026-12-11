<Query Kind="Statements">
  <Namespace>System.Threading.Tasks</Namespace>
</Query>

#load "../basecode"
#load "./RobotBase"

var config = new Dictionary<Product, int>
{
    // common
    [Product.Pumpkin] = 2,
    [Product.Soda] = 2,
    [Product.Beer] = 2,
    [Product.Bread] = 2,
    [Product.Wine] = 2,
    [Product.Tomato] = 2,
    [Product.Milk] = 2,
    [Product.Cigarettes] = 1,
    // premium
    [Product.Truffle] = 0,
    [Product.Steak] = 0,
    [Product.Whisky] = 0,
    [Product.Lobster] = 1,
    [Product.Cognac] = 0,
    [Product.Caviar] = 1,
    // spring
    [Product.Fertilizer] = 2,
    [Product.Eastercake] = 2,
    [Product.Tulips] = 2,
    // summer
    [Product.Watermelon] = 2,
    [Product.Strawberry] = 2,
    [Product.Icecream] = 2,
    // autumn
    [Product.Jam] = 2,
    [Product.Mask] = 2,
    [Product.Honey] = 2,
    // winter
    [Product.Tangerine] = 2,
    [Product.Fireworks] = 2,
    [Product.Tree] = 2,
};

var init = new RobotInit(1, config);
var robot = new RobotBase(init);
robot.Run();