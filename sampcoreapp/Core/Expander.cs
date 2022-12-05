using System.Text.RegularExpressions;

// Iterate various number or string values from input file, store last value to a file


namespace AppTools.Core;

public class Expander {


    // Retrieves the initial value to be iterated by defined amount of times
    public void IterateValue(int howmany, long startvalue)
    {
        long[] vals = new long[howmany];
        Console.WriteLine("Length is " + vals.Length); //test

        for (int i = 0; i < (howmany); i++) {
            vals[i] = ++startvalue;

        }
        
        //Array.ForEach(vals, Console.WriteLine);
        Console.WriteLine($" ==> { string.Join(", ", vals)}"); //test

        //int lastUsed =  // Last used value in array

    }

    // Iterates the numeric end section of a string by a defined amount of times
    public void NextAlphNum(int howmany, string startvalue)
    {
        string[] aVals = new string[howmany];

        for (int i = 0; i < (howmany); i++) {
            aVals[i] = Regex.Replace(startvalue, "[0-9]+$", match => (long.Parse(match.Value) + (i+1)).ToString($"D{match.Length}"));;
            
        }        
        
        Console.WriteLine($" ==> { string.Join(", ", aVals)}"); //test
        Console.WriteLine($"Last value: {aVals[howmany-1]}");//print last value

        //generate next in sequence from input
        // Regex.Replace(startvalue, "[0-9]+$", match => (long.Parse(match.Value) + 1).ToString($"D{match.Length}"));

    }
    
}

