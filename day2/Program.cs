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
      List<char> programMaxxing = new List<char>();

      //2. read the program
      programLength = readProgram("./data/data.txt", programList);

      //3. iterate over initial program
      Waypoint wp = new Waypoint();
      programList.ForEach(nextWaypoint => totalDistance += wp.move(nextWaypoint));
      Console.WriteLine("Distance moved using initial program: " + totalDistance);

      //4. Rearange program for maximum distance
      //Count the instances of each waypoint in the program
      optimizeProgram (programList, programMaxxing, wp);

      //5. Re-iterate over maximum length
      wp.reset();
      totalDistance = 0;  //reset total distance counter
      programMaxxing.ForEach(nextWaypoint => totalDistance += wp.move(nextWaypoint));
      Console.WriteLine("Distance moved using maxxed program: " + totalDistance);
    }

    /************************************
     *Function: readProgram
     *
     * This function reads the movement program from the 
     * input file and parses each waypoint into a list
     *
     *input: filename to input program file
     *       Char list to store the parsed program
     *
     *
     ************************************/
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
      Console.WriteLine("Initial program: " + line);
      foreach (var (index, c) in line.Index())
      {
        programArray.Add(c);
      }
      return programLen;
    }


    /************************************
     *Function: optimizeProgram
     *
     * This function takes in a parsed program list and determines the optimizedList
     * waypoint route.
     *
     *input: parsed program list
     *       list to place the optimized program
     *       waypoint object
     *
     *
     ************************************/
    static void optimizeProgram (List<char> programList, List<char> optimizedList, Waypoint wp)
    {
      int[] waypointCount = [0,0,0,0,0,0];
      char[] potentialWaypoints = ['r', 'o', 'y', 'g', 'b', 'v'];
      foreach (char c in programList)
      {
        switch(c)
        {
          case 'r':
            waypointCount[0] += 1;
            break;
          case 'o':
            waypointCount[1] += 1;
            break;
          case 'y':
            waypointCount[2] += 1;
            break;
          case 'g':
            waypointCount[3] += 1;
            break;
          case 'b':
            waypointCount[4] += 1;
            break;
          case 'v':
            waypointCount[5] += 1;
            break;
        }
      }
      //Console.WriteLine("r: " + waypointCount[0]);
      //Console.WriteLine("o: " + waypointCount[1]);
      //Console.WriteLine("y: " + waypointCount[2]);
      //Console.WriteLine("g: " + waypointCount[3]);
      //Console.WriteLine("b: " + waypointCount[4]);
      //Console.WriteLine("v: " + waypointCount[5]);
      //Now that we have the total number of each waypoint, figure out
      //what the best order will be
      for (int loop = 0; loop <= 5; loop++)
      {
        char currentWaypoint = 'r';
        char nextWaypoint = 'x';
        int nextWaypointPointer = -1;
        int nextWaypointDistance = 0;
        for (int i = 0; i <= 5; i++)
        {
          if (waypointCount[i] > 0) {
            //this waypoint is in the program, figure out if it's distance is further
            //than the current high score
            wp.reset();
            int nextPotentialDistance = wp.move(potentialWaypoints[i]);
            if (nextPotentialDistance > nextWaypointDistance)
            {
              nextWaypoint = potentialWaypoints[i];
              nextWaypointDistance = nextPotentialDistance;
              nextWaypointPointer = i;
            }
          }
        }
        //Add this waypoint to the new program
        if (nextWaypointPointer == -1) break;
        for (int j = 0; j < waypointCount[nextWaypointPointer]; j++)
        {
          optimizedList.Add(nextWaypoint);
        }
        waypointCount[nextWaypointPointer] = 0;
      }
      optimizedList.ForEach(Console.Write);
      Console.WriteLine("");

    }
  }
}
