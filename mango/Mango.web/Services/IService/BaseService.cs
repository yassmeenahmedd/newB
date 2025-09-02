using mango.web.Models;
using Mango.web.Models;
using Newtonsoft.Json;
using System.Text;
using static Mango.web.Utility.ApiTypes;
using System.Net;
namespace Mango.web.Services.IService
{
   
    public class BaseService : IBaseService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public BaseService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<ResponceDTO?> sendAsync(RequestDTO requestDTO)
        {
            try
            {
                HttpClient client = _httpClientFactory.CreateClient("MangoApi");
                HttpRequestMessage message = new();
                message.Headers.Add("Accepting", "application/json");
                message.RequestUri = new Uri(requestDTO.URL);
                if (requestDTO.Data != null)
                {
                    message.Content = new StringContent(JsonConvert.SerializeObject(requestDTO.Data), Encoding.UTF8, "application/json");

                }
                HttpResponseMessage? apiresponce = null;
                switch (requestDTO.APItype)
                {
                    case ApiType.POST:
                        message.Method = HttpMethod.Post;
                        break;
                    case ApiType.PUT:
                        message.Method = HttpMethod.Put;
                        break;
                    case ApiType.DELETE:
                        message.Method = HttpMethod.Delete;
                        break;
                    default:
                        message.Method = HttpMethod.Get;
                        break;

                }
                apiresponce = await client.SendAsync(message);
                switch (apiresponce.StatusCode)
                {
                    case HttpStatusCode.Unauthorized:
                        return new() { isSuccess = false, errmsg = "Unauthorized" };
                        break;
                    case HttpStatusCode.NotFound:
                        return new() { isSuccess = false, errmsg = "NotFound" };
                        break;
                    case HttpStatusCode.InternalServerError:
                        return new() { isSuccess = false, errmsg = "InternalServerError" };
                        break;
                    case HttpStatusCode.Forbidden:
                        return new() { isSuccess = false, errmsg = "Forbidden" };
                        break;
                    default:
                        var apicontent = await apiresponce.Content.ReadAsStringAsync();
                        var apiResponcedto = JsonConvert.DeserializeObject<ResponceDTO>(apicontent);
                        return apiResponcedto;
                }
            }
            catch (Exception ex)
            {
                var dto = new ResponceDTO
                { errmsg = ex.Message, isSuccess = false };
                return dto;
            }
        }
    }
}
