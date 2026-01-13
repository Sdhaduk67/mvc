using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace mvc.Models
{
    public class student
    {
        [Key]
        [Required]

        public int studentid { get; set; }
        [Required(ErrorMessage ="enter the name")]

        public string studentname { get; set; }

        public string studentcity { get; set; }
    }
}