using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IMS.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [Display(Name = "Voucher No")]
        public string VoucherNo { get; set; }
        [Required]
        [Display(Name = "Project")]
        public string Project { get; set; }
        [Required]
        [Display(Name = "Group")]
        public string GroupName { get; set; }
        [Required]
        [Display(Name = "Item")]
        public string ProductName { get; set; }
        [Required]
        public int Quantity { get; set; }
        [Required]
        [Display(Name = "Type & Model")]
        public string TypeModel { get; set; }
        [Required]
        [Display(Name = "Serial No")]
        public string SNO { get; set; }
        [Display(Name = "DAARTT S/No")]
        public string? DSNO { get; set; }
        [Required]
        [Display(Name = "Initial Cost in currency")]
        public decimal ICost { get; set; }
        [Required]
        [Display(Name = "Currency")]
        public string? Currency { get; set; }
        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Receipt")]
        public DateTime ReceiptDate { get; set; } = DateTime.Now.Date;
        [Required]
        public string UserName { get; set; }
        [Required]
        public string Location { get; set; }
        [Required]
        public string Remarks { get; set; }
        [DataType(DataType.Date)]
        [Display(Name = "Created At")]
        public DateTime Created_at { get; set; } = DateTime.Now.Date;
    }
}
