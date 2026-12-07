<Query Kind="Program">
  <Namespace>System.Threading.Tasks</Namespace>
</Query>

#load "./Types"
#load "./PathManager"

void Main()
{
    var path = new PathManager();
    
    path.GetPath(new MyCell(1, 4), new MyCell(11, 7)).DumpTell();
}