using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modbus.Repository.Domains;

namespace Modbus.Repository.Configurations
{
    internal class DeviceConfigurationEntity : IEntityTypeConfiguration<DeviceConfiguration>
    {
        public void Configure(EntityTypeBuilder<DeviceConfiguration> builder)
        {
            builder.HasKey(x => x.Id);
            builder.HasIndex(x => x.Title).IsUnique();
            builder.Property(x => x.UserName);
            builder.Property(x => x.Configuration);
            builder.Property(x => x.CreatedAt);
        }
    }
}
