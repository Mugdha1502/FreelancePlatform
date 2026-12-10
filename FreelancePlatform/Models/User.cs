using System;
using System.Collections.Generic;
using System.Text;

namespace FreelancePlatform.Models
{
    public class User
    {
        public int UserId { get; set; }

        public string FullName { get; set; } = "";

        public string UserName { get; set; } = "";

        public string Email { get; set; } = "";

        public string PhoneNumber { get; set; } = "";

        public string UserType { get; set; } = "";
    }
}
