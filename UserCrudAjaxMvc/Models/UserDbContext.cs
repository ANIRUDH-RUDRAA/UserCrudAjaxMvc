using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace UserCrudAjaxMvc.Models
{
    // Inherit from DbContext to enable constructor with connection string
    public class UserDbContext : DbContext
    {
        public UserDbContext() : base("name=UserDbContext")
        {
        }

        public virtual DbSet<UserRegistration> UserRegistrations { get; set; }
    }
}