using System;
using System.ComponentModel.DataAnnotations;

namespace EventEase.Models
{
    public class RegistrationRecord
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public int EventId { get; set; }
        public string EventName { get; set; } = string.Empty;

        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        public int Tickets { get; set; } = 1;
        public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
        public Guid? UserId { get; set; }
    }
}
