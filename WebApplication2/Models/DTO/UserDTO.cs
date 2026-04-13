using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models.DTO
{
    public class UserDto
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(50)]
        public required string Name { get; set; }
        
        [Required]
        [EmailAddress]
        public required string Email { get; set; }
        
        [Required]
        [Phone]
        [RegularExpression(@"^[0-9]+$", ErrorMessage = "הטלפון חייב להכיל ספרות בלבד")]
        public required string Phone { get; set; }
        
        public string? Password { get; set; }
        // כברירת מחדל, כל מי שנרשם כאן הוא "Customer"
        public string Role { get; set; } = "Customer";
    }
}