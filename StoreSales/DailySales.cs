namespace StoreSales;

/// <summary>
/// 日次売上
/// </summary>
public class DailySales
{
    public DateTime Date { get; init; }
    public int StoreId { get; init; }
    public decimal Revenue { get; init; }
    public int CustomerCount { get; init; }
    public int ItemCount { get; init; }
}
