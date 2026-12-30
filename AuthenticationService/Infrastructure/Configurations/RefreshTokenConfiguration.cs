using AuthenticationService.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuthenticationService.Configurations;

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshTokenRecord>
{
    public void Configure(EntityTypeBuilder<RefreshTokenRecord> builder)
    {
        builder.ToTable("refresh_tokens", "auth");
        builder.HasKey(token => token.TokenHash);

        builder.Property(token => token.TokenHash).HasColumnName("token_hash").HasMaxLength(64);
        builder.Property(token => token.UserId).HasColumnName("user_id");
        builder.Property(token => token.ExpiresAt).HasColumnName("expires_at");
    }
}
