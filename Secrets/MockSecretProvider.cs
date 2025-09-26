using System.Threading.Tasks;

namespace ReportAPI.Secrets;

/// <summary>
/// Mock implementation of ISecretProvider that returns a hardcoded connection string.
/// </summary>
public class MockSecretProvider : ISecretProvider
{
	public Task<string> GetSecretAsync(string secretName)
	{
		// Simulate retrieving a connection string from Azure Key Vault
		// For demonstration, return a hardcoded connection string (LocalDB example)
		var connectionString = "Server=(localdb)\\mssqllocaldb;Database=ReportDb;Trusted_Connection=True;MultipleActiveResultSets=true";
		return Task.FromResult(connectionString);
	}
}
