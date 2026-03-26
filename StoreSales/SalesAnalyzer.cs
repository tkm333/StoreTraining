namespace StoreSales;

/// <summary>
/// 売上データの集計・分析を行う静的クラス
/// </summary>
public static class SalesAnalyzer
{
    // ── 性別に応じた値を取得するヘルパー ──
    // Gender? が null なら合計、Male/Female なら男女別の値を返す。
    // これにより各集計メソッドのロジックを重複させずに済む。

    private static decimal GetRevenue(DailySales s, Gender? gender) => gender switch
    {
        Gender.Male   => s.MaleRevenue,
        Gender.Female => s.FemaleRevenue,
        _             => s.Revenue,
    };

    private static int GetCustomerCount(DailySales s, Gender? gender) => gender switch
    {
        Gender.Male   => s.MaleCustomerCount,
        Gender.Female => s.FemaleCustomerCount,
        _             => s.CustomerCount,
    };

    private static int GetItemCount(DailySales s, Gender? gender) => gender switch
    {
        Gender.Male   => s.MaleItemCount,
        Gender.Female => s.FemaleItemCount,
        _             => s.ItemCount,
    };

    /// <summary>
    /// 性別ラベルを返す（表示用）
    /// </summary>
    public static string GetGenderLabel(Gender? gender) => gender switch
    {
        Gender.Male   => "男性",
        Gender.Female => "女性",
        _             => "合計",
    };

    /// <summary>
    /// 全店舗の売上合計を返す
    /// </summary>
    public static decimal GetTotalRevenue(List<DailySales> sales, Gender? gender = null)
    {
        return sales.Sum(s => GetRevenue(s, gender));
    }

    /// <summary>
    /// 店舗別の売上合計を返す
    /// </summary>
    public static IEnumerable<(string StoreName, decimal Total)> GetRevenueByStore(
        List<DailySales> sales, List<Store> stores, Gender? gender = null)
    {
        return sales
            .GroupBy(s => s.StoreId)
            .Join(stores,
                g => g.Key,
                st => st.StoreId,
                (g, st) => (st.StoreName, Total: g.Sum(s => GetRevenue(s, gender))));
    }

    /// <summary>
    /// 全店舗の客数合計を返す
    /// </summary>
    public static int GetTotalCustomerCount(List<DailySales> sales, Gender? gender = null)
    {
        return sales.Sum(s => GetCustomerCount(s, gender));
    }

    /// <summary>
    /// 店舗別の客数合計を返す
    /// </summary>
    public static IEnumerable<(string StoreName, int Total)> GetCustomerCountByStore(
        List<DailySales> sales, List<Store> stores, Gender? gender = null)
    {
        return sales
            .GroupBy(s => s.StoreId)
            .Join(stores,
                g => g.Key,
                st => st.StoreId,
                (g, st) => (st.StoreName, Total: g.Sum(s => GetCustomerCount(s, gender))));
    }

    /// <summary>
    /// エリア別の平均客数を返す
    /// </summary>
    public static IEnumerable<(string Area, double AvgCustomers)> GetAverageCustomersByArea(
        List<DailySales> sales, List<Store> stores, Gender? gender = null)
    {
        return sales
            .Join(stores,
                s => s.StoreId,
                st => st.StoreId,
                (s, st) => new { st.Area, Customers = GetCustomerCount(s, gender) })
            .GroupBy(x => x.Area)
            .Select(g => (Area: g.Key, AvgCustomers: g.Average(x => (double)x.Customers)));
    }

    /// <summary>
    /// 売上が最も高かった日の情報を返す
    /// </summary>
    public static (DateTime Date, string StoreName, decimal Revenue) GetTopSale(
        List<DailySales> sales, List<Store> stores, Gender? gender = null)
    {
        var topSale = sales
            .OrderByDescending(s => GetRevenue(s, gender))
            .First();

        var storeName = stores.First(st => st.StoreId == topSale.StoreId).StoreName;

        return (topSale.Date, storeName, GetRevenue(topSale, gender));
    }

    /// <summary>
    /// 直近N日間の店舗別売上合計を返す
    /// </summary>
    public static IEnumerable<(string StoreName, decimal Total)> GetRecentSalesByStore(
        List<DailySales> sales, List<Store> stores, int days = 3, Gender? gender = null)
    {
        var cutoff = DateTime.Today.AddDays(-(days - 1));

        return sales
            .Where(s => s.Date >= cutoff)
            .GroupBy(s => s.StoreId)
            .Join(stores,
                g => g.Key,
                st => st.StoreId,
                (g, st) => (st.StoreName, Total: g.Sum(s => GetRevenue(s, gender))));
    }

    /// <summary>
    /// 客単価が高い店舗の上位N件を返す
    /// </summary>
    public static IEnumerable<(string StoreName, decimal UnitPrice)> GetTopStoresByUnitPrice(
        List<DailySales> sales, List<Store> stores, int count = 3, Gender? gender = null)
    {
        return sales
            .GroupBy(s => s.StoreId)
            .Select(g => new
            {
                StoreId = g.Key,
                UnitPrice = g.Sum(s => GetRevenue(s, gender)) / g.Sum(s => (decimal)GetCustomerCount(s, gender))
            })
            .Join(stores,
                x => x.StoreId,
                st => st.StoreId,
                (x, st) => (st.StoreName, x.UnitPrice))
            .OrderByDescending(x => x.UnitPrice)
            .Take(count);
    }

    /// <summary>
    /// 日別の全店舗合計売上を日付昇順で返す
    /// </summary>
    public static IEnumerable<(DateTime Date, decimal Total)> GetDailyTotalRevenue(
        List<DailySales> sales, Gender? gender = null)
    {
        return sales
            .GroupBy(s => s.Date)
            .Select(g => (Date: g.Key, Total: g.Sum(s => GetRevenue(s, gender))))
            .OrderBy(x => x.Date);
    }

    /// <summary>
    /// 全店舗の購入数合計を返す
    /// </summary>
    public static int GetTotalItemCount(List<DailySales> sales, Gender? gender = null)
    {
        return sales.Sum(s => GetItemCount(s, gender));
    }

    /// <summary>
    /// 店舗別の購入数合計を返す
    /// </summary>
    public static IEnumerable<(string StoreName, int Total)> GetItemCountByStore(
        List<DailySales> sales, List<Store> stores, Gender? gender = null)
    {
        return sales
            .GroupBy(s => s.StoreId)
            .Join(stores,
                g => g.Key,
                st => st.StoreId,
                (g, st) => (st.StoreName, Total: g.Sum(s => GetItemCount(s, gender))));
    }

    /// <summary>
    /// 店舗別の平均購入点数（1人あたり）を返す
    /// </summary>
    public static IEnumerable<(string StoreName, double AvgItemsPerCustomer)> GetAvgItemsPerCustomerByStore(
        List<DailySales> sales, List<Store> stores, Gender? gender = null)
    {
        return sales
            .GroupBy(s => s.StoreId)
            .Select(g => new
            {
                StoreId = g.Key,
                AvgItems = (double)g.Sum(s => GetItemCount(s, gender)) / g.Sum(s => GetCustomerCount(s, gender))
            })
            .Join(stores,
                x => x.StoreId,
                st => st.StoreId,
                (x, st) => (st.StoreName, AvgItemsPerCustomer: x.AvgItems));
    }

    /// <summary>
    /// 売上が全店舗日別平均を下回った日がある店舗名の一覧を返す
    /// </summary>
    public static IEnumerable<string> GetStoresBelowDailyAverage(
        List<DailySales> sales, List<Store> stores, Gender? gender = null)
    {
        var dailyAvg = sales
            .GroupBy(s => s.Date)
            .ToDictionary(g => g.Key, g => g.Average(s => (double)GetRevenue(s, gender)));

        return sales
            .Where(s => (double)GetRevenue(s, gender) < dailyAvg[s.Date])
            .Select(s => s.StoreId)
            .Distinct()
            .Join(stores,
                id => id,
                st => st.StoreId,
                (id, st) => st.StoreName);
    }
}
