using System.ComponentModel.DataAnnotations;

namespace SimpleWebApi.Models
{
    public class Student
    {
        public int Id { get; set; } // PK auto

        [Required]
        public string Name { get; set; } = string.Empty;

        public int Age { get; set; }
    }
}
