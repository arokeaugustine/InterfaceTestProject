using InterfaceTestProject.Models;

namespace InterfaceTestProject.Services
{
    public interface IUserService
    {
        ResponseModel<Users> GetUser(int  id);
    }
}
