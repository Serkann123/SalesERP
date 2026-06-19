using System.Linq.Expressions;

namespace SalesERP.UI.Extensions
{
    public static class ExpressionExtensions
    {
        public static string GetPropertyPath<T,TProperty>(Expression<Func<T,TProperty>> expression)
        {
            // Örnek kullanım: x => x.Order.Customer.Name
            // expression.body -> örnekteki Name propertysini temsil eder ve if bloğunda property olup olmadığını kontrol ederiz.
            if (expression.Body is MemberExpression memberExpression)
            {
                return GetPath(memberExpression);
            }

            throw new ArgumentException("Geçersiz ifade! Lütfen sadece bir property seçimi yapın. Örn: x => x.Order.Customer.Name");
        }

        private static string GetPath(MemberExpression memberExpression)
        {
            // Örnek Girdi: x.Order.Customer.Name
            // 1. TUR: memberExpression -> "Name" , memberExpression.Expression -> x.Order.Customer
            // 2. TUR: memberExpression -> "Customer" , memberExpression.Expression -> x.Order
            // 3. TUR: memberExpression -> "Order" , memberExpression.Expression -> x (Parameter)

            // Mevcut mülkün (Örn: Name) hemen solundaki yapı (Örn: Customer) bir mülk (Property) mi?
            if (memberExpression.Expression is MemberExpression innerMember)
            {
                // Sol taraf da mülk ise (True), sol tarafı çözmek için içeri (alt kata) dallan.
                // Alt kattan gelen birleşik string'in sonuna nokta koyup kendi adımı ekle.
                // En Son çıkışta, tüm mülklerin birleşik adını (Örn: "Order.Customer.Name") döndür.
                return $"{GetPath(innerMember)}.{memberExpression.Member.Name}";
            }

            // Zincirin sonuna gelindiyse (Sol tarafta mülk kalmayıp kök parametreye ulaşıldıysa)
            // Sadece mevcut mülkün adını (Örn: "Order") dönerek yukarıya doğru birleşmeyi başlat.
            return memberExpression.Member.Name;
        }
    }
}