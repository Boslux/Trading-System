# Market System

A layered, extensible trading and economy system for Unity games. The core business rules are independent of Unity; engine-specific code handles scene, ScriptableObject and UI integration.

## Features

- Centralized wallet and inventory management
- Buy/sell operations with stock, balance and capacity validation
- Dynamic pricing based on scarcity and overstock
- Configurable economy rules and unlimited-stock listings
- Events for UI updates, transaction results and errors
- Replaceable persistence and pricing implementations

## Architecture

| Layer | Responsibility |
| --- | --- |
| Domain | Currency, item definitions, inventory entries, market listings and transaction results |
| Application | `TradeService`, `DynamicPriceService`, `WalletService` and interfaces |
| Infrastructure | In-memory wallet, inventory and market catalog implementations |
| UnityIntegration | ScriptableObject assets, `UnityMarketContext`, HUD and item-row binders |

## Getting started

1. Place the market source files in your Unity project's `Assets/Scripts/Market` directory.
2. Create item assets via **Create > Market > Market Item** and assign IDs, prices, stack limits and trading permissions.
3. Create a catalog using **Create > Market > Market Catalog**, configuring starting money, inventory capacity, economy settings and stock.
4. Add `UnityMarketContext` to a GameObject and assign the catalog.
5. Connect `MarketHudBinder` and `MarketItemRowBinder` to your UI as needed.

## Transaction flow

A purchase validates the item, market stock, inventory capacity and wallet balance before updating money, stock and inventory. A sale validates the player's inventory before transferring items and crediting the wallet. Failed transactions preserve the original balances according to the documented design.

```csharp
var result = market.Buy("wood", 3);
if (!result.IsSuccess)
    Debug.Log(result.Error);
```

## Pricing and extension points

`DynamicPriceService` uses base prices, buy/sell multipliers, scarcity and overstock adjustments. Implement `IPriceService` to customize price policies. Replace `IWallet`, `IInventory` and `IMarketCatalog` implementations to integrate persistence or external services without changing application logic.

## Validation

The original project documentation reports a .NET console smoke test: starting balance 100, initial stock 10, buy price 10 and sell price 5. Buying three units and selling one gives:

```text
buy=True sell=True balance=73 stock=8 inv=2
```

Unity Editor validation is still required. See the original Turkish documentation below for detailed setup and event descriptions.

---

## Türkçe dokümantasyon


Unity oyunlari icin katmanli, test edilebilir ve kolay genisletilebilir bir ticaret sistemi.

Bu paket oyuncu parasi, envanter, market stogu, alis-satis islemleri ve basit ekonomi kurallarini birbirinden ayrilmis katmanlarla yonetir. Is kurallari Unity'ye bagli degildir; Unity tarafindaki dosyalar sadece sahne, ScriptableObject ve UI baglantilarini kurar.

## Sistem Ozeti

Market System su problemleri cozmek icin hazirlandi:

- Oyuncunun parasini merkezi bir cuzdan uzerinden arttirma ve azaltma.
- Oyuncu envanterine urun ekleme ve envanterden urun cikarma.
- Market stogunu alis-satis islemlerine gore otomatik guncelleme.
- Stok durumuna bagli dinamik fiyat hesaplama.
- UI tarafina para, stok, fiyat, hata mesaji ve islem sonucu event'leri gonderme.
- Oyun ici odul, ceza, loot, gorev, NPC tuccar veya save/load sistemleriyle kolay entegrasyon.

## Klasor Yapisi

```text
Assets/Scripts/Market
+-- Domain
+-- Application
+-- Infrastructure
+-- UnityIntegration
```

### Domain

Is kurallarinin en saf oldugu katmandir. UnityEngine referansi yoktur.

Icerik:

- `CurrencyAmount`: Negatif olamayan para degeri.
- `MarketItemDefinition`: Urun kimligi, gorunen ad, fiyatlar, stack limiti ve ticaret izni.
- `MarketListing`: Market stogu, hedef stok ve sonsuz stok davranisi.
- `InventoryEntry`: Oyuncunun sahip oldugu urun ve adet bilgisi.
- `EconomySettings`: Fiyat carpani ve stok etkisi ayarlari.
- `TradeReceipt`: Basarili islemden sonra uretilen islem kaydi.
- `TradeResult`: Basarili veya hatali islem sonucu.

### Application

Alis-satis senaryolarini yoneten katmandir. Domain nesnelerini kullanir, fakat verinin nerede tutuldugunu bilmez.

Icerik:

- `TradeService`: Satin alma ve satma use-case'lerini calistirir.
- `DynamicPriceService`: Stok durumuna gore alis ve satis fiyatlarini hesaplar.
- `WalletService`: Dis sistemler icin para ekleme ve harcama operasyonlari sunar.
- `IWallet`, `IInventory`, `IMarketCatalog`, `IPriceService`: Bagimliliklari soyutlayan arayuzler.

### Infrastructure

Application katmaninin ihtiyac duydugu arayuzlerin oyun icinde hemen kullanilabilecek bellek tabanli implementasyonlaridir.

Icerik:

- `InMemoryWallet`
- `InMemoryInventory`
- `InMemoryMarketCatalog`

Bu siniflar save/load, database, remote ekonomi veya oyuncu profil sistemi gelene kadar dogrudan kullanilabilir. Daha sonra ayni interface'leri implemente eden kalici sistemlerle degistirilebilir.

### UnityIntegration

Unity sahnesi ve UI baglantilari bu katmandadir.

Icerik:

- `MarketItemAsset`: Urunleri ScriptableObject olarak tanimlar.
- `MarketCatalogAsset`: Baslangic parasi, envanter kapasitesi, ekonomi ayarlari ve market stoklarini tutar.
- `UnityMarketContext`: Core sistemi Unity sahnesinde kurar ve disariya pratik methodlar acar.
- `MarketHudBinder`: Para ve islem mesajlarini UI text alanlarina basar.
- `MarketItemRowBinder`: Tek bir urun satiri icin al/sat butonlarini, fiyatlari, stogu ve oyuncu envanterini baglar.

## Temel Akis

Satin alma:

1. UI veya oyun kodu `UnityMarketContext.Buy(itemId, quantity)` cagirir.
2. `TradeService` urunun markette olup olmadigini kontrol eder.
3. Market stogu, envanter kapasitesi ve oyuncu parasi dogrulanir.
4. Para cuzdan bakiyesinden duser.
5. Market stogu azalir.
6. Urun oyuncu envanterine eklenir.
7. `TradeCompleted`, `MoneyChanged`, `InventoryChanged` ve `CatalogChanged` event'leri tetiklenir.

Satis:

1. UI veya oyun kodu `UnityMarketContext.Sell(itemId, quantity)` cagirir.
2. Oyuncu envanterinde yeterli urun olup olmadigi kontrol edilir.
3. Urun envanterden cikarilir.
4. Market stogu artar.
5. Satis geliri oyuncu cuzdanina eklenir.
6. Ilgili event'ler UI tarafina yayilir.

Islem basarisiz olursa para, stok ve envanter dengesi korunur. UI hata mesajini `TradeFailed` event'iyle alir.

## Ekonomi Kurallari

Fiyatlar `DynamicPriceService` tarafindan hesaplanir.

Alis fiyati:

- `BaseBuyPrice` temel alinir.
- `BuyPriceMultiplier` uygulanir.
- Stok hedef stokun altina dustukce `ScarcityPriceMultiplier` etkisiyle fiyat artabilir.

Satis fiyati:

- `BaseSellPrice` temel alinir.
- `SellPriceMultiplier` uygulanir.
- Market hedef stokun uzerine ciktikca `OverstockDiscountMultiplier` etkisiyle satis getirisi azalabilir.

Sonsuz stoklu urunlerde stok kaynakli fiyat etkisi uygulanmaz.

## Unity'de Kurulum

1. Projeyi Unity projenizin `Assets/Scripts/Market` klasorune koyun.
2. Unity Editor'da `Create > Market > Market Item` ile urun asset'leri olusturun.
3. Her urun icin su alanlari doldurun:
   - `Id`: Kod tarafinda kullanilacak benzersiz kimlik.
   - `Display Name`: UI'da gorunecek ad.
   - `Base Buy Price`: Oyuncunun marketten alirken odeyecegi temel fiyat.
   - `Base Sell Price`: Oyuncunun markete satarken kazanacagi temel fiyat.
   - `Max Stack`: Oyuncu envanterindeki maksimum adet.
   - `Is Tradable`: Urun alis-satisa acik mi?
4. `Create > Market > Market Catalog` ile katalog asset'i olusturun.
5. Katalogda baslangic parasi, envanter kapasitesi ve ekonomi carpanlarini ayarlayin.
6. Katalog entry listesine urunleri, stoklari ve hedef stoklari ekleyin.
7. Sahneye bos bir GameObject ekleyip `UnityMarketContext` component'ini takin.
8. `UnityMarketContext` uzerine katalog asset'ini baglayin.
9. Para ve mesaj gostermek icin `MarketHudBinder` kullanin.
10. Her urun satiri icin `MarketItemRowBinder` kullanin.

## UI Baglantilari

`MarketHudBinder`:

- `Balance Text`: Oyuncunun parasini gosterir.
- `Message Text`: Basarili islem veya hata mesajlarini gosterir.
- `Money Prefix`: Para metninin basina yazilacak ifade.

`MarketItemRowBinder`:

- `Market`: Sahnedeki `UnityMarketContext`.
- `Item`: Satirin temsil ettigi `MarketItemAsset`.
- `Name Text`: Urun adi.
- `Stock Text`: Market stogu.
- `Buy Price Text`: Secili adet icin alis fiyati.
- `Sell Price Text`: Secili adet icin satis fiyati.
- `Inventory Text`: Oyuncunun sahip oldugu adet.
- `Quantity Input`: Alinacak veya satilacak adet.
- `Buy Button`: Satin alma islemini baslatir.
- `Sell Button`: Satis islemini baslatir.

## Koddan Kullanim

```csharp
public class RewardExample : MonoBehaviour
{
    [SerializeField] private UnityMarketContext market;

    public void GiveQuestReward()
    {
        market.AddMoney(150);
    }

    public void BuyWood()
    {
        var result = market.Buy("wood", 3);
        if (!result.IsSuccess)
        {
            Debug.Log(result.Error);
        }
    }
}
```

## Event'ler

`UnityMarketContext` su event'leri disariya acar:

- `MoneyChanged`: Para degistiginde tetiklenir.
- `InventoryChanged`: Oyuncu envanteri degistiginde tetiklenir.
- `CatalogChanged`: Market stogu degistiginde tetiklenir.
- `TradeCompleted`: Alis veya satis basariyla tamamlandiginda tetiklenir.
- `TradeFailed`: Islem reddedildiginde hata mesaji dondurur.

## Genisletme Noktalari

Save/load:

- `InMemoryWallet`, `InMemoryInventory` ve `InMemoryMarketCatalog` yerine kalici veri kullanan implementasyonlar yazilabilir.
- Application katmani interface uzerinden calistigi icin `TradeService` degismeden kalir.

NPC tuccarlar:

- Her NPC icin farkli `MarketCatalogAsset` kullanilabilir.
- Farkli ekonomi ayarlariyla pahali, ucuz, sinirli stoklu veya sonsuz stoklu tuccarlar yapilabilir.

Gorev ve odul sistemleri:

- Para odulu icin `UnityMarketContext.AddMoney(amount)` kullanilir.
- Harcama veya ceza icin `UnityMarketContext.TrySpendMoney(amount)` kullanilir.
- Bu islemler UI'ya ayni para event'iyle yansir.

Fiyat politikasi:

- `IPriceService` implemente edilerek baska fiyat sistemi yazilabilir.
- Ornekler: bolgeye gore fiyat, oyuncu itibarina gore indirim, sezonluk piyasa, talep bazli ekonomi.

## Dogrulama

Core katman gecici bir .NET console projesinde smoke test ile calistirildi.

Test senaryosu:

- Baslangic parasi: `100`
- Urun: `wood`
- Alis fiyati: `10`
- Satis fiyati: `5`
- Market stogu: `10`
- Islem: `3` adet satin al, sonra `1` adet sat

Beklenen sonuc:

```text
buy=True sell=True balance=73 stock=8 inv=2
```

Unity Editor dogrulamasi proje Unity ortamina eklendikten sonra yapilmalidir.
