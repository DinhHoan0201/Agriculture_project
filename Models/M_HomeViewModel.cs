using Agriculture_Web.Lib;
using X.PagedList;

namespace Agriculture_Web.Models;

public class M_HomeViewModel 
{
    public List<M_ProductModel> AllProducts { get; set; } = new();
    public M_ProductModel Product {get; set;}
    public List<M_CategoryModel> Menus { get; set; } = new();
    public List<M_NewItemsModel> New { get; set; } = new ();
    public List<M_IntroduceModel> Introduce { get; set; } = new();
    public IPagedList<M_ProductModel> PagedProducts { get; set; }
    public M_ProductDetaiModel ProductDetail { get; set; } = new();
    public M_NewItemsModel? LatestNews { get; set; }
    public float? MaxProductPrice { get; set; }
    public string? SelectedCategory { get; set; }
}