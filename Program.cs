using System;
using System.Collections.Generic;
using System.Linq;
using QuanLyCuaHang.Data;

Console.WriteLine("Đang kết nối Database...\n");

using var context = new ShopContext();

// =======================================================
// BÀI 2: LẤY TẤT CẢ ĐƠN HÀNG CỦA KHÁCH HÀNG CÓ ID = 1
// =======================================================
Console.WriteLine("\n--- BÀI 2: TẤT CẢ ĐƠN HÀNG CỦA KHÁCH HÀNG ID = 1 ---");
var customer1Orders = context.Orders
    .Where(o => o.CustomerId == 1)
    .Select(o => new { o.Id, o.OrderDate })
    .ToList();

foreach (var o in customer1Orders) {
    Console.WriteLine($"Order ID: {o.Id} - Date: {o.OrderDate:yyyy-MM-dd}");
}

// =======================================================
// BÀI 3: LẤY TÊN KHÁCH HÀNG VÀ THÔNG TIN ĐƠN HÀNG CỦA HỌ
// =======================================================
Console.WriteLine("\n--- BÀI 3: TÊN KHÁCH HÀNG VÀ THÔNG TIN ĐƠN HÀNG ---");
var customerOrderInfo = context.Orders
    .Select(o => new {
        CustomerName = o.Customer.Name,
        OrderId = o.Id,
        o.OrderDate
    }).ToList();

foreach (var item in customerOrderInfo.Take(5)) { 
    Console.WriteLine($"Khách hàng: {item.CustomerName} - Đơn hàng: {item.OrderId} ({item.OrderDate:yyyy-MM-dd})");
}
Console.WriteLine("...(hiển thị 5 record đầu)");

// =======================================================
// BÀI 4: ĐẾM SỐ LƯỢNG ĐƠN HÀNG CỦA MỖI KHÁCH HÀNG (GIẢM DẦN)
// =======================================================
Console.WriteLine("\n--- BÀI 4: ĐẾM SỐ LƯỢNG ĐƠN HÀNG CỦA MỖI KHÁCH HÀNG ---");
var orderCounts = context.Orders
    .GroupBy(o => new { o.Customer.Id, o.Customer.Name })
    .Select(g => new { 
        CustomerName = g.Key.Name, 
        OrderCount = g.Count() 
    })
    .OrderByDescending(x => x.OrderCount)
    .ToList();

foreach (var item in orderCounts.Take(10)) {
    Console.WriteLine($"{item.CustomerName}: {item.OrderCount} đơn hàng");
}

// =======================================================
// BÀI 5: TỔNG SỐ TIỀN ĐƠN HÀNG CỦA MỖI NƯỚC (GIẢM DẦN)
// =======================================================
Console.WriteLine("\n--- BÀI 5: TỔNG TIỀN ĐƠN HÀNG MỖI NƯỚC ---");
var countrySpends = context.Customers
    .Select(c => new {
        c.Country,
        TotalSpent = c.Orders.SelectMany(o => o.OrderDetails).Sum(od => od.Quantity * od.Price)
    })
    .GroupBy(x => x.Country)
    .Select(g => new { 
        Country = g.Key, 
        CountryTotal = g.Sum(x => x.TotalSpent) 
    })
    .Where(x => x.CountryTotal > 0)
    .OrderByDescending(x => x.CountryTotal)
    .ToList();

foreach (var item in countrySpends.Take(5)) {
    Console.WriteLine($"{item.Country}: {item.CountryTotal:C}");
}

// =======================================================
// BÀI 6: LẤY TÊN KHÁCH HÀNG VÀ TỔNG SỐ TIỀN ĐÃ CHI TRẢ
// =======================================================
Console.WriteLine("\n--- BÀI 6: TÊN KHÁCH HÀNG VÀ TỔNG TIỀN ĐÃ CHI ---");
var customerSpending = context.Customers
    .Select(c => new {
        CustomerName = c.Name,
        TotalSpent = c.Orders.SelectMany(o => o.OrderDetails).Sum(od => od.Quantity * od.Price)
    })
    .Where(c => c.TotalSpent > 0) 
    .OrderByDescending(c => c.TotalSpent)
    .ToList();

foreach (var c in customerSpending.Take(5)) {
    Console.WriteLine($"{c.CustomerName} - Tổng chi: {c.TotalSpent:C}");
}

// =======================================================
// BÀI 7: LẤY TẤT CẢ ĐƠN HÀNG CÓ TỔNG TIỀN > 1000
// =======================================================
Console.WriteLine("\n--- BÀI 7: ĐƠN HÀNG CÓ TỔNG TIỀN > 1000 ---");
var ordersOver1000 = context.Orders
    .Select(o => new {
        OrderId = o.Id,
        TotalAmount = o.OrderDetails.Sum(od => od.Quantity * od.Price)
    })
    .Where(o => o.TotalAmount > 1000)
    .ToList();

foreach (var o in ordersOver1000.Take(5)) {
    Console.WriteLine($"Order ID: {o.OrderId} - Tổng: {o.TotalAmount:C}");
}

// =======================================================
// BÀI 8: THÔNG TIN KHÁCH HÀNG CÓ SỐ ĐƠN HÀNG NHIỀU NHẤT
// =======================================================
Console.WriteLine("\n--- BÀI 8: KHÁCH HÀNG CÓ SỐ ĐƠN HÀNG NHIỀU NHẤT ---");
var maxOrdersCustomer = context.Orders
    .GroupBy(o => o.Customer.Name)
    .Select(g => new { CustomerName = g.Key, OrderCount = g.Count() })
    .OrderByDescending(x => x.OrderCount)
    .FirstOrDefault();

if (maxOrdersCustomer != null) {
    Console.WriteLine($"Top 1: {maxOrdersCustomer.CustomerName} ({maxOrdersCustomer.OrderCount} đơn)");
}

// =======================================================
// BÀI 9: THÔNG TIN ĐƠN HÀNG (TÊN KH, SHIPPER, TỔNG TIỀN)
// =======================================================
Console.WriteLine("\n--- BÀI 9: THÔNG TIN ĐƠN HÀNG ĐẦY ĐỦ ---");
var orderDetailsFull = context.Orders
    .Select(o => new {
        OrderId = o.Id,
        CustomerName = o.Customer.Name,
        ShipperName = o.Shipper.Name,
        TotalAmount = o.OrderDetails.Sum(od => od.Quantity * od.Price)
    })
    .ToList();

foreach (var o in orderDetailsFull.Take(3)) {
    Console.WriteLine($"Order {o.OrderId} | Khách: {o.CustomerName} | Shipper: {o.ShipperName} | Tổng: {o.TotalAmount:C}");
}

// =======================================================
// BÀI 10: DANH SÁCH SHIPPER CHƯA TỪNG GIAO CHO 'USA'
// =======================================================
Console.WriteLine("\n--- BÀI 10: SHIPPER CHƯA GIAO CHO USA ---");
var shippersNotUSA = context.Shippers
    .Where(s => !s.Orders.Any(o => o.Customer.Country == "USA"))
    .Select(s => s.Name)
    .ToList();

foreach (var s in shippersNotUSA) {
    Console.WriteLine($"Shipper: {s}");
}

// =======================================================
// BÀI 11: SẢN PHẨM CHƯA BAO GIỜ ĐƯỢC ĐẶT HÀNG
// =======================================================
Console.WriteLine("\n--- BÀI 11: SẢN PHẨM CHƯA BÁN ĐƯỢC ---");
var unsoldProducts = context.Products
    .Where(p => !p.OrderDetails.Any())
    .ToList();

if (!unsoldProducts.Any()) Console.WriteLine("Tất cả sản phẩm đều đã bán được.");
foreach (var p in unsoldProducts) {
    Console.WriteLine($"Sản phẩm ế: {p.Name}");
}

// =======================================================
// BÀI 12: KHÁCH HÀNG MUA NHIỀU NHẤT CỦA TỪNG QUỐC GIA (DÙNG C# ADVANCED)
// =======================================================
Console.WriteLine("\n--- BÀI 12: KHÁCH HÀNG MUA NHIỀU NHẤT TỪNG NƯỚC ---");
var allSpends = context.Customers
    .Select(c => new CustomerSpendRecord(
        c.Name,
        c.Country,
        c.Orders.SelectMany(o => o.OrderDetails).Sum(od => od.Quantity * od.Price)
    ))
    .ToList();

var topCustomersPerCountry = allSpends.MaxByGroup(
    keySelector: x => x.Country,
    valueSelector: x => x.TotalSpent
).Where(x => x.TotalSpent > 0).OrderBy(x => x.Country);

foreach (var c in topCustomersPerCountry) {
    Console.WriteLine($"[{c.Country}] Top 1: {c.CustomerName} ({c.TotalSpent:C})");
}

// =======================================================
// BÀI 13: KHÁCH HÀNG CHIẾM HƠN 10% TỔNG DOANH THU TOÀN HỆ THỐNG
// =======================================================
Console.WriteLine("\n--- BÀI 13: KHÁCH HÀNG VIP (>10% DOANH THU) ---");
var totalSystemRevenue = context.OrderDetails.Sum(od => od.Quantity * od.Price);
Console.WriteLine($"[Doanh thu toàn hệ thống: {totalSystemRevenue:C}]");

var top10PercentCustomers = context.Customers
    .Select(c => new {
        c.Name,
        TotalSpent = c.Orders.SelectMany(o => o.OrderDetails).Sum(od => od.Quantity * od.Price)
    })
    .Where(c => c.TotalSpent > totalSystemRevenue * 0.1m)
    .ToList();

foreach (var c in top10PercentCustomers) {
    Console.WriteLine($"{c.Name} chi {c.TotalSpent:C} ({(c.TotalSpent/totalSystemRevenue)*100:F2}%)");
}

// =======================================================
// BÀI 14: ĐƠN HÀNG LỚN NHẤT CỦA MỖI KHÁCH HÀNG
// =======================================================
Console.WriteLine("\n--- BÀI 14: ĐƠN HÀNG LỚN NHẤT CỦA MỖI KHÁCH HÀNG ---");
var maxOrderPerCustomer = context.Orders
    .Select(o => new {
        CustomerName = o.Customer.Name,
        ShipperName = o.Shipper.Name,
        OrderId = o.Id,
        TotalProducts = o.OrderDetails.Sum(od => od.Quantity),
        TotalAmount = o.OrderDetails.Sum(od => od.Quantity * od.Price)
    })
    .ToList()
    .GroupBy(x => x.CustomerName)
    .Select(g => g.OrderByDescending(x => x.TotalAmount).First())
    .ToList();
    
foreach (var o in maxOrderPerCustomer.Take(5)) {
    Console.WriteLine($"[{o.CustomerName}] Đơn bự nhất: Order {o.OrderId} - {o.TotalAmount:C} ({o.TotalProducts} SP)");}

// =======================================================
// BÀI 15: ĐƠN HÀNG CÓ GIÁ TRỊ LỚN HƠN TRUNG BÌNH TẤT CẢ ĐƠN HÀNG
// =======================================================
Console.WriteLine("\n--- BÀI 15: ĐƠN LỚN HƠN TRUNG BÌNH ---");
var avgOrderValue = context.Orders
    .Select(o => o.OrderDetails.Sum(od => od.Quantity * od.Price))
    .Average();

Console.WriteLine($"[Giá trị trung bình 1 đơn: {avgOrderValue:C}]");

var aboveAvgOrders = context.Orders
    .Select(o => new {
        OrderId = o.Id,
        TotalAmount = o.OrderDetails.Sum(od => od.Quantity * od.Price)
    })
    .Where(o => o.TotalAmount > (decimal)avgOrderValue) 
    .OrderByDescending(o => o.TotalAmount)
    .ToList();

foreach (var o in aboveAvgOrders.Take(3)) {
    Console.WriteLine($"Order {o.OrderId}: {o.TotalAmount:C}");
}

// =======================================================
// BÀI 16: NGÀY CÓ SỐ ĐƠN HÀNG CAO THỨ 2 TRONG CÁC THÁNG (C# ADVANCED)
// =======================================================
Console.WriteLine("\n--- BÀI 16: NGÀY CÓ ĐƠN CAO THỨ 2 TRONG THÁNG ---");
var dailyOrders = context.Orders
    .GroupBy(o => o.OrderDate.Date)
    .Select(g => new MonthlyOrderStat(
        g.Key.Year, g.Key.Month, g.Key, g.Count()
    ))
    .ToList();

var secondHighestDays = dailyOrders.NthMaxByGroup(
    groupKey: x => new { x.Year, x.Month }, 
    orderValue: x => x.OrderCount,          
    n: 2                                    
);

if (!secondHighestDays.Any()) Console.WriteLine("Chưa có tháng nào đủ >1 ngày mua hàng.");
foreach (var stat in secondHighestDays) {
    Console.WriteLine($"Tháng {stat.Month}/{stat.Year} - Ngày {stat.OrderDate:dd/MM} đứng hạng 2 ({stat.OrderCount} đơn)");
}

// =======================================================
// BÀI 17: SẢN PHẨM DOANH SỐ CAO NHẤT QUÝ 1
// =======================================================
Console.WriteLine("\n--- BÀI 17: SẢN PHẨM DOANH SỐ CAO NHẤT QUÝ 1 ---");
var q1TopProduct = context.OrderDetails
    .Where(od => od.Order.OrderDate.Month >= 1 && od.Order.OrderDate.Month <= 3)
    .GroupBy(od => new { od.Product.Id, od.Product.Name })
    .Select(g => new {
        ProductName = g.Key.Name,
        TotalSales = g.Sum(x => x.Quantity * x.Price)
    })
    .OrderByDescending(x => x.TotalSales)
    .FirstOrDefault();

if (q1TopProduct != null) {
    Console.WriteLine($"Top Q1: {q1TopProduct.ProductName} - Doanh số: {q1TopProduct.TotalSales:C}");
}

// =======================================================
// BÀI 18: TÌM KHÁCH HÀNG KHÔNG ĐẶT HÀNG 3 THÁNG LIÊN TIẾP (90 NGÀY)
// =======================================================
Console.WriteLine("\n--- BÀI 18: KHÁCH HÀNG NGHỈ MUA > 3 THÁNG ---");
var customersWithGaps = context.Customers
    .Select(c => new {
        c.Name,
        OrderDates = c.Orders.OrderBy(o => o.OrderDate).Select(o => o.OrderDate).ToList() 
    })
    .ToList() 
    .Where(c => {
        for (int i = 0; i < c.OrderDates.Count - 1; i++) {
            if ((c.OrderDates[i+1] - c.OrderDates[i]).TotalDays >= 90) return true;
        }
        return false;
    })
    .ToList();

if (!customersWithGaps.Any()) Console.WriteLine("Không có ai nghỉ quá 3 tháng.");
foreach (var c in customersWithGaps) {
    Console.WriteLine($"Khách hàng đứt gãy lịch sử mua: {c.Name}");
}

// =======================================================
// BÀI 19: XẾP HẠNG KHÁCH HÀNG THEO DOANH SỐ TỪNG NĂM
// =======================================================
Console.WriteLine("\n--- BÀI 19: XẾP HẠNG DOANH SỐ THEO NĂM ---");
var yearlySales = context.OrderDetails
    .Select(od => new CustomerSalesStat(
        od.Order.OrderDate.Year,
        od.Order.Customer.Name,
        od.Quantity * od.Price
    ))
    .ToList() 
    .GroupBy(x => new { x.Year, x.CustomerName }) 
    .Select(g => new {
        Year = g.Key.Year,
        CustomerName = g.Key.CustomerName,
        TotalSales = g.Sum(x => x.TotalSales)
    })
    .GroupBy(x => x.Year)
    .OrderByDescending(g => g.Key)
    .ToList();

foreach (var yearGroup in yearlySales) {
    Console.WriteLine($"\n[Năm {yearGroup.Key}]");
    int rank = 1;
    foreach (var c in yearGroup.OrderByDescending(x => x.TotalSales).Take(3)) { 
        Console.WriteLine($"Hạng {rank++}: {c.CustomerName} - {c.TotalSales:C}");
    }
}

// =======================================================
// BÀI 20: TÌM NGÀY TRỐNG ĐƠN HÀNG (TRONG THÁNG 1/2025)
// =======================================================
Console.WriteLine("\n--- BÀI 20: NGÀY KHÔNG CÓ ĐƠN TRONG THÁNG 1/2025 ---");
DateTime startOfMonth = new DateTime(2025, 1, 1);
DateTime endOfMonth = new DateTime(2025, 1, 31);

var daysWithOrders = context.Orders
    .Where(o => o.OrderDate >= startOfMonth && o.OrderDate <= endOfMonth)
    .Select(o => o.OrderDate.Date)
    .Distinct()
    .ToList();

var emptyDays = LinqAdvancedExtensions.GetDates(startOfMonth, endOfMonth)
    .Except(daysWithOrders)
    .ToList();

if (!emptyDays.Any()) Console.WriteLine("Tháng này có đơn hàng mỗi ngày.");
else {
    Console.WriteLine($"Có {emptyDays.Count} ngày trống đơn. Bao gồm:");
    foreach (var day in emptyDays.Take(5)) {
        Console.WriteLine($"Ngày trống: {day:dd/MM/yyyy}");
    }
}

Console.WriteLine("\n=== HOÀN TẤT BÀI TẬP ===");

// CÁC ĐỊNH NGHĨA C# ADVANCED (RECORD & EXTENSION METHODS) 
public record CustomerSpendRecord(string CustomerName, string Country, decimal TotalSpent);
public record MonthlyOrderStat(int Year, int Month, DateTime OrderDate, int OrderCount);
public record CustomerSalesStat(int Year, string CustomerName, decimal TotalSales);

public static class LinqAdvancedExtensions
{
    public static IEnumerable<TSource> MaxByGroup<TSource, TKey>(
        this IEnumerable<TSource> source,
        Func<TSource, TKey> keySelector,
        Func<TSource, decimal> valueSelector)
    {
        return source
            .GroupBy(keySelector)
            .Select(group => group.OrderByDescending(valueSelector).First());
    }

    public static IEnumerable<TSource> NthMaxByGroup<TSource, TKey>(
        this IEnumerable<TSource> source,
        Func<TSource, TKey> groupKey,
        Func<TSource, decimal> orderValue,
        int n)
    {
        return source
            .GroupBy(groupKey)
            .SelectMany(g => g.OrderByDescending(orderValue).Skip(n - 1).Take(1));
    }

    public static IEnumerable<DateTime> GetDates(DateTime startDate, DateTime endDate)
    {
        for (var date = startDate; date <= endDate; date = date.AddDays(1))
        {
            yield return date; 
        }
    }
}