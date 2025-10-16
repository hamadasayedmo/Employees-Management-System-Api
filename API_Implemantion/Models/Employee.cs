using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace API_Implemantion.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }
        

        [Required(ErrorMessage = "Name is required")]
        [MinLength(1, ErrorMessage = "Name cannot be empty")]
        public string Name { get; set; } = string.Empty;


        [Required(ErrorMessage = "Department is required")]
        [MinLength(1, ErrorMessage = "Department cannot be empty")]
        public string Department { get; set; } = string.Empty;


        [Required(ErrorMessage = "Birth Date is required")]
        [Column(TypeName = "date")]
        public DateTime BirthDate { get; set; }


        [Column(TypeName = "decimal(18,2)")]
        [Range(1000, 10000, ErrorMessage = "Salary must be between 1000 and 10000")]
        public decimal Salary { get; set; }


        [NotMapped]
        public int Age
        {
            get
            {
                var today = DateTime.Today;
                var age = today.Year - BirthDate.Year;
                if (BirthDate.Date > today.AddYears(-age)) age--;
                return age;
            }
        }
    }
}
