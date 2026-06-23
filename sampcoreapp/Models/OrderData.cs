using System.ComponentModel.DataAnnotations;

namespace AppTools.Models;
public class OrderData {
// Order Data a name, ID, expiration date, lot no, sequence, code
    
    [Required, Range(1, 99999)]
    public int NumCount {get; set; } = 1;
    
    [Range(1, 9999999999)]
    public long SeqNoValue {get; set; } = 1;

    [RegularExpression(@"^[A-Z]+[a-zA-Z0-9.\s-]*$")]
    [StringLength(50)]
    public string IDValue {get; set; } = string.Empty;
    
}
