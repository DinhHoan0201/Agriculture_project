using Newtonsoft.Json;

namespace Agriculture_Web.Models;

public class M_ProductDetaiModel
{   public string name { get; set; }
    public string detail { get; set; }
    [JsonProperty("imageObj")]
    public  ImageDetailsObj  ImageDetailsObj{ get; set; }
    
}

public class ImageDetailsObj
{
    public string relativeUrl { get; set; }
}