using Microsoft.EntityFrameworkCore;
using piedteam_net1_2_hocmienphi.repository.entity;

namespace piedteam_net1_2_hocmienphi.repository
{
    public class AppDbContext : DbContext
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<User>  Users { get; set; }
        public DbSet<Mentor>   Mentors { get; set; }
        public DbSet<MentorCategory>  MentorCategorys { get; set; }
        
        public AppDbContext(DbContextOptions<AppDbContext> options) 
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>(builder =>
            {
                var categoryData = new List<Category>()
                {
                    new Category()
                    {
                        Id = Guid.Parse("00000000-0000-0000-0000-000000000001"),
                        Name = "Programming",
                        ParentId = null
                    },
                    new Category()
                    {
                        Id = Guid.Parse("00000000-0000-0000-0000-000000000002"),
                        Name = "Economy",
                        ParentId = null
                    },
                    new Category()
                    {
                        Id = Guid.Parse("00000000-0000-0000-0000-000000000003"),
                        Name = "Design",
                        ParentId = null
                    },
                };
                
                builder.HasData(categoryData);
            });
            
            modelBuilder.Entity<User>(builder =>
            {
                builder.Property(h => h.FirstName)
                    .IsRequired()
                    .HasMaxLength(150);
                
                builder.Property(h => h.LastName)
                    .IsRequired()
                    .HasMaxLength(150);
                
                builder.Property(h => h.Role)
                    .IsRequired()
                    .HasMaxLength(150);
                
                builder.Property(m => m.Email)
                    .IsRequired()
                    .HasMaxLength(150);
                builder.HasIndex(m => m.Email)
                    .IsUnique();
                
            });

            modelBuilder.Entity<Mentor>(builder =>
            {
                builder
                    .HasMany(m => m.Users)
                    .WithOne(p => p.Mentor)
                    .HasForeignKey(m => m.Id)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // modelBuilder.Entity<Category>(builder =>
            // {
            //     builder
            //         .HasOne(m => m.MentorCategories)
            //         .WithMany(p => p.Category)
            //         .HasForeignKey(m => m.Id)
            //         .OnDelete(DeleteBehavior.Cascade);
            //     
            // });

        }
    }
}