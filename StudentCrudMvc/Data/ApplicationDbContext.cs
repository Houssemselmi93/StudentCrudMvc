using Microsoft.EntityFrameworkCore;
using StudentCrudMvc.Models;
using System.Collections.Generic;
namespace StudentCrudMvc.Data
{
    // But : représenter la connexion avec la base de données
    // et dire à EF Core quelles entités (tables) il doit gérer
    public class ApplicationDbContext : DbContext
    {
        // Constructeur : EF Core utilise les options (connexion, etc.)
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext>
       options)
        : base(options)
        {
        }
        // DbSet<Student> : représente la table Students en base de données
        public DbSet<Student> Students { get; set; }
    }
}
