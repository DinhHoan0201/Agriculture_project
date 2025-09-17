using Newtonsoft.Json;

namespace Agriculture_Web.Models;

public class M_ProductModel
{
    [JsonProperty("id")]
    public int Id { get; set; }

    [JsonProperty("name")]
    public string Name { get; set; }

    [JsonProperty("price")]
    public float Price { get; set; }

    [JsonProperty("summaryInfo")]
    public string Description { get; set; }

    [JsonProperty("imageObj")]
    public ImageObj ImageObj { get; set; }
    
    public string Image => ImageObj?.relativeUrl;   
}

public class ImageObj
{
    [JsonProperty("relativeUrl")]
    public string relativeUrl { get; set; }

    [JsonProperty("smallUrl")]
    public string smallUrl { get; set; }

    [JsonProperty("mediumUrl")]
    public string mediumUrl { get; set; }
}