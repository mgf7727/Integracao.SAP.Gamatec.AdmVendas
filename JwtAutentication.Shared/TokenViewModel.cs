using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JwtAutentication.Shared
{
   public class TokenViewModel
    {
        public string userName { get; set; }       
        public string password { get; set; }
    }

    public class AuthTokenViewModel
    {
        public string token { get; set; } 
    }
}
