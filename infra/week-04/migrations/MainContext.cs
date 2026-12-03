using Microsoft.EntityFrameworkCore;

namespace Week4.Data;

public class MainContext(DbContextOptions<MainContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder model)
    {
        model.HasPostgresExtension("vector");

        var users = model.Entity<User>();
        users.HasIndex(u => u.Email).IsUnique();
        users.ToTable(t =>
        {
            t.HasCheckConstraint("ck_user_email", "email <> '' AND email = lower(btrim(email))");
            t.HasCheckConstraint("ck_user_role", "role IN ('CUSTOMER', 'ORGANIZER')");
        });

        var events = model.Entity<Event>();
        events.HasOne<User>().WithMany().HasForeignKey(e => e.OrganizerId).OnDelete(DeleteBehavior.Restrict);
        events.ToTable(t => t.HasCheckConstraint("ck_event_limits", "id > 0 AND per_user_limit > 0"));

        var interactions = model.Entity<Interaction>();
        interactions.HasOne<User>().WithMany().HasForeignKey(i => i.UserId).OnDelete(DeleteBehavior.Restrict);
        interactions.HasOne<Event>().WithMany().HasForeignKey(i => i.EventId).OnDelete(DeleteBehavior.Restrict);
        interactions.HasIndex(i => new { i.UserId, i.Ts });
        interactions.ToTable(t => t.HasCheckConstraint("ck_interaction_type", "type IN ('view', 'click', 'purchase')"));

        var documents = model.Entity<KbDocument>();
        documents.HasOne<Event>().WithMany().HasForeignKey(d => d.EventId).OnDelete(DeleteBehavior.Restrict);
        documents.HasIndex(d => new { d.Source, d.Version }).IsUnique();
        documents.ToTable(t => t.HasCheckConstraint("ck_document_version", "version > 0"));

        var chunks = model.Entity<KbChunk>();
        chunks.HasOne<KbDocument>().WithMany().HasForeignKey(c => c.DocumentId);
        chunks.HasIndex(c => new { c.DocumentId, c.Position }).IsUnique();
        chunks.HasIndex(c => c.Embedding).HasMethod("hnsw").HasOperators("vector_cosine_ops");
        chunks.ToTable(t => t.HasCheckConstraint("ck_chunk_position", "position > 0"));

        var sales = model.Entity<SalesHistory>();
        sales.HasKey(s => new { s.EventId, s.Ts });
        sales.HasOne<Event>().WithMany().HasForeignKey(s => s.EventId).OnDelete(DeleteBehavior.Restrict);
        sales.ToTable(t => t.HasCheckConstraint("ck_sales_qty", "qty >= 0"));

        DataConfiguration.UseSnakeCaseColumns(model);
    }
}
