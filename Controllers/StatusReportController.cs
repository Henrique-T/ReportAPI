using Microsoft.AspNetCore.Mvc;
using ReportAPI.Models;
using ReportAPI.Data;
using System.Threading.Tasks;

namespace ReportAPI.Controllers;

/// <summary>
/// Controller for managing reports using a database.
/// </summary>
[ApiController]
[Route("api/reports")]
public class StatusReportController : ControllerBase
{
	private readonly ReportRepository _repository;

	public StatusReportController(ReportRepository repository)
	{
		_repository = repository;
	}

	/// <summary>
	/// GET /api/reports?status={status}
	/// Returns a list of reports filtered by their status. If no status is provided, returns all reports.
	/// </summary>
	[HttpGet]
	public async Task<ActionResult<IEnumerable<Report>>> Get([FromQuery] string? status)
	{
		var reports = await _repository.GetReportsByStatusAsync(status);
		return Ok(reports);
	}

	/// <summary>
	/// Request model for creating a new report.
	/// </summary>
	public class CreateReportRequest
	{
		public string Title { get; set; } = string.Empty;
		public string Content { get; set; } = string.Empty;
		public string Status { get; set; } = string.Empty;
	}

	/// <summary>
	/// POST /api/reports
	/// Creates a new report.
	/// </summary>
	[HttpPost]
	public async Task<ActionResult<Report>> Post([FromBody] CreateReportRequest request)
	{
		// Create a new report entity
		var report = new Report
		{
			Title = request.Title,
			Content = request.Content,
			Status = request.Status,
			CreatedDate = DateTime.UtcNow
		};

		await _repository.AddReportAsync(report);
		// Return the created report with 201 status
		return CreatedAtAction(nameof(Get), new { id = report.Id }, report);
	}
}
