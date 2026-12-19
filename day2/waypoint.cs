//waypoint.cs

namespace Program;

public class Waypoint
{
  private static readonly char[] waypoints = ['r', 'o', 'y', 'g', 'b', 'v'];
  private const int CBStart = 0;
  private const int CBEnd = 5;
  private int CBPointer = 0;  //Start on the "r"
  public void sayHello()
  {
    Console.WriteLine("Hello from the second file");
  }

  //pass in the next waypoint from the Program
  //count the number of steps to reach that waypoint
  //return that number
  public int move(char nextWaypoint)
  {
    int distance = 0;
    do
    {
      distance++;
      CBPointer++;
      if (CBPointer > CBEnd) CBPointer = CBStart;
    } while (waypoints[CBPointer] != nextWaypoint);
    return distance;
  }

}
