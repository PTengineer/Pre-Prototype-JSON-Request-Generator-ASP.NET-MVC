using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AppTools.Models;
using AppTools.Core;
using System.Text.Json;
using System.Globalization;


namespace AppTools.Pages
{
    public class GeneratorModel : PageModel {

        [BindProperty]//(SupportsGet = true)
        public LayerObjData LayerObjData { get; set; } = null!;

        [BindProperty]
        public GenSerialJSON GenSerialJSON { get; set; } = null!;

/*         [BindProperty]
        public string DateStr { get; set; } = "2055-03-13"; */
        public string OutputJ { get; private set; } = string.Empty;

        string jsonString = string.Empty;
        public void OnGet()
        {
            GenSerialJSON genSerialOut = new GenSerialJSON
            {
                JGenerated = jsonString,
                // DateStr = "2055-08-15"
            };            
            ViewData["genOutJson"] = $"Get Data:\n{jsonString}";
        }

        /* */
        public IActionResult OnPostGenSerial(LayerObjData layerObjData, GenSerialJSON genSerialJson)
        {

            if (!ModelState.IsValid)
            {
                return Page();
            }
            
            // Consider a utility function that returns empty for invalid date time or string - or 0 for integer    
            DateTime dt;
            string dtResult = string.Empty;
            string format = "yyyy-MM-dd";
            CultureInfo provider = new("en-US", true);
            // DateTime utcDate = DateTime.UtcNow;
            if (!string.IsNullOrEmpty(GenSerialJSON.DateStr))
            {
                dt = DateTime.ParseExact(GenSerialJSON.DateStr, format, provider);
                dtResult = dt.ToString(format);
            }
            else
            {
                dtResult = "";
            }


            LayerObjData layerObj = new()
            {
                ID = layerObjData.ID,
                FindMe = layerObjData.FindMe,
                // ExpDate = DateTime.Parse(GenSerialJSON.DateStr)
                ExpDate = dtResult
            };

            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(layerObj, options);

            GenSerialJSON genSerialOut = new GenSerialJSON
            {
                JGenerated = jsonString
            };

            OutputJ = jsonString;

            Console.WriteLine(jsonString);
            ViewData["genOutJson"] = $"Data:\n{jsonString}"; //appears on single line in web view

            // var GenSerial = jsonString;
/*             var GenSerOut = new GenSerialJSON();
            GenSerOut.JGenerated = string.Format("{0}", jsonString);
 */


/*             Expander testExpand = new Expander();
            testExpand.IterateValue(OrderData.NumCount, OrderData.SeqNoValue); */

/*             testExpand.NextAlphNum(OrderData.NumCount, "bx6y9845"); */

            // return RedirectToAction("Get");
            return Page();
            // return View();
        }

    }

}