using System.ComponentModel.DataAnnotations;

namespace Assignment2_MVC.Models
{
    public class Address
    {
        [Display(Name = "Street")]
        public string Street { get; set; } = string.Empty;

        [Display(Name = "City")]
        public string City { get; set; } = string.Empty;

        [Display(Name = "Zip Code")]
        public string ZipCode { get; set; } = string.Empty;
    }

    public class User
    {
        [Required, StringLength(40)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required, StringLength(40)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Range(1, 120)]
        [Display(Name = "Age")]
        public int Age { get; set; }

        [Display(Name = "Address")]
        public Address Address { get; set; } = new Address();
    }
}
