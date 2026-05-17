using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TravelExperts.Models
{
    public class PackagesModel
    {
        public int PackageId { get; set; }

        [Required(ErrorMessage ="Package Name is Required."), DisplayName("Package Name") ]
        public string PkgName { get; set; }

        [Required(ErrorMessage ="Start Date is required."), DisplayName("Start Date")]
        [DataType(DataType.Date)]
        public DateTime? PkgStartDate { get; set; }

        [Required(ErrorMessage = "End Date is required."), DisplayName("End Date")]
        [DataType(DataType.Date)]
        public DateTime? PkgEndDate { get; set; }

        [Required(ErrorMessage ="Package Description is required"), DisplayName("Description")]
        public string PkgDesc { get; set; }

        [Required(ErrorMessage ="Base Price Is required."), DisplayName("Price (EGP)")]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue, ErrorMessage = "Price must be a positive value.")]
        public decimal PkgBasePrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Required(ErrorMessage = "Agency Commission Is required."), DisplayName("Agency Commission (EGP)")]
        [Range(0, double.MaxValue, ErrorMessage = "Commission must be a positive value.")]
        public decimal? PkgAgencyCommission { get; set; }
    }
}
