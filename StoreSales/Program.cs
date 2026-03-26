using StoreSales;

// ── サンプルデータ取得 ──
var stores = SampleData.CreateStores();
var sales = SampleData.CreateDailySales();

Console.WriteLine("=== LINQ 集計デモ ===\n");

// ─────────────────────────────────────────────
// 1. 全店舗の売上合計
// ─────────────────────────────────────────────
// VB.NET（For Each + 変数で集計する場合）:
//   Dim total As Decimal = 0
//   For Each s As DailySales In sales
//       total += s.Revenue
//   Next
//
// → LINQ なら1行で書ける:
var totalRevenue = sales.Sum(s => s.Revenue);
Console.WriteLine($"1. 全店舗の売上合計: {totalRevenue:#,0} 円");

Console.WriteLine();

// ─────────────────────────────────────────────
// 2. 店舗別の売上合計（店舗名付き）
// ─────────────────────────────────────────────
// VB.NET（For Each + Dictionary で集計する場合）:
//   Dim dict As New Dictionary(Of Integer, Decimal)
//   For Each s As DailySales In sales
//       If dict.ContainsKey(s.StoreId) Then
//           dict(s.StoreId) += s.Revenue
//       Else
//           dict(s.StoreId) = s.Revenue
//       End If
//   Next
//   For Each store In stores
//       Console.WriteLine(store.StoreName & ": " & dict(store.StoreId))
//   Next
//
// → LINQ なら GroupBy + Join で簡潔に:
var salesByStore = sales
    .GroupBy(s => s.StoreId)
    .Join(stores,
        g => g.Key,
        st => st.StoreId,
        (g, st) => new { st.StoreName, Total = g.Sum(s => s.Revenue) });

Console.WriteLine("2. 店舗別の売上合計:");
foreach (var item in salesByStore)
{
    Console.WriteLine($"   {item.StoreName}: {item.Total:#,0} 円");
}

Console.WriteLine();

// ─────────────────────────────────────────────
// 3. エリア別の平均客数
// ─────────────────────────────────────────────
// VB.NET（For Each + Dictionary で合計・件数を持つ場合）:
//   Dim areaSum As New Dictionary(Of String, Integer)
//   Dim areaCount As New Dictionary(Of String, Integer)
//   For Each s As DailySales In sales
//       Dim area As String = storeDict(s.StoreId).Area   ' 別途 StoreId→Area の辞書が必要
//       If areaSum.ContainsKey(area) Then
//           areaSum(area) += s.CustomerCount
//           areaCount(area) += 1
//       Else
//           areaSum(area) = s.CustomerCount
//           areaCount(area) = 1
//       End If
//   Next
//   For Each key In areaSum.Keys
//       Console.WriteLine(key & ": " & (areaSum(key) / areaCount(key)))
//   Next
//
// → LINQ なら Join + GroupBy + Average で:
var avgCustomersByArea = sales
    .Join(stores,
        s => s.StoreId,
        st => st.StoreId,
        (s, st) => new { st.Area, s.CustomerCount })
    .GroupBy(x => x.Area)
    .Select(g => new { Area = g.Key, AvgCustomers = g.Average(x => x.CustomerCount) });

Console.WriteLine("3. エリア別の平均客数:");
foreach (var item in avgCustomersByArea)
{
    Console.WriteLine($"   {item.Area}: {item.AvgCustomers:F1} 人/日");
}

Console.WriteLine();

// ─────────────────────────────────────────────
// 4. 売上が最も高かった日と店舗名
// ─────────────────────────────────────────────
// VB.NET（For Each でMaxを探す場合）:
//   Dim maxSale As DailySales = sales(0)
//   For Each s As DailySales In sales
//       If s.Revenue > maxSale.Revenue Then
//           maxSale = s
//       End If
//   Next
//   Dim storeName As String = ""
//   For Each st As Store In stores
//       If st.StoreId = maxSale.StoreId Then
//           storeName = st.StoreName
//           Exit For
//       End If
//   Next
//   Console.WriteLine(maxSale.Date & " " & storeName & ": " & maxSale.Revenue)
//
// → LINQ なら OrderByDescending + First + Join で:
var topSale = sales
    .OrderByDescending(s => s.Revenue)
    .First();

var topStoreName = stores.First(st => st.StoreId == topSale.StoreId).StoreName;

Console.WriteLine("4. 売上が最も高かった日:");
Console.WriteLine($"   {topSale.Date:yyyy/MM/dd} {topStoreName}: {topSale.Revenue:#,0} 円");
