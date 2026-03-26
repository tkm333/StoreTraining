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

Console.WriteLine();

// ─────────────────────────────────────────────
// 5. 直近3日間だけに絞った店舗別売上合計
// ─────────────────────────────────────────────
// Where:    条件に合う要素だけを抽出する（ここでは直近3日間の売上のみ）
// GroupBy:  StoreId ごとにグループ化し、店舗単位でまとめる
// Join:     stores と結合して店舗名を取得する
// Sum:      グループ内の Revenue を合計する
var threeDaysAgo = DateTime.Today.AddDays(-2);

var recentSalesByStore = sales
    .Where(s => s.Date >= threeDaysAgo)
    .GroupBy(s => s.StoreId)
    .Join(stores,
        g => g.Key,
        st => st.StoreId,
        (g, st) => new { st.StoreName, Total = g.Sum(s => s.Revenue) });

Console.WriteLine("5. 直近3日間の店舗別売上合計:");
foreach (var item in recentSalesByStore)
{
    Console.WriteLine($"   {item.StoreName}: {item.Total:#,0} 円");
}

Console.WriteLine();

// ─────────────────────────────────────────────
// 6. 客単価（Revenue ÷ CustomerCount）が最も高い店舗トップ3
// ─────────────────────────────────────────────
// GroupBy:          StoreId ごとにグループ化する
// Sum:             グループ内の Revenue / CustomerCount をそれぞれ合計する
// Select:          合計値から客単価を算出し、新しい匿名型に射影する
// Join:            stores と結合して店舗名を取得する
// OrderByDescending: 客単価の降順に並べる
// Take:            先頭3件（トップ3）だけを取り出す
var topUnitPrice = sales
    .GroupBy(s => s.StoreId)
    .Select(g => new
    {
        StoreId = g.Key,
        UnitPrice = g.Sum(s => s.Revenue) / g.Sum(s => s.CustomerCount)
    })
    .Join(stores,
        x => x.StoreId,
        st => st.StoreId,
        (x, st) => new { st.StoreName, x.UnitPrice })
    .OrderByDescending(x => x.UnitPrice)
    .Take(3);

Console.WriteLine("6. 客単価トップ3:");
foreach (var item in topUnitPrice)
{
    Console.WriteLine($"   {item.StoreName}: {item.UnitPrice:#,0} 円/人");
}

Console.WriteLine();

// ─────────────────────────────────────────────
// 7. 日別の全店舗合計売上（日付昇順）
// ─────────────────────────────────────────────
// GroupBy:  Date ごとにグループ化し、日単位でまとめる
// Select:   各グループから日付と合計売上を射影する
// OrderBy:  Date の昇順（古い順→新しい順）に並べ替える
// Sum:      グループ内の Revenue を合計する
var dailyTotal = sales
    .GroupBy(s => s.Date)
    .Select(g => new { Date = g.Key, Total = g.Sum(s => s.Revenue) })
    .OrderBy(x => x.Date);

Console.WriteLine("7. 日別の全店舗合計売上:");
foreach (var item in dailyTotal)
{
    Console.WriteLine($"   {item.Date:yyyy/MM/dd}: {item.Total:#,0} 円");
}

Console.WriteLine();

// ─────────────────────────────────────────────
// 8. 売上が全店舗平均を下回った日がある店舗の一覧
// ─────────────────────────────────────────────
// GroupBy:  Date ごとにグループ化し、日別の全店舗平均売上を求める
// Average:  各日のグループ内で Revenue の平均を算出する
// ToDictionary: 日付→平均売上のディクショナリに変換し、高速に参照できるようにする
// Where:    各売上レコードが「その日の全店舗平均」を下回るかを判定する
// Select:   条件を満たした売上から StoreId を射影する
// Distinct: 重複する StoreId を除去して一意にする
// Join:     stores と結合して店舗名を取得する
var dailyAvg = sales
    .GroupBy(s => s.Date)
    .ToDictionary(g => g.Key, g => g.Average(s => s.Revenue));

var belowAvgStores = sales
    .Where(s => s.Revenue < dailyAvg[s.Date])
    .Select(s => s.StoreId)
    .Distinct()
    .Join(stores,
        id => id,
        st => st.StoreId,
        (id, st) => st.StoreName);

Console.WriteLine("8. 売上が全店舗平均を下回った日がある店舗:");
foreach (var name in belowAvgStores)
{
    Console.WriteLine($"   {name}");
}
