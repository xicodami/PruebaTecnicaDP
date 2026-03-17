using System;
using System.Collections.Generic;
using System.Text;

public class MunecasRusas
{
    public static void DoIt()
    {
        StringBuilder output = new StringBuilder();

        while (true)
        {
            string line = Console.ReadLine();
            if (line == null)
            {
                break;
            }

            line = line.Trim();
            if (line.Length == 0)
            {
                continue;
            }

            string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (long.Parse(parts[0]) == 0)
            {
                break;
            }

            Stack<long> sizes = new Stack<long>();
            Stack<long> sums = new Stack<long>();

            bool valid = true;
            int rootCount = 0;

            for (int i = 0; i < parts.Length && valid; i++)
            {
                long value = long.Parse(parts[i]);

                if (value < 0)
                {
                    if (rootCount > 0 && sizes.Count == 0)
                    {
                        valid = false;
                        break;
                    }

                    sizes.Push(-value);
                    sums.Push(0);
                }
                else
                {
                    if (sizes.Count == 0)
                    {
                        valid = false;
                        break;
                    }

                    long currentSize = sizes.Pop();
                    long currentChildrenSum = sums.Pop();

                    if (currentSize != value || currentChildrenSum >= currentSize)
                    {
                        valid = false;
                        break;
                    }

                    if (sizes.Count > 0)
                    {
                        long parentSize = sizes.Pop();
                        long parentChildrenSum = sums.Pop();

                        parentChildrenSum += currentSize;

                        if (parentChildrenSum >= parentSize)
                        {
                            valid = false;
                            break;
                        }

                        sizes.Push(parentSize);
                        sums.Push(parentChildrenSum);
                    }
                    else
                    {
                        rootCount++;
                    }
                }
            }

            if (sizes.Count != 0 || rootCount != 1)
            {
                valid = false;
            }

            if (output.Length > 0)
            {
                output.Append('\n');
            }

            output.Append(valid ? ":-) Matrioshka!" : ":-( Try again.");
        }

        if (output.Length > 0)
        {
            Console.WriteLine(output.ToString());
        }
    }
}