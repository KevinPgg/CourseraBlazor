using System;
using System.ComponentModel.DataAnnotations;

namespace EventEase.Models
{
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        // Prefered location to help find nearby events
        public string PreferredLocation { get; set; } = string.Empty;
    }
}
