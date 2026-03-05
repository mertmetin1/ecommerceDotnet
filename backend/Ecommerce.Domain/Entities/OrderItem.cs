namespace ECommerce.Domain.Entities;

public class OrderItem : BaseEntity
{

    //ordera referans fk
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;


    //ürüne referans fk 
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}