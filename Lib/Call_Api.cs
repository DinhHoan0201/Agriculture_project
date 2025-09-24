using System.Net.Http.Headers;
using Newtonsoft.Json;

namespace Agriculture_Web.Lib

{
    public interface ICallApi
    {
        Task<ResponseData<T>> GetResponseDataAsync<T>(string url, Dictionary<string, dynamic> dictPars, string accessToken = "");
        Task<ResponseData<T>> GetResponseDataAsync<T>(string url, string accessToken = "");
        // Task<ResponseData<T>> PostResponseDataAsync<T>(string url, Dictionary<string, dynamic> dictPars, string accessToken = "");
    }
    
    public class Call_Api : ICallApi
    {
    
        private readonly IHttpClientFactory _factory;
        private readonly string _factoryName;
        public Call_Api(IHttpClientFactory factory, string factoryName = "default")
        {
            _factory = factory ?? throw new ArgumentNullException(nameof(factory));
            _factoryName = factoryName;
        }
        //
      public async Task<ResponseData<T>> GetResponseDataAsync<T>(
            string url,
            Dictionary<string, dynamic> dictPars,
            string accessToken = "")
        {
            var res = new ResponseData<T>();

            try
            {
                var client = _factory.CreateClient(_factoryName);
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Add("Accept", "application/json");

                if (!string.IsNullOrEmpty(accessToken))
                {
                    client.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
                }

                // Build query string
                var builder = new UriBuilder(new Uri(client.BaseAddress!, url));
                if (dictPars != null && dictPars.Count > 0)
                {
                    var query = string.Join("&", dictPars.Select(kv =>
                        $"{kv.Key}={(kv.Value == null ? "" : kv.Value.ToString())}"));
                    builder.Query = query;
                }

                var fullUrl = builder.Uri.ToString();
                Console.WriteLine(">>> API Call: " + fullUrl);

                var response = await client.GetAsync(fullUrl);

                if (response.IsSuccessStatusCode)
                {
                    var jsonRes = await response.Content.ReadAsStringAsync();
                    res = Newtonsoft.Json.JsonConvert.DeserializeObject<ResponseData<T>>(jsonRes);
                }
                else
                {
                    res.result = -1;
                    res.error = new error()
                    {
                        code = (int)response.StatusCode,
                        message = await response.Content.ReadAsStringAsync()
                    };
                }
            }
            catch (Exception ex)
            {
                res.result = -1;
                res.error = new error() { code = -1, message = ex.Message };
            }
            return res;
        }

        public async Task<ResponseData<T>> GetResponseDataAsync<T>(string url, string accessToken = "")
        {
            var res = new ResponseData<T>();

            try
            {
                var client = _factory.CreateClient(_factoryName);
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Add("Accept", "application/json");

                if (!string.IsNullOrEmpty(accessToken))
                {
                    client.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
                }

                // Build query string
                var builder = new UriBuilder(new Uri(client.BaseAddress!, url));
               

                var fullUrl = builder.Uri.ToString();
                Console.WriteLine(">>> API Call: " + fullUrl);

                var response = await client.GetAsync(fullUrl);

                if (response.IsSuccessStatusCode)
                {
                    var jsonRes = await response.Content.ReadAsStringAsync();
                    res = Newtonsoft.Json.JsonConvert.DeserializeObject<ResponseData<T>>(jsonRes);
                }
                else
                {
                    res.result = -1;
                    res.error = new error()
                    {
                        code = (int)response.StatusCode,
                        message = await response.Content.ReadAsStringAsync()
                    };
                }
            }
            catch (Exception ex)
            {
                res.result = -1;
                res.error = new error() { code = -1, message = ex.Message };
            }

            return res;
        }

        // public async Task<ResponseData<T>> PostResponseDataAsync<T>(string url, Dictionary<string, dynamic> dictPars, string accessToken = "")
        // {
        //     ResponseData<T> res = new ResponseData<T>();
        //     try
        //     {
        //         HttpClient client = _factory.CreateClient(_factoryName);
        //         if (!string.IsNullOrEmpty(accessToken))
        //             client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        //
        //         MultipartFormDataContent formData = new MultipartFormDataContent();
        //         if (dictPars != null)
        //             foreach (KeyValuePair<string, dynamic> item in dictPars)
        //                 formData.Add(new StringContent(item.Value == null ? "" : item.Value.ToString()), item.Key);
        //
        //         var response = await client.PostAsync(url, formData);
        //         response.EnsureSuccessStatusCode();
        //         var jsonres = await response.Content.ReadAsStringAsync();
        //         res = JsonConvert.DeserializeObject<ResponseData<T>>(jsonres);
        //         return res;
        //     }
        //     catch (HttpRequestException ex)
        //     {
        //         res.result = -1;
        //         res.error = new error() { code = ex.StatusCode.HasValue ? (int)ex.StatusCode : -1, message = ex.Message };
        //         return res;
        //     }
        //     catch (Exception ex)
        //     {
        //         res.result = -1;
        //         res.error = new error() { code = -1, message = ex.Message };
        //         return res;
        //     }
        // }
    }
    public class ResponseData<T>
    {
        public int result { get; set; }
        public T data { get; set; }
        public error error { get; set; }


    }
    public class error
    {
        public int code { get; set; }
        public string message { get; set; }
    } 
}

