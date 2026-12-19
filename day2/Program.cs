using System;
using Program;

namespace day2
{
  internal class Program
  {
    static void Main(string[] args)
    {
      //1. initialize important variables
      int programLength = -1;
      int totalDistance = 0;
      List<char> programList = new List<char>();

      //2. read the program
      programLength = readProgram("./data/data.txt", programList);

      Waypoint wp = new Waypoint();
      wp.sayHello();
      //3. iterate
      programList.ForEach(nextWaypoint => totalDistance += wp.move(nextWaypoint));

      Console.WriteLine("Total distance moved: " + totalDistance);
    }

    static int readProgram(string programFilename, List<char> programArray)
    {
      //Initialize variables
      String? line = null;
      int programLen = -2;

      //Try to read the program string out of the file
      try
      {
        StreamReader sr = new StreamReader(programFilename);
        line = sr.ReadLine();
        sr.Close();
      }
      catch(Exception e)
      {
        Console.WriteLine("Exception: "  + e.Message);
      }

      //Get the length and iterate over the string
      //if program is null, return -2
      if (line is not null) programLen = line.Length;
      else return programLen;

      foreach (var (index, c) in line.Index())
      {
        Console.WriteLine($"Index {index}: {c}");
        programArray.Add(c);
      }
      return programLen;
    }
  }

  public class waypoints
  {

  }
}
