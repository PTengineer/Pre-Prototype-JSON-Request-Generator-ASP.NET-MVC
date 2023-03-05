using System.ComponentModel.DataAnnotations;

namespace AppTools.Models;
public class JSONinpt {
// Simple model for JSON string input
    
    // Adjust for expected JSON length 2097152 
    // Unecessary to validate JSON characters via regex, if it parses it passes
    //[RegularExpression(@"^[A-Z]+[a-zA-Z0-9.\s-]*$")]
    [Required]
    [StringLength(1000000)]
    public string PasteJSON {get; set; } = string.Empty;

    [Required]
    [Display(Name="File")]
    public IFormFile FormFile {get; set; } = null!;

/* Clearly this isn't needed 
    [Display(Name="Note")]
    [StringLength(50, MinimumLength = 0)]
    public string Note {get; set; } = string.Empty;
*/

    // Add an array, list, or boolean to represent the 'how input' flag. DEF, PST, UPL or 0 1 2 ?
    // Perhaps not necessary since property doesn't apply - the how is better applied as a var field
}
