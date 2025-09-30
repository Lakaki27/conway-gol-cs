class Program
{
    private static int[][] lifeMap = []; private static int height; private static int width; static void Main()
    {
        height = 40;
        width = 100;
        lifeMap = GenerateEmptyMap(height, width);

        // Square
        AddAlive(0, 0);
        AddAlive(0, 1);
        AddAlive(1, 0);
        AddAlive(1, 1);

        // Beehive
        AddAlive(6, 0);
        AddAlive(7, 0);
        AddAlive(5, 1);
        AddAlive(8, 1);
        AddAlive(6, 2);
        AddAlive(7, 2);

        // Glider
        AddAlive(10, 4);
        AddAlive(12, 4);
        AddAlive(12, 5);
        AddAlive(12, 6);
        AddAlive(11, 6);

        int genSpeed = 100;

        while (true)
        {
            Console.Clear();
            PrintGen();
            Evolve();
            Thread.Sleep(genSpeed);
        }
    }

    static void AddAlive(int x, int y)
    {
        if (y >= 0 && y < height && x >= 0 && x < width)
            lifeMap[y][x] = 1;
    }

    static int[][] GenerateEmptyMap(int h, int w)
    {
        int[][] map = new int[h][];
        for (int i = 0; i < h; i++)
        {
            map[i] = new int[w];
        }
        return map;
    }

    static void Evolve()
    {
        int[][] newMap = GenerateEmptyMap(height, width);
        for (int x = 0; x < height; x++)
        {
            for (int y = 0; y < width; y++)
            {
                int neighbors = CountNeighborsToroidal(x, y);
                newMap[x][y] = (lifeMap[x][y] == 1 && (neighbors == 2 || neighbors == 3)) || (lifeMap[x][y] == 0 && neighbors == 3) ? 1 : 0;
            }
        }
        lifeMap = newMap;
    }

    static int CountNeighborsToroidal(int x, int y)
    {
        int count = 0;
        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                if (dx == 0 && dy == 0) continue;
                int nx = (x + dx + height) % height;
                int ny = (y + dy + width) % width;
                count += lifeMap[nx][ny];
            }
        }
        return count;
    }

    static void PrintGen()
    {
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                Console.Write(lifeMap[i][j] == 1 ? "■" : ".");
            }
            Console.WriteLine();
        }
    }
}
