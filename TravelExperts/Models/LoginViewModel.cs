using System.ComponentModel.DataAnnotations;

namespace TravelExperts.Models
{
    public class LoginViewModel
    {
        [Required]
        public string username { get; set; }

        [Required]
        public string password { get; set; }
    }
}
