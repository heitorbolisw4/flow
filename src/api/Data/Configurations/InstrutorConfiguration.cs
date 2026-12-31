using api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace api.Data.Configurations;

public class InstrutorConfiguration : IEntityTypeConfiguration<Instrutor>
{
    public void Configure(EntityTypeBuilder<Instrutor> builder)
    {
        builder.ToTable("Instrutores");

        builder.HasKey(i => i.Id);

        builder.Property(i => i.Nome)
            .IsRequired()
            .HasMaxLength(Instrutor.NomeMaxLength);

        // Apenas dígitos: DDD + número (10 ou 11)
        builder.Property(i => i.Telefone)
            .IsRequired()
            .HasMaxLength(11);

        // Armazenado como texto para manter o banco legível (ex.: "CorrecaoPostural")
        builder.Property(i => i.Especialidade)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.Property(i => i.Ativo)
            .IsRequired();

        // Um usuário possui no máximo um instrutor
        builder.HasOne(i => i.User)
            .WithOne()
            .HasForeignKey<Instrutor>(i => i.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(i => i.UserId).IsUnique();
    }
}
