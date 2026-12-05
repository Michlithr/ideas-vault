using IdeasVault.Api.Constants;
using IdeasVault.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IdeasVault.Api.Infrastructure.Data.Configurations;

public class UserConfiguration : BaseEntityConfiguration<User>
{
  public override void Configure(EntityTypeBuilder<User> builder)
  {
    base.Configure(builder);

    builder.HasIndex(user => user.Username).IsUnique();
    builder.Property(user => user.Username).HasColumnType("citext");
    builder.Property(user => user.Username).HasMaxLength(UserLimits.UsernameMaxLength);

    builder.Property(user => user.PasswordHash).HasMaxLength(UserLimits.PasswordHashMaxLength);
    builder.Property(user => user.DisplayName).HasMaxLength(UserLimits.DisplayNameMaxLength);

    builder.ToTable(t =>
      {
        t.HasCheckConstraint("CK_Users_Username_NotBlank",
          "btrim(\"Username\") <> ''");
        t.HasCheckConstraint("CK_Users_DisplayName_NotBlank",
          "\"DisplayName\" IS NULL OR btrim(\"DisplayName\") <> ''");
      });

    builder.HasOne(user => user.Household)
      .WithMany(household => household.Users)
      .HasForeignKey(user => user.HouseholdId)
      .OnDelete(DeleteBehavior.Restrict);
  }
}