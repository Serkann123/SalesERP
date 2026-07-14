namespace SalesERP.Shared.Authorization
{
    public static class AppPermissions
    {
        public static class Category
        {
            public const string Read = "Category.Read";
            public const string Create = "Category.Create";
            public const string Update = "Category.Update";
            public const string Delete = "Category.Delete";
        }

        public static class Product
        {
            public const string Read = "Product.Read";
            public const string Create = "Product.Create";
            public const string Update = "Product.Update";
            public const string Delete = "Product.Delete";
        }

        public static class Customer
        {
            public const string Read = "Customer.Read";
            public const string Create = "Customer.Create";
            public const string Update = "Customer.Update";
            public const string Delete = "Customer.Delete";
        }

        public static class Order
        {
            public const string Read = "Order.Read";
            public const string Create = "Order.Create";
            public const string Update = "Order.Update";
            public const string Delete = "Order.Delete";
        }

        public static class OrderDetail
        {
            public const string Read = "OrderDetail.Read";
            public const string Create = "OrderDetail.Create";
            public const string Update = "OrderDetail.Update";
            public const string Delete = "OrderDetail.Delete";
        }

        public static class Invoice
        {
            public const string Read = "Invoice.Read";
            public const string Create = "Invoice.Create";
            public const string Update = "Invoice.Update";
            public const string Delete = "Invoice.Delete";
        }

        public static class Payment
        {
            public const string Read = "Payment.Read";
            public const string Create = "Payment.Create";
            public const string Update = "Payment.Update";
            public const string Delete = "Payment.Delete";
        }

        public static class Installment
        {
            public const string Read = "Installment.Read";
            public const string Create = "Installment.Create";
            public const string Update = "Installment.Update";
            public const string Delete = "Installment.Delete";
        }

        public static class ProductEntry
        {
            public const string Read = "ProductEntry.Read";
            public const string Create = "ProductEntry.Create";
            public const string Update = "ProductEntry.Update";
            public const string Delete = "ProductEntry.Delete";
        }

        public static class StockMovement
        {
            public const string Read = "StockMovement.Read";
            public const string Create = "StockMovement.Create";
            public const string Update = "StockMovement.Update";
            public const string Delete = "StockMovement.Delete";
        }

        public static class User
        {
            public const string Read = "User.Read";
            public const string Create = "User.Create";
            public const string Update = "User.Update";
            public const string Delete = "User.Delete";
        }

        public static class Role
        {
            public const string Read = "Role.Read";
            public const string Create = "Role.Create";
            public const string Update = "Role.Update";
            public const string Delete = "Role.Delete";
            public const string ManagePermissions = "Role.ManagePermissions";
        }
    }
}