using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Capital_Item_Justification.Data;

[Table("CIJ_Notification")]
public partial class CijNotification
{
    [Key]
    public int NotificationId { get; set; }

    [Column("CIJId")]
    public int? Cijid { get; set; }

    [StringLength(100)]
    public string? NotificationType { get; set; }

    [StringLength(250)]
    public string? RecipientName { get; set; }

    [StringLength(500)]
    public string RecipientEmail { get; set; } = null!;

    [StringLength(30)]
    public string NotificationStatus { get; set; } = null!;

    public string? ErrorMessage { get; set; }

    public DateTime CreatedOn { get; set; }
}
