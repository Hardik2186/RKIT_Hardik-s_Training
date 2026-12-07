using Framework.Models.POCO;

namespace Framework.Handlers
{
    public class UsersHandler
    {
        public UserData GetUser()
        {
            return new UserData
            {
                id = 1,
                name = "Hardik",
                role = "Employee"
            };
        }
    }
}