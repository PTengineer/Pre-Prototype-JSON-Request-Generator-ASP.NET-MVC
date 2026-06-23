using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AppTools.Models;
using AppTools.Core;
using System.Text.Json;
using System.Globalization;


namespace AppTools.Pages
{
    public class GeneratorModel : PageModel {

        [BindProperty]
        public LayerObjData LayerObjData { get; set; } = null!;

        [BindProperty]
        public GenSerialJSON GenSerialJSON { get; set; } = null!;

        public string OutputJ { get; private set; } = string.Empty;

        string jsonString = string.Empty;
        public void OnGet()
        {
            GenSerialJSON genSerialOut = new()
            {
                JGenerated = jsonString,
            };            
            ViewData["genOutJson"] = $"Get Data:\n{jsonString}";
        }

        /* */
        public IActionResult OnPostGenSerial(LayerObjData layerObjData, GenSerialJSON genSerialJSON)
        {

            if (!ModelState.IsValid)
            {
                return Page();
            }
            

            LayerObjData layerObj = new()
            {
                ID = layerObjData.ID,
                FindMe = layerObjData.FindMe,
                ExpDate = genSerialJSON.DateStr
            };

            var options = new JsonSerializerOptions 
            { 
                WriteIndented = true,
                Converters = 
                {
                    new JsonConverterDateTime(),
                    new JsonConverterString()
                }
            };

            
            string jsonString = JsonSerializer.Serialize(layerObj, options);


            GenSerialJSON genSerialOut = new()
            {
                JGenerated = jsonString
            };

            OutputJ = jsonString;

            Console.WriteLine(jsonString);
            ViewData["genOutJson"] = $"Data:\n{jsonString}"; 


            return Page();

        }
    }

}