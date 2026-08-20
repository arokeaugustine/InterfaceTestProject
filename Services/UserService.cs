using InterfaceTestProject.Models;

namespace InterfaceTestProject.Services
{
    public class UserService : IUserService
    {
        public ResponseModel<Users> GetUser(int id)
        {
           if(id <= 0)
            {
                return new ResponseModel<Users>
                {
                    IsSuccess = false,
                    Message = "Invalid user ID"
                };
            }

           var user = _users.FirstOrDefault(u => u.Id == id);

           if(user == null)
            {
                return new ResponseModel<Users>
                {
                    IsSuccess = false,
                    Message = "User not found"
                };
            }

           return new ResponseModel<Users>
           {
               IsSuccess = true,
               Message = "User retrieved successfully",
               Data = user
           };
        }





        
        private List<Users> _users = new List<Users>
        {
            new Users { Id = 1, Name = "John Doe", Email = "john.doe@example.com" },
            new Users { Id = 2, Name = "Jane Smith", Email = "jane.smith@mail.com" },
            new Users { Id = 3, Name = "Alice Johnson", Email = "alice.johnson@m.com" },
            new Users { Id = 4, Name = "Bob Brown", Email = "bob.brown@mail.com" }
        };
    }
}
