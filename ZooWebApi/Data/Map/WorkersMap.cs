using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZooWebApi.Models;

namespace ZooWebApi.Data.Map
{
    public class WorkersMap : IEntityTypeConfiguration<WorkersModel>
    {
        public void Configure(EntityTypeBuilder<WorkersModel> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).IsRequired();
            builder.Property(x => x.Email).IsRequired();
            builder.Property(x => x.Role).IsRequired();
            builder.Property(x => x.TelephoneNumber);
        }
    }
}
