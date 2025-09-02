using mango.web.Models;
using Mango.web.Models;

namespace Mango.web.Services.IService
{
    public interface IBaseService
    {
        Task<ResponceDTO?> sendAsync(RequestDTO requestDTO);
    }
}
