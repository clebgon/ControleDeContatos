using ControleDeContatos.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ControleDeContatos.Data.Map
{
    public class ContatoMap : IEntityTypeConfiguration<ContatoModel>
    {
        public void Configure(EntityTypeBuilder<ContatoModel> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Nome)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(x => x.Email)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(x => x.Celular)
                   .IsRequired()
                   .HasMaxLength(20);

            // 🔴 RELACIONAMENTO CORRETO 1:N
            builder.HasOne(x => x.Usuario)
                   .WithMany(u => u.Contatos)
                   .HasForeignKey(x => x.UsuarioId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
