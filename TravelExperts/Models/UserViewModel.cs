using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace TravelExperts.Models
{
    public class UserViewModel
    {
        public int CustomerID { get; set; }

        [Required, DisplayName("First Name")]
        public string CustFirstName { get; set; }

        [Required, DisplayName("Last Name")]
        public string CustLastName { get; set; }

        [Required, DisplayName("Address")]
        public string CustAddress { get; set; }

        [Required, DisplayName("City")]
        public string CustCity { get; set; }

        [Required, DisplayName("Governorate")]
        public string CustProv { get; set; }

        [Required, DisplayName("Postal Code")]
        [RegularExpression(@"^\d{5}", ErrorMessage ="Postal Code Most be 5 numbers.")]
        public string CustPostal { get; set; }
        
        [Required, DisplayName("Country")]
        public string CustCountry { get; set; }

        [Required, DisplayName("Home Phone")]
        [RegularExpression(@"^(011||010||012||015)[0-9]{8}$", ErrorMessage = "Home phone must be a valid Egyptian mobile number."),]
        public string CustHomePhone { get; set; }

        [Required, DisplayName("Bussines Phone")]
        [RegularExpression(@"^(011||010||012||015)[0-9]{8}$", ErrorMessage = "Bussines phone must be a valid Egyptian mobile number."),]
        public string CustBusPhone { get; set; }

        [Required, DisplayName("Email")]
        [EmailAddress(ErrorMessage ="")]
        public string CustEmail { get; set; }

        public int? AgentId { get; set; }

        [Required, MinLength(5, ErrorMessage = "Username must be at least 5 characters."), MaxLength(50)]
        public string username { get; set; }

        [Required]
        [DataType(DataType.Password), MinLength(6, ErrorMessage = "Password must be at least 5 characters."), MaxLength(50)]
        public string Password { get; set; }

        [Required]
        [DataType(DataType.Password), Compare(nameof(Password)), DisplayName("Confirm Password")]
        public string ConfirmPassword { get; set; }
    }
}
