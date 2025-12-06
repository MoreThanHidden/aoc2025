namespace aoc2025;

public static class Day2
{
    public static void Part1()
    {
        string input = File.ReadAllText("Day2.txt");
        List<string> list = input.Split(',').ToList();
              
       long pass = 0;
       
       // For each range in the list
       foreach (string range in list)
       {
              // Split the range into start and end
              string[] parts = range.Split('-');
              long start = long.Parse(parts[0]);
              long end = long.Parse(parts[1]);
              
              // Iterate through each number in the range
              for (long i = start; i <= end; i++)
              {
                string numStr = i.ToString();

                // Check for equal two halves (only when length is even)
                bool duplicate = false;
                if (numStr.Length % 2 == 0)
                {
                    int half = numStr.Length / 2;
                    // compare first half to second half
                    duplicate = numStr.Substring(0, half) == numStr.Substring(half, half);
                }

                // If condition is met, increment the count
                if (duplicate)
                {
                    pass += i;
                    Console.WriteLine(numStr);
                }
              }
       }
       
       Console.WriteLine($"Password is: {pass}");
       
    }
    

    public static void Part2()
    {
        string input = File.ReadAllText("Day2.txt");
        List<string> list = input.Split(',').ToList();
              
        long pass = 0;
       
        // For each range in the list
        foreach (string range in list)
        {
            // Split the range into start and end
            string[] parts = range.Split('-');
            long start = long.Parse(parts[0]);
            long end = long.Parse(parts[1]);
              
            // Iterate through each number in the range
            for (long i = start; i <= end; i++)
            {
                string numStr = i.ToString();
                // Try splitting the string into N equal parts (N >= 2) and check that all parts are identical
                for (int partsCount = 2; partsCount <= numStr.Length; partsCount += 1)
                {
                    // If length is not divisible by partsCount, skip
                    if (numStr.Length % partsCount != 0)
                        continue;

                    // Get the length of each part
                    int partLen = numStr.Length / partsCount;

                    // Check if all parts are equal
                    string block = numStr.Substring(0, partLen);
                    bool allEqual = true;
                    
                    // Compare each part to the first part
                    for (int k = 1; k < partsCount; k++)
                    {
                        // If any part is not equal, set allEqual to false and break
                        if (numStr.Substring(k * partLen, partLen) != block)
                        {
                            allEqual = false;
                            break;
                        }
                    }

                    // If all parts are equal, increment the count and break
                    if (allEqual)
                    {
                        pass += i;
                        Console.WriteLine(numStr);
                        break;
                    }
                }
            }
        }
       
        Console.WriteLine($"Password is: {pass}");
       
    }
}