<Query Kind="Program">
  <Namespace>System.Threading.Tasks</Namespace>
</Query>


record MyCell(int X, int Y)
{
    public bool Equal(MyCell cell)
    {
        return X == cell.X && Y == cell.Y;
    }

    public string ToStr()
    {
        return $"({X}, {Y})";
    }
}
