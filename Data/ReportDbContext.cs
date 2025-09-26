using Microsoft.EntityFrameworkCore;
using ReportAPI.Models;

namespace ReportAPI.Data;

/// <summary>
/// Entity Framework DbContext for the Reports database.
/// </summary>
public class ReportDbContext : DbContext
{
	public ReportDbContext(DbContextOptions<ReportDbContext> options) : base(options) { }

	public DbSet<Report> Reports => Set<Report>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		// Configure the Reports table schema
		modelBuilder.Entity<Report>(entity =>
		{
			entity.ToTable("Reports");
			entity.HasKey(r => r.Id);
			entity.Property(r => r.Id).ValueGeneratedOnAdd();
			entity.Property(r => r.Title).HasMaxLength(200).IsRequired();
			entity.Property(r => r.Content).HasColumnType("nvarchar(max)");
			entity.Property(r => r.Status).HasMaxLength(50);
			entity.Property(r => r.CreatedDate).HasColumnType("datetime");
		});
	}
}
