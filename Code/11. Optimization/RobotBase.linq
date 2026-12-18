<Query Kind="Program">
  <Namespace>System.Threading.Tasks</Namespace>
</Query>

#load "../basecode"
#load "./Types"
#load "./ShelfGroup"
#load "./StoreMap"
#load "./PathManager"

abstract class RobotBase
{
    protected IStoreMap _map;
    protected IPathManager _path;
    protected MyCell CurrentCell => new MyCell(robot.GetX(), robot.GetY());
    protected bool IsFull => robot.GetLoad() >= robot.GetCapacity();

    public RobotBase(IStoreMap map, IPathManager pathManager)
    {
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
    /// en: Moves to the destination. Returns false if there is no path.<br/>
    /// ko: 목적지로 간다. 경로가 없으면 false를 반환한다.
    /// </summary>
    protected bool Goto(MyCell target)
    {
        var start = CurrentCell;
        if (start.Equal(target))
            return true;

        if (Math.Abs(start.X - target.X) + Math.Abs(start.Y - target.Y) == 1)
        {
            MoveToAdjacent(start, target);
            return true;
        }

        var shortestPath = _path.GetPath(start, target);
        if (shortestPath.Length == 0)
            return false;

        // en: The first cell in the path is the current position.
        // ko: 경로의 첫 셀은 현재 위치다.
        for (var i = 1; i < shortestPath.Length; i++)
            MoveToAdjacent(shortestPath[i - 1], shortestPath[i]);

        return true;
    }

    private void MoveToAdjacent(MyCell from, MyCell to)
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

        while (!robot.CanMove(direction) || !robot.Move(direction))
        {
        }
    }
}

