using SalesERP.UI.Dtos.OrderDto;
using SalesERP.UI.Dtos.InventoryDto;
using SalesERP.UI.Services.Interfaces.Infrastructure;

namespace SalesERP.UI.Services.Interfaces.Business
{
    public interface IOrderService : IBaseCrudService<ResultOrderDto,
        CreateOrderDto, UpdateOrderDto>
    {
        Task<(bool ok, int? orderId, string message)> SubmitAsync(
            CreateSalesOrderDto dto,
            CancellationToken cancellationToken = default);

        Task<(bool ok, string message)> ConfirmAsync(int id);
        Task<(bool ok, string message)> CancelAsync(int id);
        Task<(bool ok, string message)> ShipAsync(int id);
        Task<(bool ok, string message)> DeliverAsync(int id);
    }
}
