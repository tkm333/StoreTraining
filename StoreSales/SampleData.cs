namespace StoreSales;

/// <summary>
/// サンプルデータ生成クラス
/// </summary>
public static class SampleData
{
    /// <summary>
    /// 5店舗分のサンプル店舗データを返す
    /// </summary>
    public static List<Store> CreateStores()
    {
        // ─── VB.NET との比較 ───
        // VB.NET では New Collection(Of Store) や配列で書いていたものが、
        // C# では List<T> + コレクション初期化子 { ... } でまとめて書ける。
        //
        // VB.NET:
        //   Dim stores As New List(Of Store)
        //   Dim s As New Store()
        //   s.StoreId = 1
        //   s.StoreName = "新宿店"
        //   stores.Add(s)
        //
        // C# ではオブジェクト初期化子を使い、new と同時にプロパティを設定できる。
        // new Store { StoreId = 1, StoreName = "新宿店" } のように書く。
        // さらにコレクション初期化子で new List<Store> { item1, item2, ... } とまとめられる。

        return new List<Store>
        {
            new Store { StoreId = 1, StoreName = "新宿店",   Area = "関東" },
            new Store { StoreId = 2, StoreName = "横浜店",   Area = "関東" },
            new Store { StoreId = 3, StoreName = "梅田店",   Area = "関西" },
            new Store { StoreId = 4, StoreName = "なんば店", Area = "関西" },
            new Store { StoreId = 5, StoreName = "博多店",   Area = "九州" },
        };
    }

    /// <summary>
    /// 各店舗×直近7日分（合計35件）の売上データを返す（男女別内訳付き）
    /// </summary>
    public static List<DailySales> CreateDailySales()
    {
        // ─── VB.NET との比較 ───
        // VB.NET では For Each + .Add() でループしながら1件ずつ追加していた。
        //   Dim sales As New List(Of DailySales)
        //   For Each store In stores
        //       For i As Integer = 0 To 6
        //           Dim ds As New DailySales()
        //           ds.StoreId = store.StoreId
        //           ...
        //           sales.Add(ds)
        //       Next
        //   Next
        //
        // C# でもループ＋Add は使えるが、オブジェクト初期化子のおかげで
        // new と同時にプロパティを設定でき、一時変数が不要になる。

        var random = new Random(42); // シード固定で再現性を確保
        var stores = CreateStores();
        var today = DateTime.Today;
        var sales = new List<DailySales>();

        // 店舗ごとの売上規模（大型店ほど売上・客数が多い）
        var storeScale = new Dictionary<int, (int minRevenue, int maxRevenue, int minCustomers, int maxCustomers)>
        {
            { 1, (400_000, 800_000,  300, 600) },  // 新宿店（大型）
            { 2, (250_000, 500_000,  200, 400) },  // 横浜店（中型）
            { 3, (350_000, 700_000,  280, 550) },  // 梅田店（大型）
            { 4, (200_000, 450_000,  180, 380) },  // なんば店（中型）
            { 5, (150_000, 350_000,  120, 280) },  // 博多店（小型）
        };

        // 店舗ごとの女性客比率（店舗の立地・客層で異なる）
        var femaleRatio = new Dictionary<int, double>
        {
            { 1, 0.55 },  // 新宿店：やや女性が多い
            { 2, 0.50 },  // 横浜店：均等
            { 3, 0.60 },  // 梅田店：女性が多い
            { 4, 0.65 },  // なんば店：女性がかなり多い
            { 5, 0.40 },  // 博多店：男性が多い
        };

        foreach (var store in stores)
        {
            var scale = storeScale[store.StoreId];
            var fRatio = femaleRatio[store.StoreId];

            for (int i = 0; i < 7; i++)
            {
                // 合計の客数・売上をまず決める
                int totalCustomers = random.Next(scale.minCustomers, scale.maxCustomers + 1);
                int totalRevenue = random.Next(scale.minRevenue, scale.maxRevenue + 1);

                // 女性比率に ±5% のランダムなブレを加える
                double actualFemaleRatio = fRatio + (random.NextDouble() * 0.10 - 0.05);
                actualFemaleRatio = Math.Clamp(actualFemaleRatio, 0.2, 0.8);

                // 客数を男女に分割
                int femaleCustomers = (int)(totalCustomers * actualFemaleRatio);
                int maleCustomers = totalCustomers - femaleCustomers;

                // 売上を男女に分割（女性の客単価がやや高い想定: 女性比率 + 5%）
                double femaleRevenueRatio = actualFemaleRatio + 0.05;
                int femaleRevenue = (int)(totalRevenue * femaleRevenueRatio);
                int maleRevenue = totalRevenue - femaleRevenue;

                // 購入点数（客数 × 平均1.5〜3点）
                int maleItems = (int)(maleCustomers * (1.5 + random.NextDouble() * 1.5));
                int femaleItems = (int)(femaleCustomers * (1.5 + random.NextDouble() * 1.5));

                sales.Add(new DailySales
                {
                    Date               = today.AddDays(-6 + i),
                    StoreId            = store.StoreId,
                    MaleRevenue        = maleRevenue,
                    MaleCustomerCount  = maleCustomers,
                    MaleItemCount      = maleItems,
                    FemaleRevenue      = femaleRevenue,
                    FemaleCustomerCount = femaleCustomers,
                    FemaleItemCount    = femaleItems,
                });
            }
        }

        return sales;
    }
}
