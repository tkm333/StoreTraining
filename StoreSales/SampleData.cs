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
    /// 各店舗×直近7日分（合計35件）の売上データを返す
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

        foreach (var store in stores)
        {
            var scale = storeScale[store.StoreId];

            for (int i = 0; i < 7; i++)
            {
                int customerCount = random.Next(scale.minCustomers, scale.maxCustomers + 1);
                int revenue = random.Next(scale.minRevenue, scale.maxRevenue + 1);
                // 客数に対して平均1.5〜3点の購入と仮定
                int itemCount = (int)(customerCount * (1.5 + random.NextDouble() * 1.5));

                sales.Add(new DailySales
                {
                    Date          = today.AddDays(-6 + i), // 6日前〜今日
                    StoreId       = store.StoreId,
                    Revenue       = revenue,
                    CustomerCount = customerCount,
                    ItemCount     = itemCount,
                });
            }
        }

        return sales;
    }
}
