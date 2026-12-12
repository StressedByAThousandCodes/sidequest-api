namespace SideQuest.BuildingBlocks.Domain;

/// <summary>
/// Marker for something that happened in the domain, such as an area being unlocked.
/// Named in the past tense (AreaUnlocked, not UnlockArea).
/// </summary>
public interface IDomainEvent
{
    Guid Id { get; }
    DateTime OccurredOnUtc { get; }
}