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
            
            //Console.WriteLine(vals[i]); //test
        }
        
        //Array.ForEach(vals, Console.WriteLine);
        Console.WriteLine($" ==> { string.Join(", ", vals)}");

        //int lastUsed =  // Last used value in array

    }

    // Iterates the numeric end section of a string by a defined amount of times
    public string NextAlphNum(int howmany, string startvalue)
    {
        //int i = 1;
        //new array
        string[] aVals = new string[howmany];
        
        //loop it
        for (int i = 0; i < (howmany); i++) {
            //assign to array
            aVals[i] = Regex.Replace(startvalue, "[0-9]+$", match => (long.Parse(match.Value) + (i+1)).ToString($"D{match.Length}"));;
            
        }        
        
        Console.WriteLine($" ==> { string.Join(", ", aVals)}");

        //generate next in sequence from input
        return Regex.Replace(startvalue, "[0-9]+$", match => (long.Parse(match.Value) + 1).ToString($"D{match.Length}"));

    }
    
}

