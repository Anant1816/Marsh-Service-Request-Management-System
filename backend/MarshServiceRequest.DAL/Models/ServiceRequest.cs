using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MarshServiceRequest.DAL.Models;

public class ServiceRequest
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int RequestId { get; set; }

    [Required]
    [StringLength(50)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Details { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string RaisedBy { get; set; } = string.Empty;

    [Required]
    public DateTime RaisedOn { get; set; } = DateTime.Now;

    [Required]
    [StringLength(50)]
    public string Justification { get; set; } = "New request";

    [Required]
    public int ReqStatus { get; set; }

    [ForeignKey(nameof(ReqStatus))]
    public Status? Status { get; set; }

    [ForeignKey(nameof(RaisedBy))]
    [JsonIgnore]
    public User? RaisedByUser { get; set; }
}
