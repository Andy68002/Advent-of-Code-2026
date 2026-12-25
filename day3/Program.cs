namespace day3;

class Program
{
    static void Main(string[] args)
    {

      FOREST forest = new FOREST("./input/input.txt");
      int totalGridsFound = 0;
      Console.WriteLine("Forest length: " + forest.forestLength);
      forest.printGrid();
      for (int i = 2; i <= forest.forestLength; i++)
      {
        Console.WriteLine("Checking grid size of: " + i);
        totalGridsFound += forest.checkGrid(i);
      }
      Console.WriteLine("Total grids found: " + totalGridsFound);
    }
}
