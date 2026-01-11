using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace felix;

public class MagicCard
{
    public string Name { get; set; } = "";
    public string Mana_Cost { get; set; } = "";
    public string Type_Line { get; set; } = "";
    
    [JsonPropertyName("image_uris")]
    public ImageUris? Image_Uris { get; set; } 
}

public class ImageUris
{
    public string Normal { get; set; } = "";
}