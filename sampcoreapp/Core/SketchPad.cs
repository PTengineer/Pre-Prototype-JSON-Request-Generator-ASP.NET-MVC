using System.Text.Json.Nodes;
using System.Text.Json;

// Operate on and parse the inputed JSON data


namespace AppTools.Core;

public class SketchPad {

    /* read and analyze either pasted JSON content or uploaded file
        Find out which key is complex obj containing array to be expanded, 
        use the last dim in array then send it to the expander,
        the returned array will overwrite the previous array
    */
    static string jsonString =
@"{
  ""Date"": ""2019-08-01T00:00:00"",
  ""Temperature"": 25,
  ""Summary"": ""Hot"",
  ""DatesAvailable"": [
    ""2019-08-01T00:00:00"",
    ""2019-08-02T00:00:00""
  ],
  ""layer"": [
    {
     ""id"": ""thisone"",
     ""findme"": ""replace"",
     ""expdate"": ""2023-05-16"",
     ""quantity"": 3,
     ""complex"": [
        {
          ""id"": ""bxy3991z"",
          ""serial"": 456879
        },
        {
          ""id"": ""bxy3992z"",
          ""serial"": 456880
        },
        {
          ""id"": ""bxy3993z"",
          ""serial"": 456881
        }
      ]
    }
  ],
  ""TemperatureRanges"": {
      ""Cold"": {
          ""High"": 20,
          ""Low"": -10
      },
      ""Hot"": {
          ""High"": 60,
          ""Low"": 20
      }
  }
}
";

    


    public void ParseAnalyze()
    {

    /* 
        Find a nested complex object matching user input name value
        by iterating through JSON data, qualify the array
        Return the path of complex object
    */

/*
      string? GetCompletePath(string jsonString, string findkey)
      { 
        var searchDict = JsonSerializer.Deserialize<Dictionary<string, object>>(jsonString);

        var path = findkey;
        var currentObject = searchDict;
        // object? nextKey;

        for (object? nextKey; currentObject != null && currentObject.TryGetValue(findkey, out nextKey);)
        {
          path = string.Format("{0}.{1}", path, nextKey);
          currentObject = (Dictionary<string, object>)currentObject[(string)nextKey];
        }
        
        return path;
      }
*/
      JsonNode jsonData = JsonNode.Parse(jsonString)!;
      JsonNode rootNode = jsonData.Root;
      // Init nestNode
      JsonNode nestNode = rootNode;      
      JsonNode seekNode = jsonData["layer"]![0]!["complex"]![0]!;
      // System.Diagnostics.Debug.WriteLine((seekNode.Parent)); //test of Parent property, returns string print of parent node
      // System.Diagnostics.Debug.WriteLine(seekNode.Parent == rootNode); // true/false

      

      // JsonObject jsonObj = (JsonObject)JsonNode.Parse(jsonString)!;
      // System.Diagnostics.Debug.WriteLine(jsonObj.Parent is null);
      // foreach (var property in jsonObj)
      // {
      //   System.Diagnostics.Debug.WriteLine("something");
        
      // }

      JsonDocument document = JsonDocument.Parse(jsonString);
      JsonElement root = document.RootElement;
      string path = string.Empty;
      string? completePath = GetCompletePath(nestNode, rootNode, root, "complex", "");


    }
    public static string GetCompletePath(JsonNode nestNode, JsonNode jsonNode, JsonElement jsonElement, string findkey, string path)
    {
      // string pathBak = string.Empty;
            
      foreach (var property in jsonElement.EnumerateObject())
      {
/*         if (property.Value.ValueKind != JsonValueKind.Array) {
          break;
        } */
        if (jsonNode[property.Name] != null) { 
          if (jsonNode[property.Name]!.Parent == jsonNode) {
            path = string.Empty;
          }
        }

        else if (nestNode?.Parent == jsonNode) {
          path = string.Empty;
        }
        

        if (property.Value.ValueKind == JsonValueKind.Array && property.Name == findkey) {
          //path += string.Format(".{0}", property.Name);
          path = nestNode![findkey]!.GetPath();  //will it return path of layer or complex?
          
          return path;
          
        }
        
        if (property.Value.ValueKind == JsonValueKind.Array) {
          // string tempPath = string.Format("{0}.{1}[0]", path, property.Name);
          path += string.Format(".{0}[0]", property.Name);

          if (property.Name == findkey)
          {
            //path += string.Format(".{0}[0]", property.Name);
            path = nestNode![findkey]!.GetPath();  //will it return path of layer or complex?
            break;
          }

          JsonElement propertyEl = jsonElement.GetProperty(property.Name);
          
          if (propertyEl[0].ValueKind == JsonValueKind.Object) {
            nestNode = jsonNode[property.Name]![0]!;
            path = GetCompletePath(nestNode, jsonNode, (JsonElement)propertyEl[0], findkey, path);
            break; 
          }

/*               else 
          {
            path = string.Empty;
          } */


        }
      
      }

      return path; 
      
    }
   

}