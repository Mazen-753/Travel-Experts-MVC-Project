using System.ComponentModel;

namespace TravelExperts.Models
{
    public class AgentsModel
    {
        [DisplayName("First Name")]
        public string AgtFirstName { get; set; }

        [DisplayName("Last Name")]
        public string AgtLastName { get; set; }

        [DisplayName("Initirla")]
        public string AgtMiddleInitial { get; set; }
        
        [DisplayName("Business Phone")]
        public string AgtBusPhone { get; set; }

        [DisplayName("Email")]
        public string AgtEmail { get; set; }
    }
}
