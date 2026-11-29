using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OnlineKiosk_Logic.Data;

namespace OnlineKiosk_Logic.Interfaces
{
    public interface IUserRepository
    {
        public void Register(User user);
        public bool ExistsByEmail(string email);
        public User? Login(string email, string password);
    }
}
