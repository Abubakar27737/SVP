using SVP_APIs.Authorization;
using SVP_APIs.Entities;
using SVP_APIs.Models;
using System.Collections.Generic;
using System.Linq;

namespace SVP_APIs.Services
{
    public interface IUserService
    {
        AuthenticateResponse Authenticate(AuthenticateRequest model);
        IEnumerable<ApplicationUser> GetAll();
        ApplicationUser GetById(int id);
    }

    public class UserService : IUserService
    {
        // users hardcoded for simplicity, store in a db with hashed passwords in production applications
        private List<ApplicationUser> _users = new List<ApplicationUser>
    {
        new ApplicationUser { Id = 1, FirstName = "Test", LastName = "User", Username = "test", Password = "test" }
    };

        private readonly IJwtUtils _jwtUtils;

        public UserService(IJwtUtils jwtUtils)
        {
            _jwtUtils = jwtUtils;
        }

        public AuthenticateResponse Authenticate(AuthenticateRequest model)
        {
            var user = _users.SingleOrDefault(x => x.Username == model.Username && x.Password == model.Password);

            // return null if user not found
            if (user == null) return null;

            // authentication successful so generate jwt token
            var token = _jwtUtils.GenerateJwtToken(user);

            return new AuthenticateResponse(user, token);
        }

        public IEnumerable<ApplicationUser> GetAll()
        {
            return _users;
        }

        public ApplicationUser GetById(int id)
        {
            return _users.FirstOrDefault(x => x.Id == id);
        }
    }
}