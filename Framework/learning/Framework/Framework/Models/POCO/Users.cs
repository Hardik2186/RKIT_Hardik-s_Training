using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using ServiceStack.DataAnnotations;

namespace Framework.Models.POCO
{
    public class Users
    {
        public int userId { get; set; }

        public string userName { get; set; }
        public string email { get; set; }
        public string passwordHash { get; set; }
        public string department { get; set; }

        public int? managerId { get; set; }
        public int roleId { get; set; }

        public bool isActive { get; set; } = true;
        public DateTime createdDate { get; set; }
    }
}