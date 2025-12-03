using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SAP.Model
{
    public class Users
    {
        [Table("Users")]
        public class User
        {
            // Opcional para esse endpoint
            public int? UserID { get; set; }

            [Required]
            public string UserName { get; set; } = string.Empty;

            [Required]
            public string Password { get; set; } = string.Empty;

            // Não obrigatório para esse endpoint
            public string? Email { get; set; }
        }
    }
}
