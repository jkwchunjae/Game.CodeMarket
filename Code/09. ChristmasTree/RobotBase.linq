<Query Kind="Program">
  <Namespace>System.Threading.Tasks</Namespace>
</Query>

#load "../basecode"
#load "./ShelfGroup"
#load "./StoreMap"
#load "./PathManager"
#load "./StaticData"

abstract class RobotBase
{
    protected IStaticData _static;
    protected IStoreMap _map;
    protected IPathManager _path;
    protected MyCell CurrentCell => new MyCell(robot.GetX(), robot.GetY());
    protected bool IsFull => robot.GetLoad() >= robot.GetCapacity();

    public RobotBase(IStaticData staticData, IStoreMap map, IPathManager pathManager)
    {
        _static = staticData;
        _map = map;
        _path = pathManager;
    }
    protected void Turn(Direction direction)
    {
        if (robot.GetFacing() != direction)
            robot.Turn(direction);
    }
    protected bool GotoShelf(ShelfData shelf)
    {
        return Goto(shelf.Pickup[0].Position);
    }
    protected int GetCarried(Product product)
    {
        return robot.GetCarried().Count(p => p == product);
    }
    /// <summary>
    /// en: Go to the destination. Return false if it cannot be reached.<br />
    /// ko: 목적지로 간다. 못 가면 false
    /// </summary>
    protected bool Goto(MyCell target, bool canChangePath = false)
    {
        var start = CurrentCell;
        if (start.Equal(target))
            return true;

        var excepted = new List<StartEnd>();
        if (Math.Abs(start.X - target.X) + Math.Abs(start.Y - target.Y) == 1)
        {
            if (MoveToAdjacent(start, target, canChangePath))
                return true;

            excepted.Add(new StartEnd(start, target));
        }

        while (true)
        {
            var shortestPath = _path.GetPath(CurrentCell, target, excepted.ToArray());
            if (shortestPath.Length == 0)
                return false;

            // en: The first cell in the route is the current position.
            // ko: 경로의 첫 셀은 현재 위치다.
            for (var i = 1; i < shortestPath.Length; i++)
            {
                var from = shortestPath[i - 1];
                var to = shortestPath[i];
                if (MoveToAdjacent(from, to, canChangePath))
                    continue;

                excepted.Add(new StartEnd(from, to));
                break;
            }

            if (CurrentCell.Equal(target))
                return true;
        }
    }

    private bool MoveToAdjacent(MyCell from, MyCell to, bool canChangePath)
    {
        Direction direction;
        if (to.X > from.X)
            direction = Direction.Right;
        else if (to.X < from.X)
            direction = Direction.Left;
        else if (to.Y > from.Y)
            direction = Direction.Up;
        else
            direction = Direction.Down;

        while (!robot.CanMove(direction))
        {
            if (canChangePath)
                return false;
        }

        return robot.Move(direction);
    }
}

