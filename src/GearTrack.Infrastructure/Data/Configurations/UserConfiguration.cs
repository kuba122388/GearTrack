using GearTrack.Domain.Common.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GearTrack.Infrastructure.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(u => u.FirstName)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(u => u.LastName)
            .IsRequired()
            .HasMaxLength(50);
        builder.Property(u => u.CreatedAt)
            .IsRequired();

        builder.OwnsOne(u => u.Addresses, addressCollectionBuilder =>
        {
            addressCollectionBuilder.ToJson();
            addressCollectionBuilder.OwnsMany(ac => ac.Addresses);
            addressCollectionBuilder.Navigation(ac => ac.Addresses).HasField("_addresses");
        });

        builder.OwnsOne(u => u.Contacts, contactCollectionBuilder =>
        {
            contactCollectionBuilder.ToJson();
            contactCollectionBuilder.OwnsMany(cc => cc.Contacts);
            contactCollectionBuilder.Navigation(cc => cc.Contacts).HasField("_contacts");
        });
    }
}