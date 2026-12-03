namespace WorkCal.Domain.DomainEvents;

/// <summary>Lớp cơ sở cho domain event; event cụ thể là record kế thừa, ví dụ <c>record EventCreated(...) : DomainEvent(...)</c>.</summary>
/// <param name="OccurredAt">Thời điểm xảy ra, UTC.</param>
public abstract record DomainEvent(DateTime OccurredAt) : IDomainEvent;
