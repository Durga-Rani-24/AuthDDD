using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DtosAndServices.Users
{
    public class GetUserDto
    {
        public Guid Id { get; set; }
        public string Username { get; set; }
        public string MobileNumber { get; set; }
        public string Email { get; set; }
    }
}
