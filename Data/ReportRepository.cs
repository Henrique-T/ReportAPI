using Microsoft.EntityFrameworkCore;
using ReportAPI.Models;

namespace ReportAPI.Data;

/// <summary>
/// Repository for accessing reports using parameterized queries.
/// </summary>
public class ReportRepository
{
	private readonly ReportDbContext _context;

	public ReportRepository(ReportDbContext context)
	{
		_context = context;
	}

	/// <summary>
	/// Fetches reports filtered by status. If status is null, returns all reports.
	/// </summary>
	public async Task<List<Report>> GetReportsByStatusAsync(string? status)
	{
		if (string.IsNullOrEmpty(status))
		{
			return await _context.Reports.OrderByDescending(r => r.CreatedDate).ToListAsync();
		}
		return await _context.Reports
			.Where(r => r.Status == status)
			.OrderByDescending(r => r.CreatedDate)
			.ToListAsync();
	}

	/// <summary>
	/// Adds a new report to the database.
	/// </summary>
	public async Task<Report> AddReportAsync(Report report)
	{
		_context.Reports.Add(report);
		await _context.SaveChangesAsync();
		return report;
	}
}
