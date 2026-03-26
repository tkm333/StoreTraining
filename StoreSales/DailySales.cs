namespace StoreSales;

/// <summary>
/// 日次売上（男女別の内訳を持ち、合計は算出プロパティで自動計算）
/// </summary>
public class DailySales
{
    public DateTime Date { get; init; }
    public int StoreId { get; init; }

    // ── 男性 ──
    public decimal MaleRevenue { get; init; }
    public int MaleCustomerCount { get; init; }
    public int MaleItemCount { get; init; }

    // ── 女性 ──
    public decimal FemaleRevenue { get; init; }
    public int FemaleCustomerCount { get; init; }
    public int FemaleItemCount { get; init; }

    // ── 合計（算出プロパティ） ──
    public decimal Revenue => MaleRevenue + FemaleRevenue;
    public int CustomerCount => MaleCustomerCount + FemaleCustomerCount;
    public int ItemCount => MaleItemCount + FemaleItemCount;
}
