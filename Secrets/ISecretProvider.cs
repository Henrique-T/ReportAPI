using System.Threading.Tasks;

namespace ReportAPI.Secrets;

/// <summary>
/// Interface for secret retrieval, e.g., from Azure Key Vault.
/// </summary>
public interface ISecretProvider
{
	/// <summary>
	/// Retrieves a secret value by name.
	/// </summary>
	/// <param name="secretName">The name of the secret.</param>
	/// <returns>The secret value as a string.</returns>
	Task<string> GetSecretAsync(string secretName);
}
