using System.ComponentModel.DataAnnotations;

namespace OneClickBusiness.DTOS
{
    public class LoginRequest
    {
        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        public int POSMachineId { get; set; }
    }
}
