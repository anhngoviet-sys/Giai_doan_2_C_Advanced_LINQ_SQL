namespace QuanLyCuaHang.Models;

public class Product 
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal UnitPrice { get; set; }
    
    public List<OrderDetail> OrderDetails { get; set; }
}