using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MiniELearning.Models;

namespace MiniELearning.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Lesson> Lessons => Set<Lesson>();
    public DbSet<LessonContent> LessonContents => Set<LessonContent>();
    public DbSet<FAQ> FAQs => Set<FAQ>();
    public DbSet<InstructorRequest> InstructorRequests => Set<InstructorRequest>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<Wishlist> Wishlist => Set<Wishlist>();
    public DbSet<LessonProgress> LessonProgress => Set<LessonProgress>();
    public DbSet<Review> Reviews => Set<Review>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        base.OnModelCreating(model);
        model.Entity<Category>().HasIndex(c => c.Name).IsUnique();

        var course = model.Entity<Course>();
        course.HasOne<Category>().WithMany().HasForeignKey(c => c.CategoryId);
        course.HasOne<ApplicationUser>().WithMany().HasForeignKey(c => c.InstructorId)
            .OnDelete(DeleteBehavior.NoAction);
        course.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Courses_Capacity", "[Capacity] > 0");
            t.HasCheckConstraint("CK_Courses_Level", "[Level] IN (0, 1, 2)");
            t.HasCheckConstraint("CK_Courses_Status", "[Status] IN (0, 1, 2)");
        });

        var lesson = model.Entity<Lesson>();
        lesson.HasOne<Course>().WithMany().HasForeignKey(l => l.CourseId);
        lesson.HasAlternateKey(l => new { l.CourseId, l.Id });

        var content = model.Entity<LessonContent>();
        content.HasOne<Lesson>().WithMany().HasForeignKey(c => c.LessonId);
        content.ToTable(t => t.HasCheckConstraint("CK_LessonContents_Kind", "[Kind] IN (0, 1, 2)"));
        model.Entity<FAQ>().HasOne<Course>().WithMany().HasForeignKey(f => f.CourseId);

        var request = model.Entity<InstructorRequest>();
        request.HasOne<ApplicationUser>().WithMany().HasForeignKey(r => r.ApplicantId);
        request.HasOne<ApplicationUser>().WithMany().HasForeignKey(r => r.ReviewedById)
            .OnDelete(DeleteBehavior.NoAction);
        request.HasIndex(r => r.ApplicantId).IsUnique().HasFilter("[Status] = 0");
        request.ToTable(t => t.HasCheckConstraint("CK_InstructorRequests_Status", "[Status] IN (0, 1, 2)"));

        var enrollment = model.Entity<Enrollment>();
        enrollment.HasKey(e => new { e.StudentId, e.CourseId });
        enrollment.HasOne<ApplicationUser>().WithMany().HasForeignKey(e => e.StudentId);
        enrollment.HasOne<Course>().WithMany().HasForeignKey(e => e.CourseId);

        var wishlist = model.Entity<Wishlist>();
        wishlist.HasKey(w => new { w.StudentId, w.CourseId });
        wishlist.HasOne<ApplicationUser>().WithMany().HasForeignKey(w => w.StudentId);
        wishlist.HasOne<Course>().WithMany().HasForeignKey(w => w.CourseId);

        var progress = model.Entity<LessonProgress>();
        progress.HasKey(p => new { p.StudentId, p.CourseId, p.LessonId });
        // The lesson and enrollment must belong to the same course.
        progress.HasOne<Lesson>().WithMany().HasForeignKey(p => new { p.CourseId, p.LessonId })
            .HasPrincipalKey(l => new { l.CourseId, l.Id });
        // Delete progress explicitly when removing an enrollment to avoid two cascade paths.
        progress.HasOne<Enrollment>().WithMany().HasForeignKey(p => new { p.StudentId, p.CourseId })
            .OnDelete(DeleteBehavior.NoAction);

        var review = model.Entity<Review>();
        review.HasOne<Enrollment>().WithMany().HasForeignKey(r => new { r.StudentId, r.CourseId });
        review.HasIndex(r => new { r.StudentId, r.CourseId }).IsUnique().HasFilter("[Rating] IS NOT NULL");
        review.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Reviews_Rating", "[Rating] BETWEEN 1 AND 5");
            t.HasCheckConstraint("CK_Reviews_Content", "[Rating] IS NOT NULL OR COALESCE(LEN(TRIM([Text])), 0) > 0");
        });
    }
}
