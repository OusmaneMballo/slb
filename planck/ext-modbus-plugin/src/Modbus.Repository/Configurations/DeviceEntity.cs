using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modbus.Repository.Domains;

namespace Modbus.Repository.Configurations
{
    internal class DeviceEntity : IEntityTypeConfiguration<Device>
    {
        public void Configure(EntityTypeBuilder<Device> builder)
        {
            builder.HasKey(x => x.Id);
            builder.HasIndex(x => x.Name)
                .IsUnique();
            builder.Property(x => x.IpAddress)
                .HasMaxLength(15)
                .IsRequired();
            builder.Property(x => x.PortNumber)
                .IsRequired();
            builder.Property<DeviceState>(x => x.state).IsRequired();
            builder.Property(x => x.Configuration);
        }
    }
}
