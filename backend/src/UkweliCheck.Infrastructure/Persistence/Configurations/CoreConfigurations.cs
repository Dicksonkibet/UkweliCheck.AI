using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UkweliCheck.Domain.Entities;

namespace UkweliCheck.Infrastructure.Persistence.Configurations;

public class SourceConfiguration : IEntityTypeConfiguration<Source>
{
    public void Configure(EntityTypeBuilder<Source> b)
    {
        b.ToTable("sources");
        b.Property(x => x.Name).HasMaxLength(250).IsRequired();
        b.Property(x => x.CountryCode).HasMaxLength(2);
        b.Property(x => x.LanguageCode).HasMaxLength(10);
        b.HasIndex(x => x.WebsiteUrl);
    }
}

public class ArticleConfiguration : IEntityTypeConfiguration<Article>
{
    public void Configure(EntityTypeBuilder<Article> b)
    {
        b.ToTable("articles");
        b.Property(x => x.ContentHash).HasMaxLength(128).IsRequired();
        b.Property(x => x.LanguageCode).HasMaxLength(10);
        b.HasIndex(x => x.OriginalUrl).IsUnique();        // duplicate protection
        b.HasIndex(x => x.ContentHash);
        b.HasIndex(x => x.ProcessingStatus);
        b.HasOne(x => x.Source).WithMany(s => s.Articles).HasForeignKey(x => x.SourceId);
    }
}

public class ClaimConfiguration : IEntityTypeConfiguration<Claim>
{
    public void Configure(EntityTypeBuilder<Claim> b)
    {
        b.ToTable("claims");
        b.Property(x => x.LanguageCode).HasMaxLength(10);
        b.HasIndex(x => x.Status);
        b.HasIndex(x => x.CreatedAt);
    }
}

public class ClaimEvidenceConfiguration : IEntityTypeConfiguration<ClaimEvidence>
{
    public void Configure(EntityTypeBuilder<ClaimEvidence> b)
    {
        b.ToTable("claim_evidence");
        b.HasOne(x => x.Claim).WithMany(c => c.Evidence).HasForeignKey(x => x.ClaimId);
        b.HasOne(x => x.EvidenceItem).WithMany().HasForeignKey(x => x.EvidenceItemId);
    }
}

public class EvidenceItemConfiguration : IEntityTypeConfiguration<EvidenceItem>
{
    public void Configure(EntityTypeBuilder<EvidenceItem> b)
    {
        b.ToTable("evidence_items");
        b.Property(x => x.Title).HasMaxLength(500).IsRequired();
        b.Property(x => x.ContentHash).HasMaxLength(128).IsRequired();
    }
}

public class FactCheckConfiguration : IEntityTypeConfiguration<FactCheck>
{
    public void Configure(EntityTypeBuilder<FactCheck> b)
    {
        b.ToTable("fact_checks");
        b.Property(x => x.Title).HasMaxLength(500).IsRequired();
        b.HasIndex(x => x.Slug).IsUnique();
        b.HasIndex(x => x.Status);
        b.HasOne(x => x.Claim).WithMany(c => c.FactChecks).HasForeignKey(x => x.ClaimId);
        b.HasOne(x => x.Verdict).WithMany().HasForeignKey(x => x.VerdictId);
    }
}

public class VerdictConfiguration : IEntityTypeConfiguration<Verdict>
{
    public void Configure(EntityTypeBuilder<Verdict> b)
    {
        b.ToTable("verdicts");
        b.HasIndex(x => x.Name).IsUnique();
    }
}

public class ArticleClaimConfiguration : IEntityTypeConfiguration<ArticleClaim>
{
    public void Configure(EntityTypeBuilder<ArticleClaim> b)
    {
        b.ToTable("article_claims");
        b.HasOne<Article>().WithMany().HasForeignKey(x => x.ArticleId);
        b.HasOne<Claim>().WithMany().HasForeignKey(x => x.ClaimId);
        b.HasIndex(x => new { x.ArticleId, x.ClaimId });
    }
}

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> b)
    {
        b.ToTable("audit_logs");
        b.Property(x => x.OldValues).HasColumnType("jsonb");
        b.Property(x => x.NewValues).HasColumnType("jsonb");
        b.HasIndex(x => new { x.EntityName, x.EntityId });
    }
}
