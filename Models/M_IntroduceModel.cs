using Newtonsoft.Json;

namespace Agriculture_Web.Models;

public class M_IntroduceModel
{
    public string title { get; set; }
    public string description { get; set; }
    [JsonProperty ("categoryObj")]
    public CategoryIntroduceObj CategoryIntroduceObj { get; set; }
    [JsonProperty ("imageObj")]  
    public ImageIntroduceObj ImageIntroduceObj { get; set; }
}

public class ImageIntroduceObj
{
    public string relativeUrl { get; set; }
}

public class CategoryIntroduceObj
{
    public string name { get; set; }
}

