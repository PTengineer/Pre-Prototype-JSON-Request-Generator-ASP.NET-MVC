using System.Text.RegularExpressions;

// Operate on and parse the inputed JSON data


namespace AppTools.Core;

public class FWriter {
    public static async Task WritetoFile(string pasteTxt)
    {
        string pathTest = Path.GetFullPath(@"Core");
        Console.WriteLine(pathTest);//Test

        string pathRel = Path.GetRelativePath(pathTest, @"TestFile");
        Console.WriteLine(pathRel);//Test

        string filName = "pasted.json";

        string pathc = Path.Combine(pathTest, pathRel, filName);
/*
        string[] lines =
        {
            "First line", "Second line", "Third line" 
        };
*/
        await File.WriteAllTextAsync(pathc, pasteTxt);
    }

    // Save uploaded form file to physical storage
}