using System;
using System.IO;

public class FOREST
{
    public int[,] Grid { get; }
    public int forestLength;


    /// <summary> FOREST class </summary>
    /// <param name="filePath"> Path to the "forest" data file </param>
    public FOREST(string filePath)
    {
        string[] lines = null;
        try
        {
            lines = File.ReadAllLines(filePath);
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Error reading forest file: {ex.Message}");
            lines = Array.Empty<string>();
        }
        int rows = lines.Length;
        int cols = lines.Length > 0 ? lines[0].Length : 0;

        Grid = new int[rows, cols];
        forestLength = rows; //Logic assumes the length and width of forest are the same

      for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                Grid[r, c] = lines[r][c] == '#' ? 1 : 0;
            }
        }
        Console.WriteLine("Forest load complete");
    }

    /// <summary> Function to check a for a grid of trees </summary>
    /// <param name="gridSize">
    /// The size of the grid kernel which will be checked.
    /// e.x. gridSize of 3 will check if the corners of 
    /// a 3x3 grid are trees
    /// </param>
    /// <returns>
    /// Integer count of the number of grids of 
    /// gridSize which were found in the forest
    /// </returns>
    public int checkGrid(int gridSize)
    {
      //figure out how many iterations to run based
      //on the grid size and the length of the 
      //forest
      int sweepSize = (forestLength - (gridSize-1));

      int numberGridsFound = 0;
      for (int y = 0; y < sweepSize; y++)
      {
        for (int x = 0; x < sweepSize; x++)
        {
          for (int r = 0; r < (gridSize-1); r++)
          {
            //for each rotation offset, figure out if the 
            //square exists
            int topLeft     = Grid[x+r,y];
            int topRight    = Grid[x+gridSize-1,y+r];
            int bottomLeft  = Grid[x,y+(gridSize-1)-r];
            int bottomRight = Grid[x-r+gridSize-1,y+gridSize-1];
            if ((topLeft + topRight + bottomLeft + bottomRight) == 4) 
            {
            numberGridsFound++;
            Console.WriteLine("Grid found at " + x + "," + y);
            }
          }
        }
      }
      return numberGridsFound;
    }



    //For debugging purposes
    public void printGrid()
    {
        if (Grid == null)
        {
            Console.WriteLine("Grid is null.");
            return;
        }

        int rows = Grid.GetLength(0);
        int cols = Grid.GetLength(1);

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                Console.Write(Grid[r, c]);
            }
            Console.WriteLine();
        }
    }

}

