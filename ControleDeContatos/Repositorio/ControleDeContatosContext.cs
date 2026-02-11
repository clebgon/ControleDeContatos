using Microsoft.EntityFrameworkCore;
using ControleDeContatos.Models;

namespace ControleDeContatos.Repositorio
{
    public class ControleDeContatosContext : DbContext
    {
        public ControleDeContatosContext(
            DbContextOptions<ControleDeContatosContext> options)
            : base(options)
        {
        }

        public DbSet<UsuarioModel> Usuarios { get; set; }
        public DbSet<ContatoModel> Contatos { get; set; }
    }
}
