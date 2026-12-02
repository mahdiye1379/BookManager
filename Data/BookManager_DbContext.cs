using BookManager.Domain.Model;
using BookManager.Domain.Model.Books;
using BookManager.Infrastructure.Users.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BookManager.Infrastructure
{
    public class BookManager_DbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
    {
        
        public BookManager_DbContext(DbContextOptions options) :base(options)
        {

        }

        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<Comment>()
                    .HasOne<ApplicationUser>()
                    .WithMany().HasForeignKey(x=>x.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

            
        }
    }
}
