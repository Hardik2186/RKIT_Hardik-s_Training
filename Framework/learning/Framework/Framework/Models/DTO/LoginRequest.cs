using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Framework.Models.DTO
{
    public class LoginRequest
    {
        public int userId { get; set; }
        public string password { get; set; }
    }
}