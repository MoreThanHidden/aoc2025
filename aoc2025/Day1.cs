namespace aoc2025;

public static class Day1
{
    public static void Part1()
    {
        int currentPos = 50;
        int actualPass = 0;
        
        // Read all lines from the input file
        string[] lines = File.ReadAllLines("Day1.txt");
        
        foreach (string line in lines)
        {
            //First Char is L or R
            char direction = line[0];
            //The rest is the number of steps
            int steps = int.Parse(line.Substring(1));
            
            // Wrap position using modulo 100 and ensure positive result
            int delta = direction == 'R' ? steps : -steps;
            currentPos = ((currentPos + delta) % 100 + 100) % 100;
            
            // Print current position
            Console.WriteLine($"{currentPos}");

            // Check if we are at position 0
            if (currentPos == 0)
            {
                // Increment actual password count
                actualPass++;
            }
        }
        
        // Print the final actual password count
        Console.WriteLine($"Actual Password: {actualPass}");
    }
    
    
    public static void Part2()
    {
        int currentPos = 50;
        int actualPass = 0;
        
        // Read all lines from the input file
        string[] lines = File.ReadAllLines("Day1.txt");
        
       
        foreach (string line in lines)
        {
            // Store previous position
            int prevPos = currentPos;
            
            //First Char is L or R
            char direction = line[0];
            
            //The rest is the number of steps
            int steps = int.Parse(line.Substring(1));
            
            // Calculate delta based on direction
            int delta = direction == 'R' ? steps : -steps;

            // Update current position
            currentPos = ((prevPos + delta) % 100 + 100) % 100;

            // Absolute value of steps
            int absSteps = Math.Abs(delta);

            // Determine how many steps until the next hit of position 0
            int firstStepToZero = delta switch
            {
                // Moving right
                > 0 => prevPos == 0 ? 100 : 100 - prevPos,
                // Moving left
                < 0 => prevPos == 0 ? 100 : prevPos,
                // No movement
                _ => int.MaxValue
            };

            // Calculate how many times we pass position 0
            int passes = (absSteps < firstStepToZero) ? 0 : 1 + (absSteps - firstStepToZero) / 100;

            // Update actual password count
            actualPass += passes;

            Console.WriteLine($"{line} = {currentPos} (passed {passes} times)");
        }
        
        Console.WriteLine($"Actual Password: {actualPass}");
    }
}