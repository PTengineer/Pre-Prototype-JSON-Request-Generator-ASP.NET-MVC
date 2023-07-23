using System.ComponentModel.DataAnnotations;

namespace AppTools.Models;

public class LayerArr {
    public string[]? Layer { get; set; }
}
public class LayerObjData {
// The layer obj array to be filled by a serializer class named 'generator'
    public string? ID { get; set; }
    public string? FindMe { get; set; }
    public DateTimeOffset ExpDate { get; set; }
    public int Quantity { get; set; }
    public string[]? Complex { get; set; }
}

public class ComplexObj {
    public string? ID { get; set; }
    public int Serial { get; set; }
}