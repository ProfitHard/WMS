using WMS.Models;

public class BalanceHistory
{
    public int Id { get; set; }
    public int ResourceId { get; set; }
    public Resource Resource { get; set; }
    public int UnitOfMeasureId { get; set; }
    public UnitOfMeasure UnitOfMeasure { get; set; }
    public decimal QuantityChange { get; set; } // Изменение количества
    public DateTime ChangeDate { get; set; }
    public string ChangeDescription { get; set; } // Описание причины изменения
}