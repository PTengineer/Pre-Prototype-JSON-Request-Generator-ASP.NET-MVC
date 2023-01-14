using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AppTools.Models;
using AppTools.Core;

namespace AppTools.Pages
{
    public class LoaderModel : PageModel
    {
        [BindProperty]
        public JSONinpt JSONinpt { get; set; } = new();
        public void OnGet()
        {
        }

        /* Write Pasted JSON content to "pasted.json" */
        public async Task<IActionResult> OnPostTpaste(JSONinpt jSONinpt)    
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            
            string pasteTxt = jSONinpt.PasteJSON;
            //FWriter testWrite = new FWriter();
            await FWriter.WritetoFile(pasteTxt);

            return RedirectToAction("Get");
        }

        /* Populate drop-down or radio selections of properties defined in jsOps class,
        process selected properties and output an expanded JSON file */
    }
}
