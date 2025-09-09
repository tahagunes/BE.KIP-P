using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using be.kip.Core.Entities;
using be.kip.Core.Interfaces;
using be.kip.Infrastructure.Data.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace be.kip.Infrastructure.Data
{
    // Explicitly specify all generic type parameters for Identity
    public class ApplicationDbContext : IdentityDbContext<
        AppUser,
        IdentityRole<Guid>,
        Guid,
        CustomUserClaim,
        UserRole,
        IdentityUserLogin<Guid>,
        CustomRoleClaim,
        IdentityUserToken<Guid>>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // DbSets for custom entities
        public DbSet<DecisionFile> DecisionFiles { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<FileTag> FileTags { get; set; }
        public DbSet<CourtFile> CourtFiles { get; set; }
        public DbSet<FileCourtFile> FileCourtFiles { get; set; }

        // Override SaveChanges to update timestamps
        public override int SaveChanges()
        {
            UpdateTimestamps();
            return base.SaveChanges();
        }

        // Override SaveChangesAsync to update timestamps
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            UpdateTimestamps();
            return base.SaveChangesAsync(cancellationToken);
        }

        // Helper method to update timestamps for modified entities
        private void UpdateTimestamps()
        {
            // Get all entities that are tracked by the context
            var entries = ChangeTracker.Entries()
                .Where(e => (e.Entity is IAuditable || e.Entity is BaseEntity));

            // Current time to ensure consistency
            var utcNow = DateTime.UtcNow;

            foreach (var entry in entries)
            {
                // For added entities, set both CreatedAt and UpdatedAt
                if (entry.State == EntityState.Added)
                {
                    if (entry.Entity is IAuditable auditableEntity)
                    {
                        auditableEntity.CreatedAt = utcNow;
                        auditableEntity.UpdatedAt = utcNow;
                    }
                    else if (entry.Entity is BaseEntity baseEntity)
                    {
                        baseEntity.CreatedAt = utcNow;
                        baseEntity.UpdatedAt = utcNow;
                    }
                }
                // For modified entities, update UpdatedAt
                else if (entry.State == EntityState.Modified ||
                        // Important: Also check if any properties are modified, even if state is Unchanged
                        (entry.State == EntityState.Unchanged && entry.Properties.Any(p => p.IsModified)))
                {
                    if (entry.Entity is IAuditable auditableEntity)
                    {
                        auditableEntity.UpdatedAt = utcNow;
                        // Ensure this property is tracked for updates
                        entry.Property("UpdatedAt").IsModified = true;
                    }
                    else if (entry.Entity is BaseEntity baseEntity)
                    {
                        baseEntity.UpdatedAt = utcNow;
                        // Ensure this property is tracked for updates
                        entry.Property("UpdatedAt").IsModified = true;
                    }
                }
            }
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            //Identity
            builder.Entity<AppUser>(entity => entity.ToTable("Users", "Identity"));
            builder.Entity<IdentityRole<Guid>>(entity => entity.ToTable("Roles", "Identity"));

            builder.Entity<UserRole>(entity =>
            {
                entity.ToTable("UserRoles", "Identity");

                // Explicitly define the composite primary key
                entity.HasKey(ur => new { ur.UserId, ur.RoleId });

                // Define the relationship to User
                entity.HasOne(ur => ur.User)
                      .WithMany()
                      .HasForeignKey(ur => ur.UserId)
                      .IsRequired()
                      .OnDelete(DeleteBehavior.Cascade);

                // Define the relationship to Role
                entity.HasOne(ur => ur.Role)
                      .WithMany()
                      .HasForeignKey(ur => ur.RoleId)
                      .IsRequired()
                      .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<IdentityUserLogin<Guid>>(entity => entity.ToTable("UserLogins", "Identity"));
            builder.Entity<IdentityUserToken<Guid>>(entity => entity.ToTable("UserTokens", "Identity"));

            builder.Entity<CustomUserClaim>(entity =>
            {
                entity.ToTable("UserClaims", "Identity");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedNever(); // Otomatik artmasın
            });

            builder.Entity<CustomRoleClaim>(entity =>
            {
                entity.ToTable("RoleClaims", "Identity");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedNever();
            });

            // Configure DecisionFile entity
            builder.Entity<DecisionFile>(entity =>
            {
                entity.ToTable("DecisionFiles", "File");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.FileName)
                      .IsRequired()
                      .HasMaxLength(255);

                entity.Property(e => e.FileType)
                      .IsRequired()
                      .HasMaxLength(50);

                entity.Property(e => e.Content)
                      .HasColumnType("text") // Use 'text' for unlimited length in PostgreSQL
                      .IsRequired();

                // Base entity properties will be configured automatically
                entity.Property(e => e.CreatedAt)
                      .IsRequired();

                entity.Property(e => e.UpdatedAt)
                      .IsRequired();
            });

            // Configure CourtFile entity
            builder.Entity<CourtFile>(entity =>
            {
                entity.ToTable("CourtFiles", "File");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.FileName)
                      .IsRequired()
                      .HasMaxLength(255);
                entity.Property(e => e.FileType)
                      .IsRequired()
                      .HasMaxLength(50);
                entity.Property(e => e.DecisionNo)
                      .IsRequired()
                      .HasMaxLength(100);
                entity.Property(e => e.CourtDate)
                      .IsRequired()
                      .HasMaxLength(50);
                entity.Property(e => e.Content)
                      .HasColumnType("text") // Use 'text' for unlimited length in PostgreSQL
                      .IsRequired();

                // Base entity properties will be configured automatically
                entity.Property(e => e.CreatedAt)
                      .IsRequired();
                entity.Property(e => e.UpdatedAt)
                      .IsRequired();
            });

            // Configure Tag entity
            builder.Entity<Tag>(entity =>
        {
            entity.ToTable("Tags", "File");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name)
                  .IsRequired()
                  .HasMaxLength(100);
            entity.Property(e => e.ParentId)
                  .IsRequired(false); // ParentId is optional
            entity.HasOne(e => e.Parent)
                  .WithMany(t => t.Children)
                  .HasForeignKey(e => e.ParentId)
                  .OnDelete(DeleteBehavior.Restrict); // Prevent cascade delete to avoid deleting children when parent
                                                      // Base entity properties will be configured automatically
            entity.Property(e => e.CreatedAt)
                  .IsRequired();
            entity.Property(e => e.UpdatedAt)
                  .IsRequired();
        });

            // Configure FileTag entity
            builder.Entity<FileTag>(entity =>
            {
                entity.ToTable("FileTags", "File");
                entity.HasKey(e => new { e.Id, e.FileId, e.TagId });
                entity.HasOne(ft => ft.File)
                      .WithMany(f => f.FileTags)
                      .HasForeignKey(ft => ft.FileId)
                      .OnDelete(DeleteBehavior.Cascade);
                // Base entity properties will be configured automatically
                entity.Property(e => e.CreatedAt)
                      .IsRequired();
                entity.Property(e => e.UpdatedAt)
                      .IsRequired();
            });

            // Configure FileCourtFile entity
            builder.Entity<FileCourtFile>(entity =>
            {
                entity.ToTable("FileCourtFiles", "File");
                entity.HasKey(e => new { e.Id, e.FileId, e.CourtId });

                entity.HasOne(fcf => fcf.File)
                      .WithMany(df => df.FileCourtFiles)
                      .HasForeignKey(fcf => fcf.FileId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Base entity properties will be configured automatically
                entity.Property(e => e.CreatedAt)
                      .IsRequired();
                entity.Property(e => e.UpdatedAt)
                      .IsRequired();
            });

            // Define consistent GUIDs for seed data
            Guid adminRoleId = Guid.Parse("fa1c88f0-e61c-4ccf-8df9-6f4dd4c5d1cc");
            Guid userRoleId = Guid.Parse("7eec7605-6bf0-4759-abd4-5c03abadd9d7");

            Guid adminUserId = Guid.Parse("8e445865-a24d-4543-a6c6-9443d048cdb9");
            Guid regularUserId = Guid.Parse("cde8455b-89ab-4e9b-bfd0-8dfca25939aa");

            // Set current time for seed data timestamps
            DateTime seedTime = DateTime.UtcNow;

            var roleAdmin = new IdentityRole<Guid>
            {
                Id = adminRoleId,
                Name = "Admin",
                NormalizedName = "ADMIN",
                ConcurrencyStamp = Guid.NewGuid().ToString()
            };
            var roleUser = new IdentityRole<Guid>
            {
                Id = userRoleId,
                Name = "User",
                NormalizedName = "USER",
                ConcurrencyStamp = Guid.NewGuid().ToString()
            };

            // Seed roles
            builder.Entity<IdentityRole<Guid>>().HasData(
                roleAdmin,
                roleUser
            );

            var userAdmin = new AppUser
            {
                Id = adminUserId,
                UserName = "admin",
                NormalizedUserName = "ADMIN",
                Email = "admin@example.com",
                NormalizedEmail = "ADMIN@EXAMPLE.COM",
                EmailConfirmed = true,
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString(),
                PasswordHash = new PasswordHasher<AppUser>().HashPassword(new AppUser(), "TempPassword123!")
            };
            var userUser = new AppUser
            {
                Id = regularUserId,
                UserName = "user",
                NormalizedUserName = "USER",
                Email = "user@example.com",
                NormalizedEmail = "USER@EXAMPLE.COM",
                EmailConfirmed = true,
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString(),
                PasswordHash = new PasswordHasher<AppUser>().HashPassword(new AppUser(), "TempPassword123!")
            };

            // Seed users
            builder.Entity<AppUser>().HasData(
                userAdmin,
                userUser
            );

            // Seed user roles
            builder.Entity<UserRole>().HasData(
                new UserRole
                {
                    RoleId = roleAdmin.Id,
                    UserId = userAdmin.Id
                },
                new UserRole
                {
                    RoleId = roleUser.Id,
                    UserId = userUser.Id
                }
            );

            // Define consistent GUIDs for tag seed data
            Guid illerTagId = Guid.Parse("01adef3e-c240-47a8-b5fd-1c0b713e0d9a");

            Guid isTanimTagId = Guid.Parse("ca67e31d-3c64-41c9-afb1-d44afae5b118");
            // Child tags for "İş Tanımları"
            Guid danismanlikHizmetTagId = Guid.Parse("76e0d1b5-4fb1-4dc2-84c3-b3139b35c4ad");
            Guid hizmetAlimTagId = Guid.Parse("e0950bb6-2e1b-41c9-bc21-476124356f84");
            Guid malAlimTagId = Guid.Parse("4b74e94a-3bf8-43a7-be2c-c8bf2b3f5369");
            Guid yapimIsiTagId = Guid.Parse("d4ec5fcf-e69f-4c92-9bf3-a9bfb73d096a");

            Guid kategorilerTagId = Guid.Parse("d35eccd6-9dd7-4c79-a6e1-16f2c0909051");

            Guid kurumlarTagId = Guid.Parse("8fa6f60e-7343-4afa-a388-f5db6c7403ac");

            Guid yillarTagId = Guid.Parse("a038c942-0003-4d0e-9696-a88e6eeac8b5");



            // Define GUIDs for each city under İLLER
            Guid adanaTagId = Guid.Parse("b5a6d1a2-e73e-4c9c-8c1f-1a6d9d7d3b01");
            Guid adiyamanTagId = Guid.Parse("0cd0f520-7281-44e7-8a09-d2b25fdc84d7");
            Guid afyonTagId = Guid.Parse("8a1c2556-426b-4e92-9b7e-91bfb992e7ee");
            Guid agriTagId = Guid.Parse("9d498f8a-b2c9-4e6b-a709-fb8dc1b0db23");
            Guid amasyaTagId = Guid.Parse("d2407c4f-5c9e-4d64-9564-b1bc55e1e7cd");
            Guid ankaraTagId = Guid.Parse("ec4a8f6e-8f1c-4ac7-8b6b-f6b07e72a5aa");
            Guid antalyaTagId = Guid.Parse("89e52c34-3f43-4d89-9706-b8ab1f0fc55f");
            Guid artvinTagId = Guid.Parse("490ac430-8e8c-44ad-aedb-c2b70b8f4f3f");
            Guid aydinTagId = Guid.Parse("69db5c31-14c1-4f85-bc72-5291e244938f");
            Guid balikesirTagId = Guid.Parse("b3edc1e9-569f-4385-a54a-f3b0736e8231");
            Guid bilecikTagId = Guid.Parse("bf3e3938-01ab-4a43-a1b2-d72b4792f370");
            Guid bingolTagId = Guid.Parse("b0a86927-1304-4c73-8751-3a5b8c6d6129");
            Guid bitlisTagId = Guid.Parse("81f1f4bc-4b7a-43a5-950a-23b70c7fc42b");
            Guid boluTagId = Guid.Parse("8c09a6c7-b9b0-4748-b3b0-1a9a2f9e3771");
            Guid burdurTagId = Guid.Parse("0c0e64b4-b86b-4e03-bf8b-cb53d2ff87b7");
            Guid bursaTagId = Guid.Parse("4c7e23a0-76b1-47c3-a123-9b7903fc1d79");
            Guid canakkaleTagId = Guid.Parse("857a4461-748e-4994-b7b1-dc23289194de");
            Guid cankiriTagId = Guid.Parse("8c3520f4-efdc-426a-82f7-3bd155e3dbd6");
            Guid corumTagId = Guid.Parse("42a3aa4e-b1e3-4e06-a508-2ffbd008d64d");
            Guid denizliTagId = Guid.Parse("19d67a6f-f6e0-4956-a91a-509020452295");
            Guid diyarbakirTagId = Guid.Parse("2f7b9a84-3bb0-40c3-9e1c-7aaf84dd850e");
            Guid edirneTagId = Guid.Parse("2b1c93e3-8cc2-44d2-ae7a-b08dd40ebc58");
            Guid elazigTagId = Guid.Parse("e9949938-b58f-4f64-bc95-30ec2f168de0");
            Guid erzincanTagId = Guid.Parse("a531165f-c1e9-49b5-a712-2970ac3cf378");
            Guid erzurumTagId = Guid.Parse("1e14b0cb-7722-4e0b-a410-83a3d9a2326c");
            Guid eskisehirTagId = Guid.Parse("73929829-3e65-46d4-b7d2-7b1df28eb4c0");
            Guid gaziantepTagId = Guid.Parse("a0dfb4b6-40e8-4306-a1f6-e995b3b56110");
            Guid giresunTagId = Guid.Parse("c5e0d226-b0f1-4e4a-8f92-c3883e31c250");
            Guid gumushaneTagId = Guid.Parse("9ae7c8a7-8cc6-4fc5-9a11-b18ce41370d2");
            Guid hakkariTagId = Guid.Parse("0e3a8147-cf29-4491-879f-37b32b387fd7");
            Guid hatayTagId = Guid.Parse("d0f190be-5294-4431-88a0-d83c7b40de61");
            Guid ispartaTagId = Guid.Parse("d5aa80c9-71d5-4c1c-9ccf-77973d5a6674");
            Guid mersinTagId = Guid.Parse("2434acff-580d-4cf3-b5c0-2bb3e48e16fc");
            Guid istanbulTagId = Guid.Parse("f5dc473e-0c93-4e5a-a4b2-7cdd15b1a70c");
            Guid izmirTagId = Guid.Parse("1b354ee3-bd63-4907-9375-cfd6d87150cb");
            Guid karsTagId = Guid.Parse("f36044b6-2a14-4d90-8df0-54a14f7aeafd");
            Guid kastamonuTagId = Guid.Parse("f2b68e1b-c4cc-42be-bda4-7e3eb7a32b4f");
            Guid kayseriTagId = Guid.Parse("64dc4df3-6bd5-442e-9a46-631256f2d84d");
            Guid kirklareliTagId = Guid.Parse("66d02915-8828-46ae-9a4e-fbd5ae76a9ae");
            Guid kirsehirTagId = Guid.Parse("0211d5d4-95ee-4968-a9f1-3a87cb6a3fc1");
            Guid kocaeliTagId = Guid.Parse("f4be5d7a-b944-4866-b49c-38ef9c858348");
            Guid konyaTagId = Guid.Parse("3e42227e-b2a7-4d5a-a248-0464c6d1fcb6");
            Guid kutahyaTagId = Guid.Parse("0e76119e-4d77-4d6b-b1b4-0c52b497e144");
            Guid malatyaTagId = Guid.Parse("e7d9e45e-d4fd-44b8-9d99-09bfb61e8d13");
            Guid manisaTagId = Guid.Parse("c3ef5ea7-7b93-4aa6-b50e-3a1f9cd44f8d");
            Guid kahramanmarasTagId = Guid.Parse("ed3c9382-79f2-4adf-80dc-9240e09ec2f0");
            Guid mardinTagId = Guid.Parse("9c89b1a6-c279-4f62-83f9-c740771bd165");
            Guid muglaTagId = Guid.Parse("e0e453bb-4f96-486c-9d3a-5f7a753377b1");
            Guid musTagId = Guid.Parse("b574451e-73e3-44f4-a6e7-3c003cb7db43");
            Guid nevsehirTagId = Guid.Parse("e5312d0b-ccae-472c-b70a-5f7a1c6f4537");
            Guid nigdeTagId = Guid.Parse("cfccf7ab-93cf-4a37-9dc6-0135cfb9649a");
            Guid orduTagId = Guid.Parse("d2b79b67-3cb2-4a13-a17e-bc4df758a6aa");
            Guid rizeTagId = Guid.Parse("65d37788-4f92-41f9-b754-44dc2ec3393f");
            Guid sakaryaTagId = Guid.Parse("78bbcb80-2999-4b9c-9356-f80a11851a9c");
            Guid samsunTagId = Guid.Parse("3769f918-b9d8-4950-b35f-f1b9fa3cdd24");
            Guid siirtTagId = Guid.Parse("3a60dcf4-7c70-404e-a5c7-c23874db30a6");
            Guid sinopTagId = Guid.Parse("63531e07-0b9f-49ae-bba9-d7012fe8be14");
            Guid sivasTagId = Guid.Parse("73c0e236-fd6c-4a0c-b62e-5a6c9f3d79b9");
            Guid tekirdagTagId = Guid.Parse("7a59d36e-d28d-4f7d-b2e2-b705f54ec498");
            Guid tokatTagId = Guid.Parse("e3d002cb-d9d5-4078-8a68-3769b1ab8616");
            Guid trabzonTagId = Guid.Parse("0f127e06-8cc1-4cb5-8c48-5206f893eff3");
            Guid tunceliTagId = Guid.Parse("e4631056-fc7e-4667-87c7-3e457a3765c7");
            Guid sanliurfaTagId = Guid.Parse("4b6a3ae9-cd98-4f02-8773-48db378fcbe9");
            Guid usakTagId = Guid.Parse("8a4d1983-3e12-407e-8736-c51a6e23960d");
            Guid vanTagId = Guid.Parse("d0dc171f-dcbb-4645-a187-2be2a03e2049");
            Guid yozgatTagId = Guid.Parse("b858cf62-4d37-4717-9c89-8a58f3b86f7a");
            Guid zonguldakTagId = Guid.Parse("6a5a92a0-0a6f-4c42-96f1-65bb1e2faace");
            Guid aksarayTagId = Guid.Parse("4f52c7c7-6c66-4687-94f3-6c1a16e880d6");
            Guid bayburtTagId = Guid.Parse("31f2549d-0461-4c1c-b3d9-633ae0134b5d");
            Guid karamanTagId = Guid.Parse("3e4f5a62-8e49-4e42-8f3d-5df60b7c5e8e");
            Guid kirikkaleTagId = Guid.Parse("b11b3997-1161-44d7-bd3b-301f32a98abf");
            Guid batmanTagId = Guid.Parse("fa3aeb41-297e-4875-99e5-d5c46b6ad5a5");
            Guid sirnakTagId = Guid.Parse("c94a39e2-346b-4602-8690-1e82a40bd264");
            Guid bartinTagId = Guid.Parse("416f1ed7-9c13-4dc1-85aa-bc345fc55990");
            Guid ardahanTagId = Guid.Parse("6b5cf099-f648-43ff-9d6c-3364b3bbd48a");
            Guid igdirTagId = Guid.Parse("8fa2f754-91b4-44d5-8bfa-c14e3b1c21cd");
            Guid yalovaTagId = Guid.Parse("8a089e7a-4c23-46d8-aeb1-1c01e25a7c3c");
            Guid karabukTagId = Guid.Parse("215f3461-b6e2-4520-9c14-00926c20f63d");
            Guid kilisTagId = Guid.Parse("4783e529-5804-4d14-a75e-88de9a1e18c6");
            Guid osmaniyeTagId = Guid.Parse("c916bc41-5ee3-4a6d-b032-0b30f517ebc8");
            Guid duzceTagId = Guid.Parse("96fbe72f-b579-40de-b556-34d1e4bdf0d5");

            // Seed default tags
            builder.Entity<Tag>().HasData(
                // Root tags
                new Tag { Id = illerTagId, Name = "İLLER", ParentId = null, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = adanaTagId, Name = "Adana", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = adiyamanTagId, Name = "Adıyaman", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = afyonTagId, Name = "Afyonkarahisar", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = agriTagId, Name = "Ağrı", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = aksarayTagId, Name = "Aksaray", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = amasyaTagId, Name = "Amasya", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = ankaraTagId, Name = "Ankara", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = antalyaTagId, Name = "Antalya", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = ardahanTagId, Name = "Ardahan", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = artvinTagId, Name = "Artvin", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = aydinTagId, Name = "Aydın", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = balikesirTagId, Name = "Balıkesir", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = bartinTagId, Name = "Bartın", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = batmanTagId, Name = "Batman", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = bayburtTagId, Name = "Bayburt", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = bilecikTagId, Name = "Bilecik", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = bingolTagId, Name = "Bingöl", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = bitlisTagId, Name = "Bitlis", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = boluTagId, Name = "Bolu", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = burdurTagId, Name = "Burdur", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = bursaTagId, Name = "Bursa", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = canakkaleTagId, Name = "Çanakkale", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = cankiriTagId, Name = "Çankırı", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = corumTagId, Name = "Çorum", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = denizliTagId, Name = "Denizli", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = diyarbakirTagId, Name = "Diyarbakır", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = duzceTagId, Name = "Düzce", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = edirneTagId, Name = "Edirne", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = elazigTagId, Name = "Elazığ", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = erzincanTagId, Name = "Erzincan", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = erzurumTagId, Name = "Erzurum", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = eskisehirTagId, Name = "Eskişehir", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = gaziantepTagId, Name = "Gaziantep", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = giresunTagId, Name = "Giresun", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = gumushaneTagId, Name = "Gümüşhane", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = hakkariTagId, Name = "Hakkari", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = hatayTagId, Name = "Hatay", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = igdirTagId, Name = "Iğdır", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = ispartaTagId, Name = "Isparta", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = istanbulTagId, Name = "İstanbul", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = izmirTagId, Name = "İzmir", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = kahramanmarasTagId, Name = "Kahramanmaraş", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = karabukTagId, Name = "Karabük", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = karamanTagId, Name = "Karaman", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = karsTagId, Name = "Kars", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = kastamonuTagId, Name = "Kastamonu", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = kayseriTagId, Name = "Kayseri", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = kilisTagId, Name = "Kilis", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = kirikkaleTagId, Name = "Kırıkkale", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = kirklareliTagId, Name = "Kırklareli", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = kirsehirTagId, Name = "Kırşehir", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = kocaeliTagId, Name = "Kocaeli", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = konyaTagId, Name = "Konya", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = kutahyaTagId, Name = "Kütahya", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = malatyaTagId, Name = "Malatya", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = manisaTagId, Name = "Manisa", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = mardinTagId, Name = "Mardin", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = mersinTagId, Name = "Mersin", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = muglaTagId, Name = "Muğla", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = musTagId, Name = "Muş", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = nevsehirTagId, Name = "Nevşehir", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = nigdeTagId, Name = "Niğde", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = orduTagId, Name = "Ordu", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = osmaniyeTagId, Name = "Osmaniye", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = rizeTagId, Name = "Rize", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = sakaryaTagId, Name = "Sakarya", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = samsunTagId, Name = "Samsun", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = sanliurfaTagId, Name = "Şanlıurfa", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = siirtTagId, Name = "Siirt", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = sinopTagId, Name = "Sinop", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = sirnakTagId, Name = "Şırnak", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = sivasTagId, Name = "Sivas", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = tekirdagTagId, Name = "Tekirdağ", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = tokatTagId, Name = "Tokat", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = trabzonTagId, Name = "Trabzon", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = tunceliTagId, Name = "Tunceli", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = usakTagId, Name = "Uşak", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = vanTagId, Name = "Van", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = yalovaTagId, Name = "Yalova", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = yozgatTagId, Name = "Yozgat", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = zonguldakTagId, Name = "Zonguldak", ParentId = illerTagId, CreatedAt = seedTime, UpdatedAt = seedTime },

                new Tag { Id = isTanimTagId, Name = "İŞ TANIMLARI", ParentId = null, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = danismanlikHizmetTagId, Name = "DANIŞMANLIK HİZMET ALIM İŞİ", ParentId = isTanimTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = hizmetAlimTagId, Name = "HİZMET ALIM İŞİ", ParentId = isTanimTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = malAlimTagId, Name = "MAL ALIM İŞİ", ParentId = isTanimTagId, CreatedAt = seedTime, UpdatedAt = seedTime },
                new Tag { Id = yapimIsiTagId, Name = "YAPIM İŞİ", ParentId = isTanimTagId, CreatedAt = seedTime, UpdatedAt = seedTime },

                new Tag { Id = kategorilerTagId, Name = "KATEGORİLER", ParentId = null, CreatedAt = seedTime, UpdatedAt = seedTime },

                new Tag { Id = kurumlarTagId, Name = "KURUMLAR", ParentId = null, CreatedAt = seedTime, UpdatedAt = seedTime },

                new Tag { Id = yillarTagId, Name = "YILLAR", ParentId = null, CreatedAt = seedTime, UpdatedAt = seedTime }
               );
        }
    }
}