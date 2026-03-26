using StoreSales;

// ── サンプルデータ取得 ──
var stores = SampleData.CreateStores();
var sales = SampleData.CreateDailySales();

Console.WriteLine("=== LINQ 集計デモ（男女別対応版） ===\n");

// ─────────────────────────────────────────────
// 1. 全店舗の売上合計（合計・男性・女性）
// ─────────────────────────────────────────────
Console.WriteLine("1. 全店舗の売上合計:");
foreach (var g in new Gender?[] { null, Gender.Male, Gender.Female })
{
    var label = SalesAnalyzer.GetGenderLabel(g);
    var total = SalesAnalyzer.GetTotalRevenue(sales, g);
    Console.WriteLine($"   [{label}] {total:#,0} 円");
}

Console.WriteLine();

// ─────────────────────────────────────────────
// 2. 店舗別の売上合計（合計・男性・女性）
// ─────────────────────────────────────────────
Console.WriteLine("2. 店舗別の売上合計:");
foreach (var g in new Gender?[] { null, Gender.Male, Gender.Female })
{
    var label = SalesAnalyzer.GetGenderLabel(g);
    Console.WriteLine($"   ── {label} ──");
    foreach (var item in SalesAnalyzer.GetRevenueByStore(sales, stores, g))
    {
        Console.WriteLine($"      {item.StoreName}: {item.Total:#,0} 円");
    }
}

Console.WriteLine();

// ─────────────────────────────────────────────
// 3. エリア別の平均客数（合計・男性・女性）
// ─────────────────────────────────────────────
Console.WriteLine("3. エリア別の平均客数:");
foreach (var g in new Gender?[] { null, Gender.Male, Gender.Female })
{
    var label = SalesAnalyzer.GetGenderLabel(g);
    Console.WriteLine($"   ── {label} ──");
    foreach (var item in SalesAnalyzer.GetAverageCustomersByArea(sales, stores, g))
    {
        Console.WriteLine($"      {item.Area}: {item.AvgCustomers:F1} 人/日");
    }
}

Console.WriteLine();

// ─────────────────────────────────────────────
// 4. 売上が最も高かった日と店舗名（合計・男性・女性）
// ─────────────────────────────────────────────
Console.WriteLine("4. 売上が最も高かった日:");
foreach (var g in new Gender?[] { null, Gender.Male, Gender.Female })
{
    var label = SalesAnalyzer.GetGenderLabel(g);
    var top = SalesAnalyzer.GetTopSale(sales, stores, g);
    Console.WriteLine($"   [{label}] {top.Date:yyyy/MM/dd} {top.StoreName}: {top.Revenue:#,0} 円");
}

Console.WriteLine();

// ─────────────────────────────────────────────
// 5. 直近3日間の店舗別売上合計（合計・男性・女性）
// ─────────────────────────────────────────────
Console.WriteLine("5. 直近3日間の店舗別売上合計:");
foreach (var g in new Gender?[] { null, Gender.Male, Gender.Female })
{
    var label = SalesAnalyzer.GetGenderLabel(g);
    Console.WriteLine($"   ── {label} ──");
    foreach (var item in SalesAnalyzer.GetRecentSalesByStore(sales, stores, gender: g))
    {
        Console.WriteLine($"      {item.StoreName}: {item.Total:#,0} 円");
    }
}

Console.WriteLine();

// ─────────────────────────────────────────────
// 6. 客単価トップ3（合計・男性・女性）
// ─────────────────────────────────────────────
Console.WriteLine("6. 客単価トップ3:");
foreach (var g in new Gender?[] { null, Gender.Male, Gender.Female })
{
    var label = SalesAnalyzer.GetGenderLabel(g);
    Console.WriteLine($"   ── {label} ──");
    foreach (var item in SalesAnalyzer.GetTopStoresByUnitPrice(sales, stores, gender: g))
    {
        Console.WriteLine($"      {item.StoreName}: {item.UnitPrice:#,0} 円/人");
    }
}

Console.WriteLine();

// ─────────────────────────────────────────────
// 7. 日別の全店舗合計売上（合計・男性・女性）
// ─────────────────────────────────────────────
Console.WriteLine("7. 日別の全店舗合計売上:");
foreach (var g in new Gender?[] { null, Gender.Male, Gender.Female })
{
    var label = SalesAnalyzer.GetGenderLabel(g);
    Console.WriteLine($"   ── {label} ──");
    foreach (var item in SalesAnalyzer.GetDailyTotalRevenue(sales, g))
    {
        Console.WriteLine($"      {item.Date:yyyy/MM/dd}: {item.Total:#,0} 円");
    }
}

Console.WriteLine();

// ─────────────────────────────────────────────
// 8. 売上が全店舗平均を下回った日がある店舗（合計・男性・女性）
// ─────────────────────────────────────────────
Console.WriteLine("8. 売上が全店舗平均を下回った日がある店舗:");
foreach (var g in new Gender?[] { null, Gender.Male, Gender.Female })
{
    var label = SalesAnalyzer.GetGenderLabel(g);
    Console.WriteLine($"   ── {label} ──");
    foreach (var name in SalesAnalyzer.GetStoresBelowDailyAverage(sales, stores, g))
    {
        Console.WriteLine($"      {name}");
    }
}
