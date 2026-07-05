namespace Spcw.Platform.Api.Core.Models
{
    public record AuditEvent(
    Guid EventId,
    string SourceSystem,
    string EventType,
    DateTime TimestampUtc,
    string ActorId,
    string PayloadJson
    );
}
