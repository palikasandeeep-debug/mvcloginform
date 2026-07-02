using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace mvcloginform.Models
{
    public class login
    {
        [Required(ErrorMessage ="user name is requiored")]
        public string name { get; set; }
        [Required(ErrorMessage ="password is required")]
        [DataType(DataType.Password)]
        public string password { get; set; }

    }
}