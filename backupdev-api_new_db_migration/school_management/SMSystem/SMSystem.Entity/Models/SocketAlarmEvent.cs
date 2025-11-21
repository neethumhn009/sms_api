using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    /// <summary>
    /// Read-only model for socket_alarm_events table (managed by Python/Django service)
    /// Represents alert/alarm events from vehicle tracking devices
    /// </summary>
    [Table("socket_alarm_events")]
    public class SocketAlarmEvent
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("alert_type")]
        public int AlertType { get; set; }

        [Column("device_id")]
        public int DeviceId { get; set; }

        [Column("rfid")]
        [MaxLength(100)]
        public string? Rfid { get; set; }

        [Column("latitude", TypeName = "decimal(10,7)")]
        public decimal Latitude { get; set; }

        [Column("longitude", TypeName = "decimal(10,7)")]
        public decimal Longitude { get; set; }

        [Column("timestamp")]
        public DateTime Timestamp { get; set; }

        [Column("unique_id")]
        [MaxLength(255)]
        public string UniqueId { get; set; } = string.Empty;

        // Computed properties
        [NotMapped]
        public (decimal Latitude, decimal Longitude) Location => (Latitude, Longitude);

        [NotMapped]
        public bool HasValidLocation => Latitude != 0 && Longitude != 0;
    }
}