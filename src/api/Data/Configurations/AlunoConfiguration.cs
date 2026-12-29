using api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace api.Data.Configurations;

public class AlunoConfiguration : IEntityTypeConfiguration<Aluno>
{
    public void Configure(EntityTypeBuilder<Aluno> builder)
    {
        builder.ToTable("Alunos");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Telefone)
            .IsRequired()
            .HasMaxLength(11);

        builder.Property(a => a.Observcoes)
            .HasMaxLength(Aluno.ObservacoesMaxLength);

        builder.Property(a => a.DataNascimento)
            .IsRequired();

        builder.Property(a => a.Ativo)
            .IsRequired();

        // Um usuário possui no máximo um aluno
        builder.HasOne(a => a.User)
            .WithOne()
            .HasForeignKey<Aluno>(a => a.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(a => a.UserId).IsUnique();
    }
}
