using Agriculture_Web.Lib;
using Agriculture_Web.Models;

namespace Agriculture_Web.Services;

public interface IS_ContactService
{
    Task<ResponseData<M_ContactModel>> PostContact(int supplierId,  string name, string email,string phone,
        string title, string detail, DateTime createdAt);
}
public class S_ContactService : IS_ContactService
{
    private readonly ICallApi _callApi;
    
    public S_ContactService(ICallApi callApi)
    {
        _callApi = callApi;
    }

    public async Task<ResponseData<M_ContactModel>> PostContact(
        int supplierId,
        string name,
        string email,
        string phone,
        string title,
        string detail,
        DateTime createdAt)
    {
        var dict = new Dictionary<string, dynamic>
        {   
            { "supplierId", supplierId },
            { "name", name },
            { "email", email },
            { "phoneNumber", phone },  
            { "title", title },
            { "detail", detail },
            { "createdAt", createdAt }
        };

        return await _callApi.PostResponseDataAsync<M_ContactModel>("Contact/Create", dict);
    }

}