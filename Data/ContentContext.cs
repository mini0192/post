using Content.Models;
using Microsoft.EntityFrameworkCore;

namespace Content.Datas;

public class ContentContext : DbContext
{
    public ContentContext(DbContextOptions<ContentContext> options) : base(options) { }
    public DbSet<Post> Posts { get; set; }
}