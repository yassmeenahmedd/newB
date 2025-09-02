using Mango.web.Utility;

namespace Mango.web.Models
{
    public class RequestDTO
    {
        public ApiTypes.ApiType APItype {  get; set; }
        public string URL { get; set; }
        public object Data { get; set; }
        public string AccessTokens { get; set; }//for auth
    }
}
