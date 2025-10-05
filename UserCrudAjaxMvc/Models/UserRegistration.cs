using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace UserCrudAjaxMvc.Models
{
    [Table("UserRegistration")]
    public class UserRegistration
    {
        [Key]
        public int UserId { get; set; }

        [Required, StringLength(100)]
        public string FirstName { get; set; }

        [Required, StringLength(100)]
        public string LastName { get; set; }

        [Required, StringLength(255)]
        public string Password { get; set; }

        [Required, StringLength(255)]
        public string Email { get; set; }

        [StringLength(20)]
        public string Mobile { get; set; }

        [StringLength(500)]
        public string Address { get; set; }

        [StringLength(10)]
        public string Gender { get; set; }

        [StringLength(255)]
        public string Sports { get; set; }

        public DateTime? DOB { get; set; }

        [StringLength(100)]
        public string Country { get; set; }

        [StringLength(500)]
        public string ImagePath { get; set; }

        public DateTime? CreatedDate { get; set; }
    }
}