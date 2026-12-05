using Microsoft.EntityFrameworkCore;
using StudentHobbyAPI.Models;

namespace StudentHobbyAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Hobby> Hobbies { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>().HasData(
                new Student
                {
                    Id = 1,
                    FullName = "Jillian Adkins",
                    CollegeProgram = "UC Information Technology Certificate",
                    YearInProgram = "Second Year",
                    FavoriteMajorCourse = "Web Development",
                    FavoriteElectiveCourse = "N/A"
                }
            );

            modelBuilder.Entity<Hobby>().HasData(
                new Hobby
                {
                    Id = 1,
                    HobbyName = "Shirt Printing",
                    Description = "Making custom shirts",
                    Equipment = "DTF Printer",
                    SkillLevel = "Advanced",
                    Category = "Crafting"
                },
                new Hobby
                {
                    Id = 2,
                    HobbyName = "Laser Engraving",
                    Description = "Engraving custom products",
                    Equipment = "xTool F1",
                    SkillLevel = "Intermediate",
                    Category = "Crafting"
                }
            );
        }
    }
}
