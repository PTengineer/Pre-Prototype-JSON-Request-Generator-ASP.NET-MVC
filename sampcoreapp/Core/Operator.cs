using System.Text.RegularExpressions;
using System.Text.Json.Nodes;

// Operate on and parse the inputed JSON data


namespace AppTools.Core;

public class Operator {

    /* 
        Find a nested complex object matching user input name value
        by iterating through JSON data
        Return the path of complex object
    */



    /* 
        read and analyze either pasted JSON content or uploaded file
        Find out which key is complex obj containing array to be expanded, 
        use the last dim in array then send it to the expander,
        the returned array will overwrite the previous array
    */
 
    // Retrieve keys from JSON string utilizing JsonNode

    // Use identified key and modify key values utlizing System.Text.Json
}