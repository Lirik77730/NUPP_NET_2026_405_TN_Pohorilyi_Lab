namespace MusicStore.Infrastructure.Models;

public interface IIdentifiableModel
{
    int Id { get; set; }
    Guid ExternalId { get; set; }
}
