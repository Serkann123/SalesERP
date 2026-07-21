using Microsoft.EntityFrameworkCore;
using SalesERP.Business.Abstract;
using SalesERP.Business.Inventory;
using SalesERP.DataAccess.Concrete;
using SalesERP.DTO.InventoryDto;
using SalesERP.DTO.ProductEntryDto;
using SalesERP.Entity.Concrete;
using SalesERP.Entity.Constants;
using SalesERP.Entity.Enum;
using System.Data;

namespace SalesERP.Business.Concrete
{
    public sealed class InventoryManager : IInventoryService
    {
        private readonly SalesERPContext _context;

        public InventoryManager(SalesERPContext context)
        {
            _context = context;
        }

        public async Task<InventoryOperationResult> ReceiveStockAsync(
            CreateProductEntryDto dto,
            CancellationToken cancellationToken = default)
        {
            var validation = ValidateStockEntry(
                dto.ProductId,
                dto.Quantity,
                dto.PurchasePrice,
                dto.SupplierName,
                dto.EntryDate);

            if (validation is not null)
                return validation;

            await using var transaction = await _context.Database.BeginTransactionAsync(
                IsolationLevel.ReadCommitted,
                cancellationToken);

            var stockUpdated = await IncreaseStockAsync(
                dto.ProductId,
                dto.Quantity,
                cancellationToken,
                requireActive: true);

            if (!stockUpdated)
                return InventoryOperationResult.Failure(
                    "Stok eklenecek aktif ürün bulunamadı.",
                    InventoryFailureKind.NotFound);

            var entry = new ProductEntry
            {
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
                EntryDate = dto.EntryDate.ToUniversalTime(),
                PurchasePrice = dto.PurchasePrice,
                SupplierName = dto.SupplierName.Trim(),
                Status = true
            };

            _context.ProductEntries.Add(entry);
            await _context.SaveChangesAsync(cancellationToken);

            AddMovement(
                dto.ProductId,
                StockMovementType.StockEntry,
                dto.Quantity,
                entry.EntryDate,
                $"Stok kabul #{entry.ProductEntryId} - {entry.SupplierName}",
                productEntryId: entry.ProductEntryId);

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return InventoryOperationResult.Success(
                "Stok kabulü oluşturuldu ve ürün stoğu artırıldı.",
                entry.ProductEntryId);
        }

        public async Task<InventoryOperationResult> UpdateStockEntryAsync(
            UpdateProductEntryDto dto,
            CancellationToken cancellationToken = default)
        {
            var validation = ValidateStockEntry(
                dto.ProductId,
                dto.Quantity,
                dto.PurchasePrice,
                dto.SupplierName,
                dto.EntryDate);

            if (validation is not null)
                return validation;

            await using var transaction = await _context.Database.BeginTransactionAsync(
                IsolationLevel.ReadCommitted,
                cancellationToken);

            var entry = await LockProductEntryAsync(
                dto.ProductEntryId,
                cancellationToken);

            if (entry is null)
                return InventoryOperationResult.Failure(
                    "Güncellenecek stok kabul kaydı bulunamadı.",
                    InventoryFailureKind.NotFound);

            var movementDate = DateTime.UtcNow;

            if (entry.ProductId == dto.ProductId)
            {
                var difference = dto.Quantity - entry.Quantity;

                if (difference > 0)
                {
                    if (!await IncreaseStockAsync(
                            entry.ProductId,
                            difference,
                            cancellationToken,
                            requireActive: false))
                        return InventoryOperationResult.Failure(
                            "Stok eklenecek aktif ürün bulunamadı.",
                            InventoryFailureKind.NotFound);

                    AddMovement(
                        entry.ProductId,
                        StockMovementType.StockEntryCorrectionIncrease,
                        difference,
                        movementDate,
                        $"Stok kabul #{entry.ProductEntryId} miktar artış düzeltmesi",
                        productEntryId: entry.ProductEntryId);
                }
                else if (difference < 0)
                {
                    var decreaseAmount = Math.Abs(difference);

                    if (!await TryDecreaseStockAsync(
                            entry.ProductId,
                            decreaseAmount,
                            cancellationToken,
                            requireActive: false))
                        return InventoryOperationResult.Failure(
                            "Stok kabul miktarı azaltılamadı. Ürünün mevcut stoğu düzeltme miktarından az.",
                            InventoryFailureKind.Conflict);

                    AddMovement(
                        entry.ProductId,
                        StockMovementType.StockEntryCorrectionDecrease,
                        decreaseAmount,
                        movementDate,
                        $"Stok kabul #{entry.ProductEntryId} miktar azalış düzeltmesi",
                        productEntryId: entry.ProductEntryId);
                }
            }
            else
            {
                var newProductExists = await _context.Products
                    .AnyAsync(x => x.ProductId == dto.ProductId && x.Status, cancellationToken);

                if (!newProductExists)
                    return InventoryOperationResult.Failure(
                        "Yeni seçilen aktif ürün bulunamadı.",
                        InventoryFailureKind.NotFound);

                if (!await TryDecreaseStockAsync(
                        entry.ProductId,
                        entry.Quantity,
                        cancellationToken,
                        requireActive: false))
                    return InventoryOperationResult.Failure(
                        "Stok kabul başka ürüne taşınamadı. Eski ürünün mevcut stoğu iade edilecek miktardan az.",
                        InventoryFailureKind.Conflict);

                if (!await IncreaseStockAsync(
                        dto.ProductId,
                        dto.Quantity,
                        cancellationToken,
                        requireActive: true))
                    return InventoryOperationResult.Failure(
                        "Yeni seçilen aktif ürün bulunamadı.",
                        InventoryFailureKind.NotFound);

                AddMovement(
                    entry.ProductId,
                    StockMovementType.StockEntryCorrectionDecrease,
                    entry.Quantity,
                    movementDate,
                    $"Stok kabul #{entry.ProductEntryId} ürün değişikliği - eski üründen düşüldü",
                    productEntryId: entry.ProductEntryId);

                AddMovement(
                    dto.ProductId,
                    StockMovementType.StockEntryCorrectionIncrease,
                    dto.Quantity,
                    movementDate,
                    $"Stok kabul #{entry.ProductEntryId} ürün değişikliği - yeni ürüne eklendi",
                    productEntryId: entry.ProductEntryId);
            }

            entry.ProductId = dto.ProductId;
            entry.Quantity = dto.Quantity;
            entry.EntryDate = dto.EntryDate.ToUniversalTime();
            entry.PurchasePrice = dto.PurchasePrice;
            entry.SupplierName = dto.SupplierName.Trim();

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return InventoryOperationResult.Success(
                "Stok kabul kaydı ve stok bakiyesi birlikte güncellendi.",
                entry.ProductEntryId);
        }

        public async Task<InventoryOperationResult> ReverseStockEntryAsync(
            int productEntryId,
            CancellationToken cancellationToken = default)
        {
            if (productEntryId <= 0)
                return InventoryOperationResult.Failure("Geçersiz stok kabul ID bilgisi.");

            await using var transaction = await _context.Database.BeginTransactionAsync(
                IsolationLevel.ReadCommitted,
                cancellationToken);

            var entry = await LockProductEntryAsync(
                productEntryId,
                cancellationToken);

            if (entry is null)
                return InventoryOperationResult.Failure(
                    "Silinecek stok kabul kaydı bulunamadı.",
                    InventoryFailureKind.NotFound);

            if (!await TryDecreaseStockAsync(
                    entry.ProductId,
                    entry.Quantity,
                    cancellationToken,
                    requireActive: false))
                return InventoryOperationResult.Failure(
                    "Stok kabul geri alınamadı. Ürünün mevcut stoğu kabul miktarından az.",
                    InventoryFailureKind.Conflict);

            entry.Status = false;

            AddMovement(
                entry.ProductId,
                StockMovementType.StockEntryCorrectionDecrease,
                entry.Quantity,
                DateTime.UtcNow,
                $"Stok kabul #{entry.ProductEntryId} geri alındı",
                productEntryId: entry.ProductEntryId);

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return InventoryOperationResult.Success("Stok kabul geri alındı ve stoktan düşüldü.");
        }

        public async Task<InventoryOperationResult> CreatePendingOrderAsync(
            CreateSalesOrderDto dto,
            int userId,
            CancellationToken cancellationToken = default)
        {
            if (dto.CustomerId <= 0)
                return InventoryOperationResult.Failure("Geçerli bir müşteri seçilmelidir.");

            if (userId <= 0)
                return InventoryOperationResult.Failure("Siparişi oluşturan kullanıcı belirlenemedi.");

            if (string.IsNullOrWhiteSpace(dto.DeliveryAddress))
                return InventoryOperationResult.Failure("Teslimat adresi boş bırakılamaz.");

            if (dto.DeliveryAddress.Trim().Length > 500)
                return InventoryOperationResult.Failure("Teslimat adresi en fazla 500 karakter olabilir.");

            if (dto.Description?.Trim().Length > 250)
                return InventoryOperationResult.Failure("Sipariş açıklaması en fazla 250 karakter olabilir.");

            if (dto.Items is null || dto.Items.Count == 0 || dto.Items.Count > 500 ||
                dto.Items.Any(x => x.ProductId <= 0 || x.Quantity is <= 0 or > 1_000_000))
                return InventoryOperationResult.Failure(
                    "Sepet boş veya geçersiz ürün miktarı içeriyor.");

            var items = dto.Items
                .Where(x => x.ProductId > 0 && x.Quantity > 0)
                .GroupBy(x => x.ProductId)
                .Select(x => new
                {
                    ProductId = x.Key,
                    Quantity = x.Sum(y => y.Quantity)
                })
                .ToList();

            var customerExists = await _context.Customers
                .AnyAsync(x => x.CustomerId == dto.CustomerId && x.Status, cancellationToken);

            if (!customerExists)
                return InventoryOperationResult.Failure(
                    "Seçilen aktif müşteri bulunamadı.",
                    InventoryFailureKind.NotFound);

            var userExists = await _context.Users
                .AnyAsync(x => x.Id == userId && x.Status, cancellationToken);

            if (!userExists)
                return InventoryOperationResult.Failure(
                    "Siparişi oluşturan aktif kullanıcı bulunamadı.",
                    InventoryFailureKind.NotFound);

            var productIds = items.Select(x => x.ProductId).ToList();
            var products = await _context.Products
                .AsNoTracking()
                .Where(x => productIds.Contains(x.ProductId) && x.Status)
                .ToDictionaryAsync(x => x.ProductId, cancellationToken);

            if (products.Count != productIds.Count)
                return InventoryOperationResult.Failure(
                    "Sepette pasif veya bulunamayan ürün var. Sepeti yenileyin.",
                    InventoryFailureKind.Conflict);

            foreach (var item in items)
            {
                var product = products[item.ProductId];

                if (product.StockQuantity < item.Quantity)
                    return InventoryOperationResult.Failure(
                        $"{product.Name} için yeterli stok yok. Mevcut stok: {product.StockQuantity}.",
                        InventoryFailureKind.Conflict);
            }

            var order = new Order
            {
                CustomerId = dto.CustomerId,
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                OrderStatus = OrderStatuses.Pending,
                DeliveryAddress = dto.DeliveryAddress.Trim(),
                Description = dto.Description?.Trim() ?? string.Empty,
                Status = true,
                OrderDetails = items.Select(item =>
                {
                    var product = products[item.ProductId];
                    return new OrderDetail
                    {
                        ProductId = product.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = product.Price,
                        TotalPrice = product.Price * item.Quantity,
                        Status = true
                    };
                }).ToList()
            };

            order.TotalAmount = order.OrderDetails.Sum(x => x.TotalPrice);

            _context.Orders.Add(order);
            await _context.SaveChangesAsync(cancellationToken);

            return InventoryOperationResult.Success(
                "Sipariş merkeze gönderildi ve onay bekliyor.",
                order.OrderId);
        }

        public async Task<InventoryOperationResult> ConfirmOrderAsync(
            int orderId,
            CancellationToken cancellationToken = default)
        {
            if (orderId <= 0)
                return InventoryOperationResult.Failure("Geçersiz sipariş ID bilgisi.");

            await using var transaction = await _context.Database.BeginTransactionAsync(
                IsolationLevel.ReadCommitted,
                cancellationToken);

            var order = await _context.Orders
                .AsNoTracking()
                .Include(x => x.OrderDetails.Where(y => y.Status))
                .SingleOrDefaultAsync(x => x.OrderId == orderId && x.Status, cancellationToken);

            if (order is null)
                return InventoryOperationResult.Failure(
                    "Onaylanacak sipariş bulunamadı.",
                    InventoryFailureKind.NotFound);

            if (order.OrderStatus != OrderStatuses.Pending)
                return InventoryOperationResult.Failure(
                    "Yalnızca bekleyen sipariş onaylanabilir.",
                    InventoryFailureKind.Conflict);

            if (order.OrderDetails.Count == 0)
                return InventoryOperationResult.Failure(
                    "Ürünü olmayan sipariş onaylanamaz.",
                    InventoryFailureKind.Conflict);

            if (order.OrderDetails.Any(x => x.ProductId <= 0 || x.Quantity <= 0))
                return InventoryOperationResult.Failure(
                    "Siparişte geçersiz ürün veya miktar bulundu.",
                    InventoryFailureKind.Conflict);

            var claimed = await _context.Orders
                .Where(x => x.OrderId == orderId &&
                            x.Status &&
                            x.OrderStatus == OrderStatuses.Pending)
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(
                        x => x.OrderStatus,
                        OrderStatuses.Confirmed),
                    cancellationToken);

            if (claimed != 1)
                return InventoryOperationResult.Failure(
                    "Sipariş başka bir işlem tarafından değiştirilmiş. Sayfayı yenileyin.",
                    InventoryFailureKind.Conflict);

            foreach (var detail in order.OrderDetails.GroupBy(x => x.ProductId))
            {
                var quantity = detail.Sum(x => x.Quantity);

                if (!await TryDecreaseStockAsync(
                        detail.Key,
                        quantity,
                        cancellationToken,
                        requireActive: true))
                {
                    var productName = await _context.Products
                        .Where(x => x.ProductId == detail.Key)
                        .Select(x => x.Name)
                        .SingleOrDefaultAsync(cancellationToken) ?? $"Ürün #{detail.Key}";

                    return InventoryOperationResult.Failure(
                        $"{productName} için yeterli stok bulunmadığından sipariş onaylanamadı.",
                        InventoryFailureKind.Conflict);
                }

                AddMovement(
                    detail.Key,
                    StockMovementType.Sale,
                    quantity,
                    DateTime.UtcNow,
                    $"Sipariş #{orderId} onayı ile stok çıkışı",
                    orderId: orderId);
            }

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return InventoryOperationResult.Success("Sipariş onaylandı ve stoklar düşüldü.", orderId);
        }

        public async Task<InventoryOperationResult> CancelOrderAsync(
            int orderId,
            CancellationToken cancellationToken = default)
        {
            if (orderId <= 0)
                return InventoryOperationResult.Failure("Geçersiz sipariş ID bilgisi.");

            await using var transaction = await _context.Database.BeginTransactionAsync(
                IsolationLevel.ReadCommitted,
                cancellationToken);

            var order = await _context.Orders
                .AsNoTracking()
                .Include(x => x.OrderDetails.Where(y => y.Status))
                .SingleOrDefaultAsync(x => x.OrderId == orderId && x.Status, cancellationToken);

            if (order is null)
                return InventoryOperationResult.Failure(
                    "İptal edilecek sipariş bulunamadı.",
                    InventoryFailureKind.NotFound);

            if (order.OrderStatus is OrderStatuses.Shipped or OrderStatuses.Delivered)
                return InventoryOperationResult.Failure(
                    "Kargoya verilmiş veya teslim edilmiş sipariş doğrudan iptal edilemez.",
                    InventoryFailureKind.Conflict);

            if (order.OrderStatus == OrderStatuses.Cancelled)
                return InventoryOperationResult.Failure(
                    "Sipariş zaten iptal edilmiş.",
                    InventoryFailureKind.Conflict);

            if (order.OrderStatus == OrderStatuses.Pending)
            {
                var cancelled = await ChangeOrderStatusAtomicallyAsync(
                    orderId,
                    OrderStatuses.Pending,
                    OrderStatuses.Cancelled,
                    cancellationToken);

                if (!cancelled)
                    return InventoryOperationResult.Failure(
                        "Sipariş başka bir işlem tarafından değiştirilmiş. Sayfayı yenileyin.",
                        InventoryFailureKind.Conflict);

                await transaction.CommitAsync(cancellationToken);
                return InventoryOperationResult.Success("Bekleyen sipariş iptal edildi.", orderId);
            }

            if (order.OrderStatus != OrderStatuses.Confirmed)
                return InventoryOperationResult.Failure(
                    "Sipariş mevcut durumunda iptal edilemez.",
                    InventoryFailureKind.Conflict);

            if (order.OrderDetails.Any(x => x.ProductId <= 0 || x.Quantity <= 0))
                return InventoryOperationResult.Failure(
                    "Siparişte geçersiz ürün veya miktar bulundu. Stok iadesi yapılmadı.",
                    InventoryFailureKind.Conflict);

            var claimed = await ChangeOrderStatusAtomicallyAsync(
                orderId,
                OrderStatuses.Confirmed,
                OrderStatuses.Cancelled,
                cancellationToken);

            if (!claimed)
                return InventoryOperationResult.Failure(
                    "Sipariş başka bir işlem tarafından değiştirilmiş. Sayfayı yenileyin.",
                    InventoryFailureKind.Conflict);

            foreach (var detail in order.OrderDetails.GroupBy(x => x.ProductId))
            {
                var quantity = detail.Sum(x => x.Quantity);

                if (!await IncreaseStockAsync(
                        detail.Key,
                        quantity,
                        cancellationToken,
                        requireActive: false))
                    return InventoryOperationResult.Failure(
                        "Sipariş iptali sırasında ürün bulunamadı. İşlem geri alındı.",
                        InventoryFailureKind.Conflict);

                AddMovement(
                    detail.Key,
                    StockMovementType.SaleCancellation,
                    quantity,
                    DateTime.UtcNow,
                    $"Sipariş #{orderId} iptali ile stok iadesi",
                    orderId: orderId);
            }

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return InventoryOperationResult.Success("Sipariş iptal edildi ve stoklar geri eklendi.", orderId);
        }

        public Task<InventoryOperationResult> MarkOrderShippedAsync(
            int orderId,
            CancellationToken cancellationToken = default) =>
            ChangeOrderStatusAsync(
                orderId,
                OrderStatuses.Confirmed,
                OrderStatuses.Shipped,
                "Sipariş kargoya verildi.",
                cancellationToken);

        public Task<InventoryOperationResult> MarkOrderDeliveredAsync(
            int orderId,
            CancellationToken cancellationToken = default) =>
            ChangeOrderStatusAsync(
                orderId,
                OrderStatuses.Shipped,
                OrderStatuses.Delivered,
                "Sipariş teslim edildi.",
                cancellationToken);

        public async Task<IReadOnlyList<StockConsistencyDto>> CheckConsistencyAsync(
            CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(
                IsolationLevel.RepeatableRead,
                cancellationToken);

            var products = await _context.Products
                .AsNoTracking()
                .Select(x => new ProductStockSnapshot(
                    x.ProductId,
                    x.Name,
                    x.StockQuantity))
                .ToListAsync(cancellationToken);

            var movements = await _context.StockMovements
                .AsNoTracking()
                .Where(x => x.Status)
                .Select(x => new StockMovementSnapshot(
                    x.ProductId,
                    x.MovementType,
                    x.Quantity))
                .ToListAsync(cancellationToken);

            var result = StockConsistencyCalculator.Calculate(products, movements);
            await transaction.CommitAsync(cancellationToken);
            return result;
        }

        private async Task<InventoryOperationResult> ChangeOrderStatusAsync(
            int orderId,
            string expectedStatus,
            string newStatus,
            string successMessage,
            CancellationToken cancellationToken)
        {
            if (orderId <= 0)
                return InventoryOperationResult.Failure("Geçersiz sipariş ID bilgisi.");

            var changed = await ChangeOrderStatusAtomicallyAsync(
                orderId,
                expectedStatus,
                newStatus,
                cancellationToken);

            return changed
                ? InventoryOperationResult.Success(successMessage, orderId)
                : InventoryOperationResult.Failure(
                    "Sipariş bulunamadı veya mevcut durumu bu işleme uygun değil.",
                    InventoryFailureKind.Conflict);
        }

        private async Task<bool> ChangeOrderStatusAtomicallyAsync(
            int orderId,
            string expectedStatus,
            string newStatus,
            CancellationToken cancellationToken)
        {
            var affected = await _context.Orders
                .Where(x => x.OrderId == orderId &&
                            x.Status &&
                            x.OrderStatus == expectedStatus)
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(x => x.OrderStatus, newStatus),
                    cancellationToken);

            return affected == 1;
        }

        private async Task<bool> IncreaseStockAsync(
            int productId,
            int quantity,
            CancellationToken cancellationToken,
            bool requireActive)
        {
            var query = _context.Products.Where(x => x.ProductId == productId);

            if (requireActive)
                query = query.Where(x => x.Status);

            var affected = await query
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(
                        x => x.StockQuantity,
                        x => x.StockQuantity + quantity),
                    cancellationToken);

            return affected == 1;
        }

        private async Task<bool> TryDecreaseStockAsync(
            int productId,
            int quantity,
            CancellationToken cancellationToken,
            bool requireActive)
        {
            var query = _context.Products
                .Where(x => x.ProductId == productId &&
                            x.StockQuantity >= quantity);

            if (requireActive)
                query = query.Where(x => x.Status);

            var affected = await query
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(
                        x => x.StockQuantity,
                        x => x.StockQuantity - quantity),
                    cancellationToken);

            return affected == 1;
        }

        private Task<ProductEntry?> LockProductEntryAsync(
            int productEntryId,
            CancellationToken cancellationToken)
        {
            return _context.ProductEntries
                .FromSqlInterpolated($$"""
                    SELECT *
                    FROM product_entries
                    WHERE product_entry_id = {{productEntryId}}
                      AND status = TRUE
                    FOR UPDATE
                    """)
                .SingleOrDefaultAsync(cancellationToken);
        }

        private void AddMovement(
            int productId,
            StockMovementType movementType,
            int quantity,
            DateTime date,
            string description,
            int? productEntryId = null,
            int? orderId = null)
        {
            _context.StockMovements.Add(new StockMovement
            {
                ProductId = productId,
                MovementType = movementType,
                Quantity = quantity,
                Date = date.Kind == DateTimeKind.Utc ? date : date.ToUniversalTime(),
                Description = description,
                ProductEntryId = productEntryId,
                OrderId = orderId,
                Status = true
            });
        }

        private static InventoryOperationResult? ValidateStockEntry(
            int productId,
            int quantity,
            decimal purchasePrice,
            string? supplierName,
            DateTime entryDate)
        {
            if (productId <= 0)
                return InventoryOperationResult.Failure("Geçerli bir ürün seçilmelidir.");

            if (quantity is <= 0 or > 1_000_000)
                return InventoryOperationResult.Failure(
                    "Stok kabul miktarı 1 ile 1.000.000 arasında olmalıdır.");

            if (purchasePrice <= 0)
                return InventoryOperationResult.Failure("Alış fiyatı sıfırdan büyük olmalıdır.");

            if (entryDate == default)
                return InventoryOperationResult.Failure("Geçerli bir stok giriş tarihi girilmelidir.");

            if (string.IsNullOrWhiteSpace(supplierName))
                return InventoryOperationResult.Failure("Tedarikçi adı boş bırakılamaz.");

            if (supplierName.Trim().Length > 200)
                return InventoryOperationResult.Failure("Tedarikçi adı en fazla 200 karakter olabilir.");

            return null;
        }
    }
}
