using Contract.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;


namespace Loan.Storage.Entities.EFTableConf;

public class LoanConfiguration : IEntityTypeConfiguration<Loan>
{
    public void Configure(EntityTypeBuilder<Loan> builder)
    {
        // Конвертер: string ⇄ Guid
        var stringToGuidConverter = new ValueConverter<string, Guid>(
            v => Guid.Parse(v),
            v => v.ToString()
        );

        // Конвертер: enum ⇄ string
        var statusToStringConverter = new ValueConverter<LoanStatus, string>(
            v => v.ToString(),
            v => Enum.Parse<LoanStatus>(v)
        );

        builder.HasKey(l => l.Number);

        builder.Property(l => l.Number)
            .HasConversion(stringToGuidConverter)
            .HasColumnType("uuid");

        builder.Property(l => l.Status)
            .HasConversion(statusToStringConverter)
            .HasColumnType("text");

        builder.Property(l => l.Amount)
            .HasColumnType("numeric");

        builder.Property(l => l.TermValue)
            .HasColumnType("integer");

        builder.Property(l => l.InterestValue)
            .HasColumnType("numeric");

        builder.Property(l => l.CreatedAt)
            .HasColumnType("timestamp with time zone");

        builder.Property(l => l.ModifiedAt)
            .HasColumnType("timestamp with time zone");
    }
}