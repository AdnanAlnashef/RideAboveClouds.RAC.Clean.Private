using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Persistence.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            var domainUsers = new List<User>();
            int idCounter = 1;

            domainUsers.Add(new User(idCounter++, 0, "be95b123-31f7-4311-ae7d-5ebd2199651c"));

            for (int i = 1; i <= 14; i++)
            {
                string identityId = $"a0000000-0000-0000-0000-0000000000{i:D2}";
                domainUsers.Add(new User(idCounter++, 0, identityId));
            }

            for (int gov = 1; gov <= 14; gov++)
            {
                for (int s = 1; s <= 3; s++)
                {
                    string identityId = $"b0000000-0000-0000-0000-00000000{gov:D2}{s:D2}";
                    domainUsers.Add(new User(idCounter++, 0, identityId));
                }
            }

            for (int gov = 1; gov <= 14; gov++)
            {
                for (int r = 1; r <= 5; r++)
                {
                    string identityId = $"c0000000-0000-0000-0000-00000000{gov:D2}{r:D2}";
                    domainUsers.Add(new User(idCounter++, 0, identityId));
                }
            }

            builder.HasData(domainUsers);
        }
    }
}