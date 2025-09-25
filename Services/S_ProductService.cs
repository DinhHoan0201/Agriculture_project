using Agriculture_Web.Lib;
using Agriculture_Web.Models;
using Microsoft.Extensions.Caching.Memory;

namespace Agriculture_Web.Services;

public interface IS_ProductService
{
    Task<List<M_ProductModel>> GetAllCachedProductsAsync(int supplierId, int recordNumber); 
    Task<ResponseData<M_ProductDetaiModel>> GetDetailById(int supplierId, int id);
    Task<ResponseData<List<M_ProductModel>>> GetAllProductsByCategoryAsync(int categoryId, int recordNumber);
}

public class S_ProductService : IS_ProductService
{
    private readonly ICallApi _callApi;
    private readonly IMemoryCache _cache;

    private const string CacheKey = "AllProducts";

    public S_ProductService(ICallApi callApi, IMemoryCache cache)
    {
        _callApi = callApi;
        _cache = cache;
    }
    
    public async Task<List<M_ProductModel>> GetAllCachedProductsAsync(int supplierId, int recordNumber)
    {
        if (_cache.TryGetValue(CacheKey, out List<M_ProductModel> cached))
        {
            return cached;
        }

        var dict = new Dictionary<string, dynamic>
        {
            { "supplierId", supplierId },
            { "page", 1 },
            { "recordNumber", recordNumber }
        };

        var res = await _callApi.GetResponseDataAsync<List<M_ProductModel>>(
            "/Product/getListHubProductBySupplierId",
            dict
        );

        var products = res.data ?? new List<M_ProductModel>();
        
        _cache.Set(CacheKey, products, TimeSpan.FromMinutes(10));

        return products;
    }

    public async Task<ResponseData<M_ProductDetaiModel>> GetDetailById(int supplierId, int id)
    {
        var dict = new Dictionary<string, dynamic>
        {
            { "id", id },
            { "supplierId", supplierId },   
           
        };
        return await _callApi.GetResponseDataAsync<M_ProductDetaiModel>(
            "/Product/getProductById",
            dict);
    }

    public async Task<ResponseData<List<M_ProductModel>>> GetAllProductsByCategoryAsync(int categoryId, int recordNumber)
    {
        var dict = new Dictionary<string, dynamic>
        {
            { "categoryId", categoryId },
            { "recordNumber", recordNumber }
        };
        return await _callApi.GetResponseDataAsync<List<M_ProductModel>>("/Product/getListProductRelatedByCategoryId", dict);
    }
}
