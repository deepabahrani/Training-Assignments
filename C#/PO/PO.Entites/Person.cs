using System.ComponentModel.DataAnnotations;



namespace PO.Entites
{
    public class Person : BaseEntity
    {
        [Required(ErrorMessage = "Contact is required!")]
        [MaxLength(100, ErrorMessage = "Contact cannot exceed 100 characters!")]
        public string ContactName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address is required!")]
        [MaxLength(300, ErrorMessage = "Address must not exceed 300 characters!")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "City is required!")]
        [MaxLength(100, ErrorMessage = "City must not exceed 100 characters!")]
        public string City { get; set; } = string.Empty;


    }
}
