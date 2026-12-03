using System.ComponentModel.DataAnnotations.Schema;
using Pgvector;

namespace Week4.Data;

[Table("users")]
public class User
{
    public Guid Id { get; set; }
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
    public required string Role { get; set; }
    public string? City { get; set; }
    public string[] Interests { get; set; } = [];
}

[Table("events")]
public class Event
{
    public long Id { get; set; }
    public Guid OrganizerId { get; set; }
    public required string Name { get; set; }
    public required string Category { get; set; }
    public required string City { get; set; }
    public required string Venue { get; set; }
    public required string Description { get; set; }
    public string[] Tags { get; set; } = [];
    public DateTime StartsAt { get; set; }
    public bool Published { get; set; }
    public int PerUserLimit { get; set; }
}

[Table("interactions", Schema = "ai")]
public class Interaction
{
    public long Id { get; set; }
    public Guid UserId { get; set; }
    public long EventId { get; set; }
    public required string Type { get; set; }
    public DateTime Ts { get; set; }
}

[Table("kb_documents", Schema = "ai")]
public class KbDocument
{
    public long Id { get; set; }
    public long? EventId { get; set; }
    public required string Source { get; set; }
    public int Version { get; set; }
}

[Table("kb_chunks", Schema = "ai")]
public class KbChunk
{
    public long Id { get; set; }
    public long DocumentId { get; set; }
    public int Position { get; set; }
    public required string Text { get; set; }
    [Column(TypeName = "vector(1024)")]
    public required Vector Embedding { get; set; }
}

[Table("sales_history", Schema = "ai")]
public class SalesHistory
{
    public long EventId { get; set; }
    public DateOnly Ts { get; set; }
    public int Qty { get; set; }
}
