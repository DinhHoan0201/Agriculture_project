using Agriculture_Web.Lib;
using Agriculture_Web.Models;

namespace Agriculture_Web.Services;

public interface IS_NewsService
{
    Task<ResponseData<List<M_NewItemsModel>>> GetAllNewAsync(int supplierId, int recordNumber);
}
public class S_NewsService : IS_NewsService

{
    private readonly ICallApi _callApi;

    public S_NewsService(ICallApi callApi)
    {
        _callApi = callApi;
    }
    public async Task<ResponseData<List<M_NewItemsModel>>> GetAllNewAsync(int supplierId, int recordNumber)
    {
        var dict = new Dictionary<string, dynamic>
        {

            { "supplierId", supplierId },
            {
                "recordNumber", recordNumber
            }
        };
        return await _callApi.GetResponseDataAsync<List<M_NewItemsModel>>(
            "/News/getListHubNewsByNews", dict);
    }
}