namespace SMSystem.Entity.ModelDTO.TimeTableDTO;

public record class TimetableTimeSlot(TimeSpan Start, TimeSpan End)
{
    /// <summary>
    /// Checks if this time slot overlaps with another time slot.
    /// </summary>
    /// <param name="other">The other time slot to check against.</param>
    /// <returns>True if the time slots overlap, otherwise false.</returns>
    public bool OverlapsWith(TimetableTimeSlot other)
    {
        return Start < other.End && End > other.Start;
    }
};