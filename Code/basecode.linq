<Query Kind="Program">
  <Namespace>System.Threading.Tasks</Namespace>
</Query>

public interface Robot
{
    /// <summary>
    /// en: Moves one tile in the given direction. Returns false if the path is blocked.<br/>
    /// ko: 다음 타일로 한 칸 이동합니다. 길이 막혀 있으면 false입니다.
    /// </summary>
    bool Move(Direction direction);

    /// <summary>
    /// en: Turns in place to face the specified direction.<br/>
    /// ko: 타일을 떠나지 않고 제자리에서 해당 방향으로 회전합니다.
    /// </summary>
    void Turn(Direction direction);

    /// <summary>
    /// en: Returns the y coordinate of the robot&apos;s tile.<br/>
    /// ko: 로봇이 있는 타일의 y 좌표를 반환합니다.
    /// </summary>
    int GetY();

    /// <summary>
    /// en: Returns the x coordinate of the robot&apos;s tile.<br/>
    /// ko: 로봇이 있는 타일의 x 좌표를 반환합니다.
    /// </summary>
    int GetX();

    /// <summary>
    /// en: Returns the direction the robot is facing.<br/>
    /// ko: 로봇이 바라보는 방향을 반환합니다.
    /// </summary>
    Direction GetFacing();

    /// <summary>
    /// en: Returns the number of the robot running this code. The first robot is 1 and the second is 2.<br/>
    /// ko: 이 코드를 실행하는 로봇의 번호를 반환합니다. 첫 번째는 1, 두 번째는 2입니다.
    /// </summary>
    int GetNumber();

    /// <summary>
    /// en: Checks whether the robot can move in the given direction. The tile must exist and be free of objects, customers, and other robots.<br/>
    /// ko: 해당 방향으로 이동할 수 있는지 나타냅니다. 타일이 존재하고 비어 있으며 손님이나 다른 로봇이 없어야 합니다.
    /// </summary>
    bool CanMove(Direction direction);

    /// <summary>
    /// en: Returns the entity on the adjacent tile in the given direction, or null if it is empty.<br/>
    /// ko: 해당 방향의 다음 타일에 있는 물체를 반환합니다. 비어 있으면 null입니다.
    /// </summary>
    Entity Look(Direction direction);

    /// <summary>
    /// en: Checks whether the given entity occupies the tile directly ahead.<br/>
    /// ko: 로봇이 바라보는 바로 앞 타일에 이 개체가 있는지 나타냅니다.
    /// </summary>
    bool IsFacing(Entity entity);

    /// <summary>
    /// en: Picks up one item from the display ahead or from the truck at the garage door. Returns false if the item is unavailable or the robot&apos;s hands are full.<br/>
    /// ko: 앞 진열대 또는 차고 문 앞의 트럭에서 상품 하나를 집습니다. 상품이 없거나 손이 가득 찼으면 false입니다.
    /// </summary>
    bool Pick(Product product);

    /// <summary>
    /// en: Returns the number of items the robot is currently carrying.<br/>
    /// ko: 로봇이 현재 들고 있는 상품 수를 반환합니다.
    /// </summary>
    int GetLoad();

    /// <summary>
    /// en: Returns the number of items the robot can carry at once. Upgrades can increase this limit.<br/>
    /// ko: 로봇이 한 번에 들 수 있는 상품 수를 반환합니다. 업그레이드에서 늘릴 수 있습니다.
    /// </summary>
    int GetCapacity();

    /// <summary>
    /// en: Checks whether the robot is carrying the given product.<br/>
    /// ko: 로봇이 이 상품을 들고 있는지 나타냅니다.
    /// </summary>
    bool Has(Product product);

    /// <summary>
    /// en: Returns a list of carried items in pickup order, with one entry per item. If the robot is carrying nothing, the list is empty. Editing the copy does not change what the robot carries.<br/>
    /// ko: 현재 손에 든 상품을 집은 순서대로 상품 하나당 요소 하나인 리스트로 반환합니다. 손이 비었으면 빈 리스트이며, 사본을 변경해도 실제 손의 상품은 바뀌지 않습니다.
    /// </summary>
    List<Product> GetCarried();

    /// <summary>
    /// en: Returns the robot&apos;s own editable list. It persists between runs and is saved with the game. View it in the robot panel and edit it with the list button.<br/>
    /// ko: 로봇 고유의 메모장 리스트를 반환합니다. 실행 간에 유지되고 게임과 함께 저장됩니다. 로봇 패널에서 확인하고 리스트 버튼으로 편집합니다.
    /// </summary>
    List<Product> GetList();

    /// <summary>
    /// en: Checks whether the robot faces a display from a valid pickup tile. The robot can pick up or place items only from these tiles. For tables, use an adjacent tile. For shelves and refrigerators, use a tile along the front.<br/>
    /// ko: 로봇이 진열대를 보며 상품을 집을 위치에 서 있는지 나타냅니다. 이때만 집거나 놓을 수 있습니다. 탁자는 인접 타일, 선반과 냉장고는 앞쪽입니다.
    /// </summary>
    bool IsAtPickup();

    /// <summary>
    /// en: Returns the display directly in front of the robot, whether a table, shelf, or refrigerator. Returns null if no product display is there.<br/>
    /// ko: 로봇 바로 앞의 진열대인 탁자, 선반 또는 냉장고를 반환합니다. 상품을 놓는 물체가 없으면 null입니다.
    /// </summary>
    Shelf GetShelf();

    /// <summary>
    /// en: Places a carried item on the display ahead. Returns false if the robot is not carrying the product or the display is full. If the display is missing or holds a different product, an error stops the program.<br/>
    /// ko: 손에 든 상품을 앞 진열대에 놓습니다. 들고 있지 않거나 진열대가 가득 찼으면 false입니다. 앞에 진열대가 없거나 다른 상품용이면 오류로 프로그램이 멈춥니다.
    /// </summary>
    bool PutOnShelf(Product product);

    /// <summary>
    /// en: Checks whether a truck with open doors is in the garage and the robot stands in front of and faces the garage door. Use Pick to unload from this position.<br/>
    /// ko: 문이 열린 트럭이 차고에 있고 로봇이 차고 문 앞에서 문을 바라보는지 나타냅니다. 이때 Pick으로 상품을 꺼냅니다.
    /// </summary>
    bool IsAtTruck();

    /// <summary>
    /// en: Returns the items remaining in the truck, with one list entry per item. The list is empty when the robot is away from the truck. Use IsAtTruck to check its position.<br/>
    /// ko: 트럭에 남은 상품을 하나당 요소 하나인 리스트로 반환합니다. 로봇이 트럭 앞에 없으면 빈 리스트입니다. IsAtTruck으로 확인할 수 있습니다.
    /// </summary>
    List<Product> GetDelivery();

    /// <summary>
    /// en: Checks whether the robot stands behind the register facing its screen, where it can take orders.<br/>
    /// ko: 로봇이 계산대 뒤 화면 앞에서 화면을 바라보는지 나타냅니다. 그곳에서 주문을 받습니다.
    /// </summary>
    bool IsAtRegister();

    /// <summary>
    /// en: Returns the customer waiting at the register screen where the robot stands. Returns null if the robot is out of position or there is no customer.<br/>
    /// ko: 로봇이 서 있는 계산대 화면 앞에서 기다리는 손님을 반환합니다. 화면 앞이 아니거나 손님이 없으면 null입니다.
    /// </summary>
    Customer GetCustomer();

    /// <summary>
    /// en: Takes the order of the customer at this register. Returns null if the robot is not at the screen or there is no customer.<br/>
    /// ko: 이 계산대 손님의 주문을 받습니다. 로봇이 화면 앞에 없거나 손님이 없으면 null입니다.
    /// </summary>
    Order TakeOrder();

    /// <summary>
    /// en: Checks whether the robot stands behind the register facing the bag, where it can bag items.<br/>
    /// ko: 로봇이 계산대 뒤 봉투 앞에서 봉투를 바라보는지 나타냅니다. 그곳에서 상품을 봉투에 넣습니다.
    /// </summary>
    bool IsAtBag();

    /// <summary>
    /// en: Puts a carried item in the customer&apos;s bag. Returns false if the robot is out of position, does not have the product, or the customer does not need it.<br/>
    /// ko: 손에 든 상품을 손님의 봉투에 넣습니다. 봉투 앞이 아니거나 상품을 안 들었거나 손님에게 필요 없으면 false입니다.
    /// </summary>
    bool PutInBag(Product product);
}

public interface Store
{
    /// <summary>
    /// en: Returns the number of tiles along the x axis, which is the width of the store.<br/>
    /// ko: 매장 너비인 x 방향의 타일 수를 반환합니다.
    /// </summary>
    int GetWidth();

    /// <summary>
    /// en: Returns the number of tiles along the y axis from the front wall to the back wall, which is the depth of the store.<br/>
    /// ko: 매장 깊이인 앞 벽부터 뒤 벽까지 y 방향의 타일 수를 반환합니다.
    /// </summary>
    int GetHeight();

    /// <summary>
    /// en: Checks whether tile (x, y) is inside the store and empty.<br/>
    /// ko: 타일 (x, y)가 매장 안에 있고 아무것도 없어 비어 있는지 나타냅니다.
    /// </summary>
    bool IsFree(int x, int y);

    /// <summary>
    /// en: Returns the entity at tile (x, y). An empty or out-of-bounds tile returns null without raising an error. Keep x between 0 and GetWidth() - 1 and y between 0 and GetHeight() - 1.<br/>
    /// ko: 타일 (x, y)에 있는 물체를 반환합니다. 비어 있거나 매장 밖이면 오류 없이 null입니다. x는 0부터 GetWidth() - 1, y는 0부터 GetHeight() - 1까지로 유지하세요.
    /// </summary>
    Entity? GetEntity(int x, int y);

    /// <summary>
    /// en: Given the register screen or bag tile (x, y), returns the order-taking tile behind the screen on the side opposite the customer. From there, face the direction returned by GetRegisterSide(x, y). Returns null if there is no register or an object blocks the tile behind the screen.<br/>
    /// ko: 타일 (x, y)의 계산대 화면이나 봉투에서 주문을 받을 위치인 손님 반대쪽 화면 뒤 타일을 반환합니다. 그곳에서 GetRegisterSide(x, y) 방향을 보세요. 계산대가 없거나 화면 뒤에 물체가 있으면 null입니다.
    /// </summary>
    Cell GetCashierCell(int x, int y);

    /// <summary>
    /// en: Returns the packing tile behind the bag of the register at (x, y). From there, face the direction returned by GetRegisterSide(x, y). Returns null if there is no register or an object blocks the tile behind the bag.<br/>
    /// ko: 타일 (x, y)의 계산대 봉투에 상품을 넣을 위치인 봉투 뒤 타일을 반환합니다. 그곳에서 GetRegisterSide(x, y) 방향을 보세요. 계산대가 없거나 봉투 뒤에 물체가 있으면 null입니다.
    /// </summary>
    Cell GetPackerCell(int x, int y);

    /// <summary>
    /// en: Returns the direction to face behind the register at tile (x, y). For the screen and the bag, turn toward the register on the customer&apos;s side. Returns null if there is no register.<br/>
    /// ko: 타일 (x, y)의 계산대 뒤에서 볼 방향을 반환합니다. 화면과 봉투 모두 손님이 있는 계산대 쪽을 봅니다. 계산대가 없으면 null입니다.
    /// </summary>
    Direction? GetRegisterSide(int x, int y);

    /// <summary>
    /// en: Returns the number of the register whose screen or bag is at tile (x, y). The register panel displays a number from 1 to 4. Registers take the lowest unused number when installed and keep it when moved. Returns 0 if there is no register.<br/>
    /// ko: 타일 (x, y)의 계산대 화면이나 봉투가 속한 계산대 번호를 반환합니다. 패널에 표시된 1, 2, 3, 4 중 하나이며, 설치 시 가장 작은 빈 번호를 받고 옮겨도 유지됩니다. 계산대가 없으면 0입니다.
    /// </summary>
    int GetRegisterNumber(int x, int y);

    /// <summary>
    /// en: Returns the number of items in the object at tile (x, y). Returns 0 if there are no items or the tile is outside the store.<br/>
    /// ko: 타일 (x, y)의 물체에 있는 상품 수를 반환합니다. 상품이 없거나 매장 밖이면 0입니다.
    /// </summary>
    int GetStock(int x, int y);

    /// <summary>
    /// en: Returns the first tile occupied by this entity. Searches rows in y order and each row from left to right. Returns null if there is no match.<br/>
    /// ko: 이 개체가 놓인 첫 타일을 반환합니다. y 순서로 행을 살피고 각 행은 왼쪽부터 찾습니다. 없으면 null입니다.
    /// </summary>
    Cell Find(Entity entity);

    /// <summary>
    /// en: Returns all tiles occupied by this entity in y order, scanning each row from left to right. Includes both tiles of displays such as the bread shelf. The register screen is REGISTER and the bag is BAG.<br/>
    /// ko: 이 개체가 놓인 모든 타일을 y 순서로, 각 행에서는 왼쪽부터 찾아 반환합니다. 빵 진열대처럼 두 칸짜리는 두 타일 모두 포함합니다. 계산대는 화면이 REGISTER, 봉투가 BAG입니다.
    /// </summary>
    List<Cell> FindAll(Entity entity);

    /// <summary>
    /// en: Returns the directions from which the robot can pick up this product at tile (x, y). Typically one direction is available, or two when the robot stands between displays for the same product. Returns an empty list if pickup is unavailable.<br/>
    /// ko: 타일 (x, y)에서 이 상품을 집을 수 있는 방향을 반환합니다. 보통 하나이며 같은 상품 진열대 사이에서는 두 방향입니다. 집을 수 없으면 빈 리스트입니다.
    /// </summary>
    List<Direction> GetPickupDirections(int x, int y, Product product);

    /// <summary>
    /// en: Returns the in-game hour from 0 to 23. An in-game day lasts 10 minutes in real time.<br/>
    /// ko: 게임 시각의 시를 0부터 23까지로 반환합니다. 게임 하루는 실제 10분입니다.
    /// </summary>
    int GetHour();

    /// <summary>
    /// en: Returns the in-game minute from 0 to 59.<br/>
    /// ko: 게임 시각의 분을 0부터 59까지로 반환합니다.
    /// </summary>
    int GetMinute();

    /// <summary>
    /// en: Returns the current day number, starting at 1.<br/>
    /// ko: 현재 날짜를 1부터 시작하는 값으로 반환합니다.
    /// </summary>
    int GetDay();

    /// <summary>
    /// en: Returns the current season. Summer, Autumn, Winter, and Spring each last 10 days. Seasonal products can be ordered only during their season.<br/>
    /// ko: 현재 계절을 반환합니다. Summer, Autumn, Winter, Spring은 각각 10일이며 계절 상품은 해당 계절에만 주문할 수 있습니다.
    /// </summary>
    Season GetSeason();

    /// <summary>
    /// en: Returns the customer at a register who will leave soonest among those whose orders are still pending, or null if there are none.<br/>
    /// ko: 계산대에서 아직 주문을 접수하지 않은 손님 중 가장 먼저 떠날 손님을 반환합니다. 없으면 null입니다.
    /// </summary>
    Customer GetWaitingCustomer();

    /// <summary>
    /// en: Returns the store&apos;s cash balance.<br/>
    /// ko: 매장의 보유 금액을 반환합니다.
    /// </summary>
    int GetMoney();

    /// <summary>
    /// en: Returns the cost to order one item. The base cost is half the selling price and purchase discounts can reduce it.<br/>
    /// ko: 상품 하나의 주문 비용을 반환합니다. 판매가의 절반이며 매입 할인으로 줄일 수 있습니다.
    /// </summary>
    int GetBuyPrice(Product product);

    /// <summary>
    /// en: Returns the truck&apos;s capacity, which is the maximum number of items per delivery request.<br/>
    /// ko: 트럭 적재량을 반환합니다. 한 번의 배송에는 이 수량까지만 주문할 수 있습니다.
    /// </summary>
    int GetTruckCapacity();

    /// <summary>
    /// en: Requests a delivery and charges for it immediately. Each list entry represents one item. Out-of-season products do not arrive and incur a $10 fine per item. Returns false if the truck is busy, the list is empty, or funds are insufficient. The reason appears above the robot. Exceeding the truck capacity raises an error, so split large orders.<br/>
    /// ko: 배송을 요청하고 즉시 결제합니다. 리스트의 요소 하나당 상품 하나를 싣고 옵니다. 제철이 아닌 계절 상품은 오지 않고 하나당 $10의 벌금이 부과됩니다. 트럭이 사용 중이거나 리스트가 비었거나 돈이 부족하면 false이며 로봇 위에 이유가 표시됩니다. 적재량을 넘기면 오류이므로 주문을 나누세요.
    /// </summary>
    bool CallDelivery(List<Product> goods);

    /// <summary>
    /// en: Returns the number of units of this product that have yet to be unloaded from the requested delivery. The count is available while the truck is traveling or in the garage. Returns 0 after unloading or when there is no delivery request.<br/>
    /// ko: 요청한 배송에서 이 상품을 아직 트럭에서 내리지 않은 수량을 반환합니다. 이동 중과 차고에 있는 동안 유효하며, 모두 내렸거나 배송 요청이 없으면 0입니다.
    /// </summary>
    int GetRemaining(Product product);

    /// <summary>
    /// en: Checks whether the truck is in the garage. The doors may still be opening on arrival. Use the robot&apos;s IsAtTruck method to check whether unloading can begin.<br/>
    /// ko: 트럭이 차고에 있는지 나타냅니다. 막 도착하면 아직 문을 여는 중이므로 로봇의 IsAtTruck으로 상품을 꺼낼 수 있는지 확인하세요.
    /// </summary>
    bool IsTruckHere();

    /// <summary>
    /// en: Checks whether the truck is idle and available for a new delivery request, with no truck traveling or in the garage.<br/>
    /// ko: 트럭이 이동 중도 아니고 차고에도 없어 새로 호출할 수 있는지 나타냅니다.
    /// </summary>
    bool IsTruckAway();

    /// <summary>
    /// en: Returns the x coordinate of the tile directly in front of the garage door. Face the door from this tile to unload the truck. If one of the two tiles in front of the door is blocked, the other tile is used.<br/>
    /// ko: 차고 문 바로 앞 타일의 x 좌표를 반환합니다. 이 타일에서 문을 바라보면 트럭 상품을 꺼낼 수 있습니다. 문 앞 두 타일 중 하나가 막혔으면 다른 타일을 사용합니다.
    /// </summary>
    int GetGarageX();

    /// <summary>
    /// en: Returns the y coordinate of the same tile in front of the garage door as GetGarageX.<br/>
    /// ko: GetGarageX와 같은 차고 문 앞 타일의 y 좌표를 반환합니다.
    /// </summary>
    int GetGarageY();

    /// <summary>
    /// en: Returns the direction to face toward the garage door.<br/>
    /// ko: 차고에서 문 쪽을 바라볼 방향을 반환합니다.
    /// </summary>
    Direction GetGarageSide();

    /// <summary>
    /// en: Sends a partially unloaded truck away and refunds the items still on board. An empty truck leaves automatically. Returns false if there is no truck in the garage.<br/>
    /// ko: 다 내리지 않은 트럭을 보냅니다. 남은 상품 금액은 환불되며 빈 트럭은 자동 출발합니다. 차고에 트럭이 없으면 false입니다.
    /// </summary>
    bool SendTruckAway();
}

public interface Order
{
    /// <summary>
    /// en: Returns the distinct product types in the order, in the order the customer requested them.<br/>
    /// ko: 주문의 상품 종류를 손님이 말한 순서대로 중복 없이 반환합니다.
    /// </summary>
    List<Product> GetProducts();

    /// <summary>
    /// en: Returns the quantity of this product that the customer ordered, or 0 if the product is absent.<br/>
    /// ko: 손님이 이 상품을 원하는 수량을 반환합니다. 주문에 없으면 0입니다.
    /// </summary>
    int GetCount(Product product);

    /// <summary>
    /// en: Returns the number of units of this product that have yet to be bagged.<br/>
    /// ko: 이 상품 중 아직 봉투에 담지 않은 수량을 반환합니다.
    /// </summary>
    int GetRemaining(Product product);

    /// <summary>
    /// en: Returns the total quantity of items in the order.<br/>
    /// ko: 주문 전체의 상품 수량을 반환합니다.
    /// </summary>
    int GetTotal();

    /// <summary>
    /// en: Checks whether all items have been bagged. The customer pays and leaves once the bag is complete.<br/>
    /// ko: 모든 상품이 봉투에 담겼는지 나타냅니다. 전부 담으면 손님이 결제하고 떠납니다.
    /// </summary>
    bool IsDone();

    /// <summary>
    /// en: Removes all unbagged units of this product from the order. The customer still pays for items already bagged, and other products stay on the order. Returns false if there is nothing to remove. When no items remain to bag, the customer pays for bagged items and leaves, or leaves empty-handed if the bag is empty.<br/>
    /// ko: 이 상품 중 아직 봉투에 담지 않은 수량을 전부 주문에서 제외합니다. 이미 담은 상품은 유지되어 결제되고 다른 상품은 그대로입니다. 제외할 것이 없으면 false입니다. 더 담을 것이 없으면 손님이 결제하고 떠나며 빈 봉투라면 빈손으로 떠납니다.
    /// </summary>
    bool Remove(Product product);

    /// <summary>
    /// en: Removes all unbagged items from the order. The customer still pays for items already bagged. Returns false if there is nothing to remove. The customer pays for the bagged items and leaves, or leaves empty-handed if the bag is empty.<br/>
    /// ko: 아직 봉투에 담지 않은 모든 상품을 주문에서 제외합니다. 이미 담은 것은 유지되어 결제됩니다. 제외할 것이 없으면 false입니다. 손님은 봉투의 상품을 결제하고 떠나며 봉투가 비었으면 빈손으로 떠납니다.
    /// </summary>
    bool RemoveRemaining();
}

/// <summary>
/// en: Represents a store tile. Its members are unspecified in the three API documents.<br/>
/// ko: 매장 타일을 나타냅니다. 세 API 문서에는 이 타입의 멤버가 정의되어 있지 않습니다.
/// </summary>
public interface Cell
{
    int GetX();
    int GetY();
}

/// <summary>
/// en: Represents the product display, table, shelf, or refrigerator in front of the robot. Obtain it with Robot.GetShelf(). Use the robot&apos;s Pick and PutOnShelf methods to pick up or place products.<br/>
/// ko: 로봇 앞의 상품 진열대, 탁자, 선반 또는 냉장고를 나타냅니다. Robot.GetShelf()로 가져오며, 상품을 집거나 놓는 동작은 로봇의 Pick과 PutOnShelf로 수행합니다.
/// </summary>
public interface Shelf
{
    /// <summary>
    /// en: Returns the product assigned to this display. The display accepts only that product.<br/>
    /// ko: 이 진열대에 놓이는 상품을 반환합니다. 해당 상품만 놓을 수 있습니다.
    /// </summary>
    Product GetProduct();

    /// <summary>
    /// en: Returns the current number of items on the display. The robot must face the display from a valid pickup tile, or the call raises an error. Use Store.GetStock(x, y) to check stock remotely.<br/>
    /// ko: 현재 진열대의 상품 수를 반환합니다. 로봇이 이 진열대의 상품을 집을 위치에서 진열대를 바라보고 있어야 하며, 아니면 오류입니다. 멀리 있는 진열대의 재고는 Store.GetStock(x, y)로 확인합니다.
    /// </summary>
    int GetCount();

    /// <summary>
    /// en: Returns the number of items the display can hold when full. This is independent of the robot&apos;s carrying capacity.<br/>
    /// ko: 진열대가 가득 찼을 때의 상품 수를 반환합니다. 로봇의 운반 용량과는 다릅니다.
    /// </summary>
    int GetCapacity();

    /// <summary>
    /// en: Checks whether the display is full. The robot must face the display from a valid pickup tile, or the call raises an error.<br/>
    /// ko: 진열대가 가득 차 상품을 더 놓을 수 없는지 나타냅니다. 로봇이 이 진열대의 상품을 집을 위치에서 진열대를 바라보고 있어야 하며, 아니면 오류입니다.
    /// </summary>
    bool IsFull();

    /// <summary>
    /// en: Checks whether the display is empty. The robot must face the display from a valid pickup tile, or the call raises an error.<br/>
    /// ko: 진열대가 비어 집을 상품이 없는지 나타냅니다. 로봇이 이 진열대의 상품을 집을 위치에서 진열대를 바라보고 있어야 하며, 아니면 오류입니다.
    /// </summary>
    bool IsEmpty();
}

/// <summary>
/// en: Represents a customer. The three API documents provide only partial information about its members and signatures.<br/>
/// ko: 손님을 나타냅니다. 세 API 문서에는 이 타입의 전체 멤버와 시그니처가 정의되어 있지 않습니다.
/// </summary>
public interface Customer
{
    bool IsAdult();
}

/// <summary>
/// en: Represents the kind of object on a store tile. Large objects return the same value on multiple tiles.<br/>
/// ko: 매장 타일에 놓인 물체의 종류를 나타냅니다. 큰 물체는 여러 타일에서 같은 값을 반환합니다.
/// </summary>
public enum Entity
{
    /// <summary>
    /// en: Bread shelf<br/>
    /// ko: 빵 진열대
    /// </summary>
    BreadShelf,
    /// <summary>
    /// en: Register screen<br/>
    /// ko: 계산대 화면
    /// </summary>
    Register,
    /// <summary>
    /// en: Soda refrigerator<br/>
    /// ko: 음료 냉장고
    /// </summary>
    Fridge,
    /// <summary>
    /// en: Pumpkin crate<br/>
    /// ko: 호박 상자
    /// </summary>
    PumpkinTable,
    /// <summary>
    /// en: Potted plant<br/>
    /// ko: 화분
    /// </summary>
    Plant,
    /// <summary>
    /// en: Stack of boxes<br/>
    /// ko: 상자 더미
    /// </summary>
    Boxes,
    /// <summary>
    /// en: Flower<br/>
    /// ko: 꽃
    /// </summary>
    Flower,
    /// <summary>
    /// en: Tomato stand<br/>
    /// ko: 토마토 판매대
    /// </summary>
    TomatoTable,
    /// <summary>
    /// en: Beer refrigerator<br/>
    /// ko: 맥주 냉장고
    /// </summary>
    BeerFridge,
    /// <summary>
    /// en: Cigarette stand<br/>
    /// ko: 담배 진열대
    /// </summary>
    CigaretteStand,
    /// <summary>
    /// en: Wine stand<br/>
    /// ko: 와인 진열대
    /// </summary>
    WineStand,
    /// <summary>
    /// en: Milk stand<br/>
    /// ko: 우유 진열대
    /// </summary>
    MilkStand,
    /// <summary>
    /// en: Tulip counter<br/>
    /// ko: 튤립 판매대
    /// </summary>
    TulipCounter,
    /// <summary>
    /// en: Honey stall<br/>
    /// ko: 꿀 가판대
    /// </summary>
    HoneyStall,
    /// <summary>
    /// en: Watermelon table<br/>
    /// ko: 수박 판매대
    /// </summary>
    WatermelonTable,
    /// <summary>
    /// en: Tangerine table<br/>
    /// ko: 귤 판매대
    /// </summary>
    TangerineTable,
    /// <summary>
    /// en: Strawberry stand<br/>
    /// ko: 딸기 진열대
    /// </summary>
    StrawberryStand,
    /// <summary>
    /// en: Easter cake table<br/>
    /// ko: 부활절 케이크 판매대
    /// </summary>
    EasterTable,
    /// <summary>
    /// en: Fireworks stand<br/>
    /// ko: 불꽃놀이 진열대
    /// </summary>
    FireworksStand,
    /// <summary>
    /// en: Christmas tree stand<br/>
    /// ko: 크리스마스트리 진열대
    /// </summary>
    TreeStand,
    /// <summary>
    /// en: Signboard<br/>
    /// ko: 입간판
    /// </summary>
    SignBoard,
    /// <summary>
    /// en: Palm tree<br/>
    /// ko: 야자수
    /// </summary>
    PalmTree,
    /// <summary>
    /// en: Fan palm<br/>
    /// ko: 부채야자
    /// </summary>
    FanPalm,
    /// <summary>
    /// en: Fern (internal type name Monstera)<br/>
    /// ko: 고사리 (내부 타입명: Monstera)
    /// </summary>
    Monstera,
    /// <summary>
    /// en: Dracaena<br/>
    /// ko: 드라세나
    /// </summary>
    Dracaena,
    /// <summary>
    /// en: Refrigerated steak display<br/>
    /// ko: 스테이크 냉장 진열대
    /// </summary>
    MeatFridge,
    /// <summary>
    /// en: Refrigerated truffle display<br/>
    /// ko: 트러플 냉장 진열대
    /// </summary>
    TruffleFridge,
    /// <summary>
    /// en: Refrigerated caviar display<br/>
    /// ko: 캐비아 냉장 진열대
    /// </summary>
    CaviarFridge,
    /// <summary>
    /// en: Refrigerated lobster display<br/>
    /// ko: 바닷가재 냉장 진열대
    /// </summary>
    LobsterFridge,
    /// <summary>
    /// en: Chocolate vending machine<br/>
    /// ko: 초콜릿 자동판매기
    /// </summary>
    VendingMachine,
    /// <summary>
    /// en: Popcorn machine<br/>
    /// ko: 팝콘 기계
    /// </summary>
    PopcornMachine,
    /// <summary>
    /// en: Coffee machine<br/>
    /// ko: 커피 머신
    /// </summary>
    CoffeeMachine,
    /// <summary>
    /// en: Decorative Christmas tree<br/>
    /// ko: 장식용 크리스마스트리 (장식물)
    /// </summary>
    ChristmasTree,
    /// <summary>
    /// en: Ice cream counter<br/>
    /// ko: 아이스크림 판매대
    /// </summary>
    IceCreamCounter,
    /// <summary>
    /// en: Jam table<br/>
    /// ko: 잼 판매대
    /// </summary>
    JamTable,
    /// <summary>
    /// en: Fertilizer table<br/>
    /// ko: 비료 판매대
    /// </summary>
    FertilizerTable,
    /// <summary>
    /// en: Mask stand<br/>
    /// ko: 가면 진열대
    /// </summary>
    MaskStand,
    /// <summary>
    /// en: Premium whisky<br/>
    /// ko: 프리미엄 위스키
    /// </summary>
    WhiskyCabinet,
    /// <summary>
    /// en: Elite cognac<br/>
    /// ko: 최고급 코냑
    /// </summary>
    CognacCabinet,
    /// <summary>
    /// en: Aquarium<br/>
    /// ko: 수족관
    /// </summary>
    Aquarium,
    /// <summary>
    /// en: Water cooler and heater<br/>
    /// ko: 냉온수기
    /// </summary>
    WaterCooler,
    /// <summary>
    /// en: Balloons<br/>
    /// ko: 풍선
    /// </summary>
    Balloons,
    /// <summary>
    /// en: Fortune wheel<br/>
    /// ko: 행운의 룰렛
    /// </summary>
    FortuneWheel,
    /// <summary>
    /// en: Daisies<br/>
    /// ko: 데이지
    /// </summary>
    Daisies,
    /// <summary>
    /// en: Bag on the second register tile<br/>
    /// ko: 계산대의 두 번째 타일인 봉투
    /// </summary>
    Bag,
}
public enum Season
{
    Summer,
    Autumn,
    Winter,
    Spring,
}

/// <summary>
/// en: Represents a product sold in the store. Each static member refers to the corresponding product object.<br/>
/// ko: 매장에서 취급하는 상품입니다. 각 정적 멤버는 해당 상품 객체를 나타냅니다.
/// </summary>
public interface Product
{
    /// <summary>
    /// en: Checks whether this product is alcoholic.<br/>
    /// ko: 이 상품이 주류인지 나타냅니다.
    /// </summary>
    bool IsAlcohol();
    /// <summary>
    /// en: Checks whether this product is restricted to adults. Alcohol and cigarettes are restricted.<br/>
    /// ko: 미성년자에게 판매할 수 없는 상품인지 나타냅니다. 주류와 담배가 해당합니다.
    /// </summary>
    bool IsAdultsOnly();
    /// <summary>
    /// en: Checks whether this is a premium product, such as steak or truffles.<br/>
    /// ko: 스테이크나 트러플 같은 프리미엄 상품인지 나타냅니다.
    /// </summary>
    bool IsPremium();
    /// <summary>
    /// en: Checks whether this product is sold through a vending machine.<br/>
    /// ko: 자판기에서 판매하는 상품인지 나타냅니다.
    /// </summary>
    bool IsVending();
    /// <summary>
    /// en: Checks whether the product has an unlimited supply and needs no restocking, as with coffee.<br/>
    /// ko: 커피처럼 무한 공급되어 재고 보충이 필요 없는 상품인지 나타냅니다.
    /// </summary>
    bool IsInfinite();
    /// <summary>
    /// en: Checks whether this is an elite product, such as caviar or lobster.<br/>
    /// ko: 캐비아나 바닷가재 같은 최고급 상품인지 나타냅니다.
    /// </summary>
    bool IsElite();
    /// <summary>
    /// en: Returns the product&apos;s base selling price. The actual selling price includes the store multiplier.<br/>
    /// ko: 상품의 기본 판매 가격을 반환합니다. 매장 배율이 적용된 실제 판매 금액과는 다릅니다.
    /// </summary>
    int GetPrice();
    /// <summary>
    /// en: Returns the product name in the current game language.<br/>
    /// ko: 게임 언어로 표시되는 상품 이름을 반환합니다.
    /// </summary>
    string GetName();
    /// <summary>
    /// en: Returns the kind of object on which this product is displayed.<br/>
    /// ko: 이 상품이 진열되는 물체의 종류를 반환합니다.
    /// </summary>
    Entity GetRack();
    /// <summary>
    /// en: Returns the season when this product can be ordered, or null if available year-round.<br/>
    /// ko: 주문 가능한 계절을 반환합니다. 사계절 상품이면 null입니다.
    /// </summary>
    Season? GetSeason();
    /// <summary>
    /// en: Checks whether the product can be ordered in the current season.<br/>
    /// ko: 현재 계절에 주문할 수 있는 상품인지 나타냅니다.
    /// </summary>
    bool IsInSeason();

    /// <summary>
    /// en: Tomato.<br/>
    /// ko: 토마토.
    /// </summary>
    static Product Tomato;
    /// <summary>
    /// en: Pumpkin.<br/>
    /// ko: 호박.
    /// </summary>
    static Product Pumpkin;
    /// <summary>
    /// en: Bread.<br/>
    /// ko: 빵.
    /// </summary>
    static Product Bread;
    /// <summary>
    /// en: Soda.<br/>
    /// ko: 청량음료.
    /// </summary>
    static Product Soda;
    /// <summary>
    /// en: Beer. An adults-only alcoholic product.<br/>
    /// ko: 맥주. 성인 전용 주류입니다.
    /// </summary>
    static Product Beer;
    /// <summary>
    /// en: Cigarettes. An adults-only product.<br/>
    /// ko: 담배. 성인 전용 상품입니다.
    /// </summary>
    static Product Cigarettes;
    /// <summary>
    /// en: Wine. An adults-only alcoholic product.<br/>
    /// ko: 와인. 성인 전용 주류입니다.
    /// </summary>
    static Product Wine;
    /// <summary>
    /// en: Milk.<br/>
    /// ko: 우유.
    /// </summary>
    static Product Milk;
    /// <summary>
    /// en: Tulips. Available for delivery only in spring.<br/>
    /// ko: 튤립. 봄에만 배송 주문할 수 있습니다.
    /// </summary>
    static Product Tulips;
    /// <summary>
    /// en: Honey. Available for delivery only in autumn.<br/>
    /// ko: 꿀. 가을에만 배송 주문할 수 있습니다.
    /// </summary>
    static Product Honey;
    /// <summary>
    /// en: Watermelon. Available for delivery only in summer.<br/>
    /// ko: 수박. 여름에만 배송 주문할 수 있습니다.
    /// </summary>
    static Product Watermelon;
    /// <summary>
    /// en: Tangerine. Available for delivery only in winter.<br/>
    /// ko: 귤. 겨울에만 배송 주문할 수 있습니다.
    /// </summary>
    static Product Tangerine;
    /// <summary>
    /// en: Strawberries. Available for delivery only in summer.<br/>
    /// ko: 딸기. 여름에만 배송 주문할 수 있습니다.
    /// </summary>
    static Product Strawberry;
    /// <summary>
    /// en: Easter cake. Available for delivery only in spring.<br/>
    /// ko: 부활절 케이크. 봄에만 배송 주문할 수 있습니다.
    /// </summary>
    static Product Eastercake;
    /// <summary>
    /// en: Fireworks. Available for delivery only in winter.<br/>
    /// ko: 불꽃놀이. 겨울에만 배송 주문할 수 있습니다.
    /// </summary>
    static Product Fireworks;
    /// <summary>
    /// en: Christmas tree for sale. Available for delivery only in winter.<br/>
    /// ko: 판매용 크리스마스트리. 겨울에만 배송 주문할 수 있습니다.
    /// </summary>
    static Product Tree;
    /// <summary>
    /// en: Marbled steak. A premium product.<br/>
    /// ko: 마블링 스테이크. 프리미엄 상품입니다.
    /// </summary>
    static Product Steak;
    /// <summary>
    /// en: Truffle. A premium product.<br/>
    /// ko: 트러플. 프리미엄 상품입니다.
    /// </summary>
    static Product Truffle;
    /// <summary>
    /// en: Black caviar. An elite product.<br/>
    /// ko: 블랙 캐비아. 최고급 상품입니다.
    /// </summary>
    static Product Caviar;
    /// <summary>
    /// en: Lobster. An elite product.<br/>
    /// ko: 바닷가재. 최고급 상품입니다.
    /// </summary>
    static Product Lobster;
    /// <summary>
    /// en: Chocolate. Sold from a vending machine.<br/>
    /// ko: 초콜릿. 자판기에서 판매합니다.
    /// </summary>
    static Product Chocolate;
    /// <summary>
    /// en: Popcorn. Sold from a vending machine.<br/>
    /// ko: 팝콘. 자판기에서 판매합니다.
    /// </summary>
    static Product Popcorn;
    /// <summary>
    /// en: Coffee. The coffee machine has an unlimited supply and needs no restocking.<br/>
    /// ko: 커피. 커피 머신에서 무한 공급되어 보충할 필요가 없습니다.
    /// </summary>
    static Product Coffee;
    /// <summary>
    /// en: Ice cream. Available for delivery only in summer.<br/>
    /// ko: 아이스크림. 여름에만 배송 주문할 수 있습니다.
    /// </summary>
    static Product Icecream;
    /// <summary>
    /// en: Jam. Available for delivery only in autumn.<br/>
    /// ko: 잼. 가을에만 배송 주문할 수 있습니다.
    /// </summary>
    static Product Jam;
    /// <summary>
    /// en: Fertilizer. Available for delivery only in spring.<br/>
    /// ko: 비료. 봄에만 배송 주문할 수 있습니다.
    /// </summary>
    static Product Fertilizer;
    /// <summary>
    /// en: Mask. Available for delivery only in autumn.<br/>
    /// ko: 가면. 가을에만 배송 주문할 수 있습니다.
    /// </summary>
    static Product Mask;
    /// <summary>
    /// en: Whisky. A premium, adults-only alcoholic product.<br/>
    /// ko: 위스키. 성인 전용 주류이며 프리미엄 상품입니다.
    /// </summary>
    static Product Whisky;
    /// <summary>
    /// en: Cognac. An elite, adults-only alcoholic product.<br/>
    /// ko: 코냑. 성인 전용 주류이며 최고급 상품입니다.
    /// </summary>
    static Product Cognac;
}

public enum Direction
{
    Up,
    Down,
    Left,
    Right,
}

public static Robot robot;
public static Store store;
