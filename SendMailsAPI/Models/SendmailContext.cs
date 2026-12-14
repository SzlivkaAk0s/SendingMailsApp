using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace SendMailsAPI.Models;

public partial class SendmailContext : DbContext
{
    public SendmailContext()
    {
    }

    public SendmailContext(DbContextOptions<SendmailContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Email> Emails { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Email>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("emails", "Sendmail");

            entity.Property(e => e.Body).HasColumnType("text");
            entity.Property(e => e.RegTime)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.Subject).HasMaxLength(50);
            entity.Property(e => e.ToEmail).HasMaxLength(40);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
