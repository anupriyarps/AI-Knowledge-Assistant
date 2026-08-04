using AIKnowledgeAssistant.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AIKnowledgeAssistant.Api.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
}