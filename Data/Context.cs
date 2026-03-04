using Microsoft.EntityFrameworkCore;
using ProjetoHexagonal.Domain;

namespace ProjetoHexagonal.Data
{
    public class Context : DbContext
    {
        public Context(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Aluno> Alunos { get; set; }

    }
}
