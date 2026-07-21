namespace SalesERP.DTO.InventoryDto
{
    public sealed record InventoryOperationResult(
        bool Succeeded,
        string Message,
        int? EntityId = null,
        InventoryFailureKind? FailureKind = null)
    {
        public static InventoryOperationResult Success(string message, int? entityId = null) =>
            new(true, message, entityId);

        public static InventoryOperationResult Failure(
            string message,
            InventoryFailureKind kind = InventoryFailureKind.Validation) =>
            new(false, message, null, kind);
    }

    public enum InventoryFailureKind
    {
        Validation = 1,
        NotFound = 2,
        Conflict = 3
    }
}
