<Query Kind="Program">
  <Namespace>System.Threading.Tasks</Namespace>
</Query>

#load "../basecode"
#load "./Node"

void Main()
{
    store = new TestStore();
    var graph = Graph.Create(store.GetWidth(), store.GetHeight());
    graph.ToGridString().DumpTell();
}


class TestStore : Store
{
    public int GetWidth() => 20;
    public int GetHeight() => 19;
    public int GetGarageX() => 2;
    public int GetGarageY() => GetHeight() - 1;
    public bool IsFree(int x, int y) => true;

    public List<Cell> FindAll(Entity entity) => throw new NotImplementedException();
    public bool CallDelivery(List<Product> goods) => throw new NotImplementedException();
    public Cell Find(Entity entity) => throw new NotImplementedException();
    public int GetBuyPrice(Product product) => throw new NotImplementedException();
    public Cell GetCashierCell(int x, int y) => throw new NotImplementedException();
    public int GetDay() => throw new NotImplementedException();
    public Entity? GetEntity(int x, int y) => throw new NotImplementedException();
    public Direction GetGarageSide() => throw new NotImplementedException();
    public int GetHour() => throw new NotImplementedException();
    public int GetMinute() => throw new NotImplementedException();
    public int GetMoney() => throw new NotImplementedException();
    public Cell GetPackerCell(int x, int y) => throw new NotImplementedException();
    public List<Direction> GetPickupDirections(int x, int y, Product product) => throw new NotImplementedException();
    public int GetRegisterNumber(int x, int y) => throw new NotImplementedException();
    public Direction? GetRegisterSide(int x, int y) => throw new NotImplementedException();
    public int GetRemaining(Product product) => throw new NotImplementedException();
    public Season GetSeason() => throw new NotImplementedException();
    public int GetStock(int x, int y) => throw new NotImplementedException();
    public int GetTruckCapacity() => throw new NotImplementedException();
    public Customer GetWaitingCustomer() => throw new NotImplementedException();
    public bool IsTruckAway() => throw new NotImplementedException();
    public bool IsTruckHere() => throw new NotImplementedException();
    public bool SendTruckAway() => throw new NotImplementedException();
}
