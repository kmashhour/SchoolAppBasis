using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolAppBasis.Models
{
    public class User
    {
        public string Gebruikersnaam { get; set; }
        public string Wachtwoord { get; set; }
        public string Rol { get; set; } // leerling / docent / admin
    }

}
