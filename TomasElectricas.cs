using System;
using System.Text;

public class TomasElectricas
{
    public static void DoIt()
    {
        string line = Console.ReadLine();
        while (line != null && line.Trim().Length == 0)
        {
            line = Console.ReadLine();
        }

        if (line == null)
        {
            return;
        }

        int testCases = int.Parse(line.Trim());
        StringBuilder output = new StringBuilder();

        for (int t = 0; t < testCases; t++)
        {
            line = Console.ReadLine();
            while (line != null && line.Trim().Length == 0)
            {
                line = Console.ReadLine();
            }

            string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int k = int.Parse(parts[0]);

            int totalDevices = 1;
            for (int i = 1; i <= k; i++)
            {
                totalDevices += int.Parse(parts[i]) - 1;
            }

            if (t > 0)
            {
                output.Append('\n');
            }

            output.Append(totalDevices);
        }

        Console.WriteLine(output.ToString());
    }
}