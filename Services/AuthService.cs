using SchoolAppBasis.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolAppBasis.Services
{

    // Deze service regelt inloggen (nu nog met testdata)
    public class AuthService
    {
        // Testgebruikers (later vervangen door database)
        private readonly List<User> _users = new List<User>
        {
            new User { Gebruikersnaam = "leerling1", Wachtwoord = "1234", Rol = "leerling" },
            new User { Gebruikersnaam = "docent1",   Wachtwoord = "1234", Rol = "docent" },
            new User { Gebruikersnaam = "admin",     Wachtwoord = "admin", Rol = "admin" }
        };

        public User Login(string gebruikersnaam, string wachtwoord)
        {
            return _users.FirstOrDefault(u =>
                u.Gebruikersnaam == gebruikersnaam && u.Wachtwoord == wachtwoord);
        }
    }
}