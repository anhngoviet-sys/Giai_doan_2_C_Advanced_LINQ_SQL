namespace QuanLyCuaHang.Models;

public class Shipper 
{
    public int Id { get; set; }
    public string Name { get; set; }
    
    public List<Order> Orders { get; set; }
}