using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Models;

namespace WebApplication2.Data
{
    public class WebApplication2Context(DbContextOptions<WebApplication2Context> options) : IdentityDbContext(options)
    {
        public DbSet<Genre> Genre { get; set; } = default!;
        public DbSet<Movie> Movie { get; set; } = default!;
    }
}

