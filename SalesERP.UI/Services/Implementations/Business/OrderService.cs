using SalesERP.UI.Dtos.OrderDto;
using SalesERP.UI.Dtos.InventoryDto;
using SalesERP.UI.Services.Implementations.Infrastructure;
using SalesERP.UI.Services.Interfaces.Business;

namespace SalesERP.UI.Services.Implementations.Business
{
    public class OrderService : BaseCrudService<ResultOrderDto, CreateOrderDto,
        UpdateOrderDto>, IOrderService
    {
        public OrderService(IHttpClientFactory httpClientFactory)
            : base(httpClientFactory, ApiEndpoints.Order)
        {
        }

        public async Task<(bool ok, int? orderId, string message)> SubmitAsync(
            CreateSalesOrderDto dto,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync(
                    $"{_controllerName}/checkout",
                    dto,
                    cancellationToken);

                if (!response.IsSuccessStatusCode)
                    return (false, null,
                        await ReadErrorMessageAsync(response) ?? "Sipariş oluşturulamadı.");

                var result = await response.Content
                    .ReadFromJsonAsync<CreateSalesOrderResultDto>(cancellationToken);

                return (true, result?.OrderId,
                    result?.Message ?? "Sipariş başarıyla oluşturuldu.");
            }
            catch (HttpRequestException)
            {
                return (false, null, "API bağlantısı kurulamadı. Lütfen tekrar deneyin.");
            }
        }

        public Task<(bool ok, string message)> ConfirmAsync(int id) =>
            ExecuteOrderOperationAsync(id, "confirm");

        public Task<(bool ok, string message)> CancelAsync(int id) =>
            ExecuteOrderOperationAsync(id, "cancel");

        public Task<(bool ok, string message)> ShipAsync(int id) =>
            ExecuteOrderOperationAsync(id, "ship");

        public Task<(bool ok, string message)> DeliverAsync(int id) =>
            ExecuteOrderOperationAsync(id, "deliver");

        private async Task<(bool ok, string message)> ExecuteOrderOperationAsync(
            int id,
            string operation)
        {
            if (id <= 0)
                return (false, "Geçersiz sipariş bilgisi.");

            try
            {
                var response = await _httpClient.PostAsync(
                    $"{_controllerName}/{id}/{operation}",
                    content: null);

                var message = await ReadErrorMessageAsync(response)
                    ?? (response.IsSuccessStatusCode
                        ? "Sipariş işlemi tamamlandı."
                        : "Sipariş işlemi tamamlanamadı.");

                return (response.IsSuccessStatusCode, message);
            }
            catch (HttpRequestException)
            {
                return (false, "API bağlantısı kurulamadı. Lütfen tekrar deneyin.");
            }
        }
    }
}
