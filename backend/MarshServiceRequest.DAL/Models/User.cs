using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MarshServiceRequest.DAL.Models;

public class User
{
    [Key]
    [StringLength(20)]
    public string UserName { get; set; } = string.Empty;

    // Assessment field: input password is 8-20 characters. It is never stored in plaintext.
    [NotMapped]
    [Required]
    [StringLength(20, MinimumLength = 8)]
    [JsonIgnore]
    public string Password { get; set; } = string.Empty;

    [Required]
    [StringLength(255)]
    [JsonIgnore]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    public DateTime CreatedOn { get; set; } = DateTime.Now;

    [Required]
    public int RoleId { get; set; }

    [ForeignKey(nameof(RoleId))]
    public Role? Role { get; set; }

    [JsonIgnore]
    public ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();
}
