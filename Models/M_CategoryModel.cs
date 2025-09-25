using Newtonsoft.Json;

namespace Agriculture_Web.Models;

public class M_CategoryModel
{
     
        public int id { get; set; }
        public int parentId { get; set; }
        public string name { get; set; }
        public string remark { get; set; }
        [JsonProperty("imageObj")]
        public ImageNewObj ImageObj { get; set; }
        [JsonProperty("childMenu")]
        public List<M_CategoryModel> ChildMenu { get; set; }
}

public class ImageNewObj
{
        public string relativeUrl { get; set; }
}
