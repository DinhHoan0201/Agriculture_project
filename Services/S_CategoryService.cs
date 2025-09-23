using Agriculture_Web.Lib;
using Agriculture_Web.Models;

namespace Agriculture_Web.Services;

public interface IS_CategoryService
{
    Task<ResponseData<List<M_CategoryModel>>> GetMenuAsync(int supplierId);
}
public class S_CategoryService : IS_CategoryService
{
    private readonly ICallApi _callApi;

    public S_CategoryService(ICallApi callApi)
    {
        _callApi = callApi;
    }
    
    public async Task<ResponseData<List<M_CategoryModel>>> GetMenuAsync(int supplierId)
    {
        var dict = new Dictionary<string, dynamic>
        {
            { "supplierId", supplierId},
        };
        return await _callApi.GetResponseDataAsync<List<M_CategoryModel>>(
            "/Category/getListMenu",dict

        );
    }
}