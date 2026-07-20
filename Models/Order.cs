using System;
using System.Collections.Generic;

namespace QuanLyCuaHang.Models;

public class Order 
{
    public int Id { get; set; }
    
    public int CustomerId { get; set; }
    public Customer Customer { get; set; }

    public DateTime OrderDate { get; set; }
    
    public int ShipperId { get; set; }
    public Shipper Shipper { get; set; }

    public List<OrderDetail> OrderDetails { get; set; }
}