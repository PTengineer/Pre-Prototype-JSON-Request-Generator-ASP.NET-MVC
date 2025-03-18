using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AppTools.Models;
using AppTools.Core;
using AppTools.Utilities;

namespace AppTools.Pages
{
    public class LoaderModel : PageModel
    {
        private readonly long _fileSizeLimit;
        private readonly string[] _permittedExtensions = { ".json" };
        private readonly string _targetFilePath;

        public LoaderModel(IConfiguration config)
        {
            _fileSizeLimit = config.GetValue<long>("FileSizeLimit");

            // To save physical files to a path provided by configuration:
            _targetFilePath = Path.GetFullPath(config.GetValue<string>(@"StoredFilesPath")!);

            // To save physical files to the temporary files folder, use:
            //_targetFilePath = Path.GetTempPath();
        }

        [BindProperty]
        public JSONinpt JSONinpt { get; set; } = null!;
        public string Result { get; private set; } = string.Empty;
        public void OnGet()
        {
        }

        /* Write Pasted JSON content to "pasted.json" */
        public async Task<IActionResult> OnPostTpaste(JSONinpt jSONinpt)    
        {
            if (string.IsNullOrEmpty(JSONinpt.PasteJSON))
            {
                //ModelState.AddModelError("PasteJSON", "Please fill the PasteJSON field.");
                return Page();
            }
            
            string pasteTxt = jSONinpt.PasteJSON;
            //FWriter testWrite = new FWriter();
            await FWriter.WritetoFile(pasteTxt);

            return RedirectToAction("Get");
        }

        /* Write Uploaded JSON file to "temp.json" */
        public async Task<IActionResult> OnPostUploadAsync()
        {

            // ModelState.Remove(nameof(JSONinpt.PasteJSON));

            if (JSONinpt.FormFile == null)
            {
                Result = "Please correct the form.";
                //ModelState.AddModelError("FormFile", "Please choose file to upload.");

                return Page();
            }

            var formFileContent = 
                await FileHelper.ProcessFormFile<JSONinpt>(
                    JSONinpt.FormFile, ModelState, _permittedExtensions, 
                    _fileSizeLimit);

            if (!ModelState.IsValid)
            {
                Result = "Please correct the form.";

                return Page();
            }

            // For the file name of the uploaded file stored
            // server-side, use Path.GetRandomFileName to generate a safe
            // random file name.
            var trustedFileNameForFileStorage = Path.GetRandomFileName();
            var filePath = Path.Combine(
                _targetFilePath, trustedFileNameForFileStorage);

            // **WARNING!**
            // In the following example, the file is saved without
            // scanning the file's contents. In most production
            // scenarios, an anti-virus/anti-malware scanner API
            // is used on the file before making the file available
            // for download or for use by other systems. 
            // For more information, see the topic that accompanies 
            // this sample.

            using (var fileStream = System.IO.File.Create(filePath))
            {
                await fileStream.WriteAsync(formFileContent);

                // To work directly with a FormFile, use the following
                // instead:
                //await FileUpload.FormFile.CopyToAsync(fileStream);
            }

            /* Modify to return page() updated JSON either displayed in text block or as file download - SK */
            return RedirectToPage("./Index");
        }


        /* Populate drop-down or radio selections of properties defined in jsOps class,
        process selected properties and output an expanded JSON file */
    }
}
