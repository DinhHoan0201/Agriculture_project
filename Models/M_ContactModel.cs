namespace Agriculture_Web.Models;

public class M_ContactModel
{
    public int supplierId { get; set; }
    public string name { get; set; }
    public string email { get; set; }
    public string phone { get; set; }  
    public string title { get; set; }
    public string detail { get; set; }
    public DateTime createdAt { get; set; }
}