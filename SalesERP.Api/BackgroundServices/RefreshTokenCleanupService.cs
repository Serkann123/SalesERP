using Microsoft.EntityFrameworkCore;
using SalesERP.DataAccess.Concrete;

namespace SalesERP.Api.BackgroundServices;

public sealed class RefreshTokenCleanupService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<RefreshTokenCleanupService> _logger;

    public RefreshTokenCleanupService(
        IServiceScopeFactory scopeFactory,
        ILogger<RefreshTokenCleanupService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Her 15 günde bir tetiklenir.
        using var timer = new PeriodicTimer(TimeSpan.FromDays(15));

        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                await DeleteExpiredTokensAsync(stoppingToken);
            }
        }
        catch (OperationCanceledException)
        {
            // Uygulama kapanırken normal olarak oluşur.
        }
    }

    private async Task DeleteExpiredTokensAsync(CancellationToken cancellationToken)
    {
        try
        {
            await using var scope = _scopeFactory.CreateAsyncScope();

            var context = scope.ServiceProvider.GetRequiredService<SalesERPContext>();

            var now = DateTime.UtcNow;

            var deletedCount = await context.RefreshTokens
                    .Where(x =>
                        x.ExpiresAtUtc < now
                    )
                    .ExecuteDeleteAsync(
                        cancellationToken
                    );

            _logger.LogInformation("{DeletedCount} adet süresi dolmuş refresh token silindi.",
                deletedCount
            );
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Süresi dolmuş refresh tokenlar silinirken hata oluştu."
            );
        }
    }
}