// This will contain the various pieces to iterate elements and values parsed from an input file


namespace AppTools.Core;

public class Expander {


    // Retrieves the initial value to be iterated by defined amount of times
    public void IterateValue(int howmany, long startvalue)
    {
        /* Input a value, manipulate value, output several values
        Fix the for loop so it increments the array value */
        long[] vals = new long[howmany];
        Console.WriteLine("Length is " + vals.Length); //test

        for (int i = 0; i < (howmany); i++) {
                       
            // increse array value by 1 each loop
            vals[i] = ++startvalue;
            
            //Console.WriteLine(vals[i]); //test
        }
        
        //Array.ForEach(vals, Console.WriteLine);
        Console.Write($" ==> { string.Join(", ", vals)}");

        //int lastUsed =  // Last used value in array

    }

    // Maybe something else?
}

