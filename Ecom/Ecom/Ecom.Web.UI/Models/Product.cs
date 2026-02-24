using System.ComponentModel.DataAnnotations;

namespace Ecom.Web.UI.Models
{
    public class Product
    {
        public string Name { get; set; }
        public string Image { get; set; }
        public int Quantity { get; set; }
        public double Price { get; set; } 
        public string Description { get; set; }

    }

    public class Customer
    {
        public int CustomerId { get; set; } // Primary key

        [Required]
        [StringLength(100)]
        public string FirstName { get; set; } // Customer's first name

        [Required]
        [StringLength(100)]
        public string LastName { get; set; } // Customer's last name

        [EmailAddress]
        [StringLength(200)]
        public string Email { get; set; } // Customer's email address

        [Phone]
        [StringLength(14)]
        public string PhoneNumber { get; set; } // Customer's phone number

        [StringLength(200)]
        public string AddressLine1 { get; set; } // Street address, line 1

        [StringLength(200)]
        public string AddressLine2 { get; set; } // Street address, line 2

        [StringLength(100)]
        public string City { get; set; } // Customer's city

        [StringLength(100)]
        public string State { get; set; } // Customer's state/province

        [StringLength(20)]
        public string PostalCode { get; set; } // Customer's postal/zip code

        [StringLength(100)]
        public string Country { get; set; } // Customer's country

        public DateTime DateOfBirth { get; set; } // Customer's date of birth

        public bool IsActive { get; set; } // Whether the customer is active or not

        [StringLength(200)]
        public string CompanyName { get; set; } // Customer's company name (if applicable)

        [StringLength(100)]
        public string JobTitle { get; set; } // Customer's job title (if applicable)

        [StringLength(200)]
        public string PreferredContactMethod { get; set; } // Preferred contact method (Email, Phone, etc.)

        public DateTime AccountCreated { get; set; } // Date the customer account was created

        public DateTime? LastLogin { get; set; } // Date of last login

        [StringLength(500)]
        public string Notes { get; set; } // Additional notes for the customer

        public int? ReferralSourceId { get; set; } // ID of the customer who referred this customer (nullable)

        [StringLength(100)]
        public string SocialMediaHandle { get; set; } // Customer's social media handle (if applicable)

        [Range(0, 100)]
        public int LoyaltyPoints { get; set; } // Points earned by the customer in a loyalty program

        public bool IsSubscribedToNewsletter { get; set; } // Whether the customer is subscribed to the newsletter
    }
}
