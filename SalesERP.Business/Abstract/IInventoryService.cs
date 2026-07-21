using SalesERP.DTO.InventoryDto;
using SalesERP.DTO.ProductEntryDto;

namespace SalesERP.Business.Abstract
{
    public interface IInventoryService
    {
        Task<InventoryOperationResult> ReceiveStockAsync(
            CreateProductEntryDto dto,
            CancellationToken cancellationToken = default);

        Task<InventoryOperationResult> UpdateStockEntryAsync(
            UpdateProductEntryDto dto,
            CancellationToken cancellationToken = default);

        Task<InventoryOperationResult> ReverseStockEntryAsync(
            int productEntryId,
            CancellationToken cancellationToken = default);

        Task<InventoryOperationResult> CreatePendingOrderAsync(
            CreateSalesOrderDto dto,
            int userId,
            CancellationToken cancellationToken = default);

        Task<InventoryOperationResult> ConfirmOrderAsync(
            int orderId,
            CancellationToken cancellationToken = default);

        Task<InventoryOperationResult> CancelOrderAsync(
            int orderId,
            CancellationToken cancellationToken = default);

        Task<InventoryOperationResult> MarkOrderShippedAsync(
            int orderId,
            CancellationToken cancellationToken = default);

        Task<InventoryOperationResult> MarkOrderDeliveredAsync(
            int orderId,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<StockConsistencyDto>> CheckConsistencyAsync(
            CancellationToken cancellationToken = default);
    }
}
