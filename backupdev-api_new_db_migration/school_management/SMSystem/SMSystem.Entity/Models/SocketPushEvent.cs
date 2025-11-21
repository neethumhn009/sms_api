using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    /// <summary>
    /// Read-only model for socket_push_events table (managed by Python/Django service)
    /// Represents real-time GPS tracking data from vehicle devices
    /// </summary>
    [Table("socket_push_events")]
    public class SocketPushEvent
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        // Primary identifiers
        [Column("account_id")]
        public int AccountId { get; set; }

        [Column("device_id")]
        public long DeviceId { get; set; }

        [Column("entity_id")]
        public int EntityId { get; set; }

        [Column("unique_id")]
        [MaxLength(255)]
        public string UniqueId { get; set; } = string.Empty;

        // Vehicle information
        [Column("vehicle_number")]
        [MaxLength(100)]
        public string? VehicleNumber { get; set; }

        // Timestamps
        [Column("timestamp")]
        public DateTimeOffset Timestamp { get; set; }

        [Column("insert_time")]
        public DateTimeOffset InsertTime { get; set; }

        [Column("created_at")]
        public DateTimeOffset CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTimeOffset UpdatedAt { get; set; }

        // Location data
        [Column("longitude", TypeName = "decimal(10,7)")]
        public decimal Longitude { get; set; }

        [Column("latitude", TypeName = "decimal(10,7)")]
        public decimal Latitude { get; set; }

        // Movement data
        [Column("speed", TypeName = "decimal(6,2)")]
        public decimal Speed { get; set; }

        [Column("heading", TypeName = "decimal(5,2)")]
        public decimal Heading { get; set; }

        [Column("altitude", TypeName = "decimal(8,2)")]
        public decimal? Altitude { get; set; }

        // RFID data
        [Column("rfid")]
        [MaxLength(100)]
        public string? Rfid { get; set; }

        [Column("is_swiped")]
        public bool IsSwiped { get; set; }

        // Computed properties
        [NotMapped]
        public (decimal Latitude, decimal Longitude) Location => (Latitude, Longitude);

        [NotMapped]
        public bool HasValidLocation => Latitude != 0 && Longitude != 0;

    }
}