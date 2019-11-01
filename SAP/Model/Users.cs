using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.Serialization;

namespace SAP.Model
{
    public class Users
    {
        [Table("Users")]
        public class User
        {
            [IgnoreDataMember]
            public int UserID { get; set; }
            public string UserName { get; set; }
            public string Password { get; set; }
            [IgnoreDataMember]
            public string Email { get; set; }
        }
    }
}
