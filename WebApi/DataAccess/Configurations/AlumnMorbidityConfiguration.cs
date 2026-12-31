using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations
{
    public class AlumnMorbidityConfiguration : IEntityTypeConfiguration<AlumnMorbidity>
    {
        public void Configure(EntityTypeBuilder<AlumnMorbidity> b)
            => b.HasKey(x => new { x.AlumnId, x.MorbidityId });
    }
}
