using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using SalesERP.UI.Dtos.Authentication;

namespace SalesERP.UI.Authentication;

public sealed class TokenRefreshCoordinator
{
    private readonly ConcurrentDictionary<
        string,
        Lazy<Task<TokenResponse?>>> _refreshOperations = new();

    public async Task<TokenResponse?> RefreshAsync(
        string refreshToken,
        Func<Task<TokenResponse?>> refreshAction)
    {
        var key = HashToken(refreshToken);

        var operation = _refreshOperations.GetOrAdd(
            key,
            _ => new Lazy<Task<TokenResponse?>>(
                refreshAction,
                LazyThreadSafetyMode.ExecutionAndPublication));

        try
        {
            return await operation.Value;
        }
        finally
        {
            _ = RemoveLaterAsync(key, operation);
        }
    }

    private async Task RemoveLaterAsync(
        string key,
        Lazy<Task<TokenResponse?>> operation)
    {
        await Task.Delay(TimeSpan.FromSeconds(10));

        _refreshOperations.TryRemove(
            new KeyValuePair<
                string,
                Lazy<Task<TokenResponse?>>>(
                    key,
                    operation));
    }

    private static string HashToken(string token)
    {
        var bytes = Encoding.UTF8.GetBytes(token);
        var hash = SHA256.HashData(bytes);

        return Convert.ToHexString(hash);
    }
}