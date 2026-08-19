using System.ComponentModel.DataAnnotations;

namespace UserRegistrationSystem.DataAccessLayer.Models
{
    public class UserDetail
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(35)]
        public string FirstName { get; set; }
        [Required]
        [StringLength(35)]
        public string LastName { get; set; }
        [Required]
        [StringLength(50)]
        public string EmailId { get; set; }
        [Required]
        [StringLength(15)]
        public string Password { get; set; }
        [Required]
        public bool IsActive { get; set; } = true;
    }
}
