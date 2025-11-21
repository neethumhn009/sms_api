namespace SMSystem.Entity.Models;

/// <summary>
/// This serves as a base class for all models. It supports properties for soft delete also.
/// The properties of this class need not be configured explicitly. They will be automatically configured.
/// </summary>
public abstract class ModelBase
{
    /// <summary>
    /// The created at date and time of the entity.
    /// </summary>
    public DateTime? CreatedAt { get; set; }
    /// <summary>
    /// The updated at date and time of the entity.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
    /// <summary>
    /// The deleted at date and time of the entity.
    /// </summary>
    public DateTime? DeletedAt { get; set; }
    /// <summary>
    /// Returns true if the entity is deleted. This is a computed property and is not persisted.
    /// </summary>
    public bool IsDeleted => DeletedAt != null;
}
