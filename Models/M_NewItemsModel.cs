namespace Agriculture_Web.Models;

public class M_NewItemsModel
{
    public int id { get; set; }
    public string title { get; set; }
    public string detail { get; set; }
    public int viewNumber { get; set; }
    public string description { get; set; }
    public categoryObj categoryObj { get; set; }
    public imageObj imageObj { get; set; }
    public DateTime timer { get; set; }
}
public class categoryObj
{
    public string name { get; set; }
    
}
public class imageObj
{
    public string relativeUrl { get; set; }
}
