<Query Kind="Statements">
  <Namespace>System.Threading.Tasks</Namespace>
</Query>

#load "../basecode"
#load "./RobotBase"

var config = new Dictionary<Product, int>
{
    // en: common
    // ko: 일반 상품
    [Product.Pumpkin] = 1,
    [Product.Soda] = 1,
    [Product.Beer] = 2,
    [Product.Bread] = 2,
    [Product.Wine] = 2,
    [Product.Tomato] = 2,
    [Product.Milk] = 2,
    [Product.Cigarettes] = 2,
    // en: premium
    // ko: 프리미엄 상품
    [Product.Truffle] = 1,
    [Product.Steak] = 1,
    [Product.Whisky] = 0,
    [Product.Lobster] = 0,
    [Product.Cognac] = 1,
    [Product.Caviar] = 0,
    // en: spring
    // ko: 봄
    [Product.Fertilizer] = 2,
    [Product.Eastercake] = 2,
    [Product.Tulips] = 2,
    // en: summer
    // ko: 여름
    [Product.Watermelon] = 2,
    [Product.Strawberry] = 2,
    [Product.Icecream] = 2,
    // en: autumn
    // ko: 가을
    [Product.Jam] = 2,
    [Product.Mask] = 2,
    [Product.Honey] = 2,
    // en: winter
    // ko: 겨울
    [Product.Tangerine] = 2,
    [Product.Fireworks] = 2,
    [Product.Tree] = 2,
};

var init = new RobotInit(4, config);
var robot = new RobotBase(init);
robot.Run();