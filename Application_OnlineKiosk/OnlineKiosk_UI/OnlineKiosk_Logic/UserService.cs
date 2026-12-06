using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OnlineKiosk_Logic.Data;
using OnlineKiosk_Logic.Interfaces;
using OnlineKiosk_Logic.Security;

namespace OnlineKiosk_Logic
{
    public class UserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public void RegisterUser(string name, string email, string password)
        {
            if (_userRepository.ExistsByEmail(email))
            {
                throw new Exception("E-mailaddress is already in use.");
            }

            User User = new User(name, email, PasswordHasher.Hash(password));
            _userRepository.Register(User);
        }

        public User? Login(string email, string password)
        {
            var user = _userRepository.Login(email);

            if (user == null || !PasswordHasher.Verify(password, user.Password))
            {
                throw new Exception("Invalid email or password.");
            }

            return user;
        }
    }
}
