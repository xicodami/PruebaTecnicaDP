using System;
using System.Collections.Generic;
using System.Text;

public class DivisionesEquitativas
{
    public static void DoIt()
    {
        StringBuilder output = new StringBuilder();

        while (true)
        {
            string line = Console.ReadLine();
            while (line != null && line.Trim().Length == 0)
            {
                line = Console.ReadLine();
            }

            if (line == null)
            {
                break;
            }

            int n = int.Parse(line.Trim());
            if (n == 0)
            {
                break;
            }

            int[,] grid = new int[n, n];
            bool malformed = false;

            for (int region = 1; region <= n - 1; region++)
            {
                line = Console.ReadLine();
                while (line != null && line.Trim().Length == 0)
                {
                    line = Console.ReadLine();
                }

                if (line == null)
                {
                    malformed = true;
                    break;
                }

                string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                if ((parts.Length & 1) != 0)
                {
                    malformed = true;
                }

                for (int i = 0; i + 1 < parts.Length; i += 2)
                {
                    int r = int.Parse(parts[i]) - 1;
                    int c = int.Parse(parts[i + 1]) - 1;

                    if (r < 0 || r >= n || c < 0 || c >= n)
                    {
                        malformed = true;
                    }
                    else
                    {
                        grid[r, c] = region;
                    }
                }
            }

            bool good = !malformed;
            bool[,] visited = new bool[n, n];
            int components = 0;

            int[] dr = new int[] { -1, 1, 0, 0 };
            int[] dc = new int[] { 0, 0, -1, 1 };
            Queue<int> queue = new Queue<int>();

            if (good)
            {
                for (int r = 0; r < n && good; r++)
                {
                    for (int c = 0; c < n && good; c++)
                    {
                        if (visited[r, c])
                        {
                            continue;
                        }

                        components++;
                        int regionId = grid[r, c];
                        int size = 0;

                        visited[r, c] = true;
                        queue.Enqueue(r * n + c);

                        while (queue.Count > 0)
                        {
                            int cell = queue.Dequeue();
                            int cr = cell / n;
                            int cc = cell % n;
                            size++;

                            for (int d = 0; d < 4; d++)
                            {
                                int nr = cr + dr[d];
                                int nc = cc + dc[d];

                                if (nr >= 0 && nr < n &&
                                    nc >= 0 && nc < n &&
                                    !visited[nr, nc] &&
                                    grid[nr, nc] == regionId)
                                {
                                    visited[nr, nc] = true;
                                    queue.Enqueue(nr * n + nc);
                                }
                            }
                        }

                        if (size != n)
                        {
                            good = false;
                        }
                    }
                }

                if (components != n)
                {
                    good = false;
                }
            }

            if (output.Length > 0)
            {
                output.Append('\n');
            }

            output.Append(good ? "good" : "wrong");
        }

        if (output.Length > 0)
        {
            Console.WriteLine(output.ToString());
        }
    }
}