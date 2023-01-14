using System.ComponentModel.DataAnnotations;

namespace AppTools.Models;
public class JSONinpt {
// Simple model for JSON string input
    
    // Adjust for expected JSON length 2097152 
    // Unecessary to validate JSON characters via regex, if it parses it passes
    //[RegularExpression(@"^[A-Z]+[a-zA-Z0-9.\s-]*$")]
    [StringLength(1000000)]
    public string PasteJSON {get; set; } = string.Empty;
    
    // Add an array, list, or boolean to represent the 'how input' flag. DEF, PST, UPL or 0 1 2 ?
}
