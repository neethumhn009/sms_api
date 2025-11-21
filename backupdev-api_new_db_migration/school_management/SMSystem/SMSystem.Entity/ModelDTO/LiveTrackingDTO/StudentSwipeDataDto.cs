  using System;

namespace SMSystem.Entity.ModelDTO.LiveTrackingDTO
{
    /// <summary>
    /// DTO for student swipe data from real-time tracking
    /// </summary>
    public class StudentSwipeDataDto
    {
        public DateTimeOffset? LastSwipeTime { get; set; }
        public bool IsSwiped { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public decimal Speed { get; set; }
        public string UniqueId { get; set; } = string.Empty;
        public long DeviceId { get; set; }

        /// <summary>
        /// Whether the swipe has valid location data
        /// </summary>
        public bool HasValidLocation => Latitude.HasValue && Longitude.HasValue && 
                                       Latitude.Value != 0 && Longitude.Value != 0;

        /// <summary>
        /// Time since last swipe in minutes
        /// </summary>
        public double? MinutesSinceLastSwipe => LastSwipeTime.HasValue 
            ? (DateTime.UtcNow - LastSwipeTime.Value).TotalMinutes 
            : null;

        /// <summary>
        /// Human-readable swipe status
        /// </summary>
        public string SwipeStatus => IsSwiped ? "Present" : "Not Present";

        /// <summary>
        /// Location coordinates as tuple (if available)
        /// </summary>
        public (decimal Latitude, decimal Longitude)? Location => 
            HasValidLocation ? (Latitude!.Value, Longitude!.Value) : null;
    }
}