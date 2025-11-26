# ⚽ Referee Simulator - Hakem Simülatörü

**Unity 2D Hakem Simülasyon Oyunu**

## 🎮 Oyun Hakkında

Referee Simulator, oyuncuların bir futbol hakemi rolünü üstlendiği 2D mobil oyunudur. Maç boyunca çeşitli olaylar karşısında karar verirsiniz ve bu kararlar performans puanınızı, taraftar memnuniyetini ve maçın gidişatını etkiler.

### 🌟 Özellikler

- ⚡ **Event Tabanlı Oyun Sistemi**: 15+ farklı futbol olayı
- 🎯 **Karar Verme Mekaniği**: Her olayda 2-3 seçenek
- 📊 **Performans Takibi**: Detaylı skor ve istatistik sistemi
- 🏆 **Değerlendirme Sistemi**: Maç sonu performans raporu
- 📱 **Mobil Uyumlu**: Android ve iOS için optimize
- 🎨 **Temiz UI**: Kolay kullanılabilir arayüz

## 📂 Proje Yapısı

```
Assets/
├── Scripts/
│   ├── Core/
│   │   ├── GameManager.cs          # Ana oyun yöneticisi (Singleton)
│   │   └── SceneTransitionManager.cs # Sahne geçiş sistemi
│   ├── Events/
│   │   ├── BaseEvent.cs             # Event ScriptableObject base class
│   │   ├── EventOption.cs           # Seçenek ve sonuç yapıları
│   │   └── EventDatabase.cs         # Event yükleme ve yönetim
│   ├── Match/
│   │   ├── MatchManager.cs          # Maç akışı kontrolü
│   │   └── PerformanceTracker.cs    # Performans hesaplama
│   ├── UI/
│   │   ├── MainMenuUI.cs            # Ana menü kontrolcüsü
│   │   ├── MatchUIController.cs     # Maç UI kontrolcüsü
│   │   └── ResultUIController.cs    # Sonuç ekranı kontrolcüsü
│   └── Managers/
│       └── AdMobManager.cs          # Reklam yönetimi (placeholder)
├── Scenes/
│   ├── MainMenu.unity               # Ana menü sahnesi
│   ├── Match.unity                  # Maç sahnesi
│   └── Result.unity                 # Sonuç sahnesi
├── Resources/
│   └── Events/
│       ├── Event_HardTackle.asset   # Sert müdahale olayı
│       ├── Event_Offside.asset      # Ofsayt olayı
│       └── ... (15 event toplam)
├── Art/
│   ├── UI/                          # UI grafikleri
│   ├── Icons/                       # İkonlar
│   └── Characters/                  # Karakter grafikleri
└── Audio/                           # Ses dosyaları

```

## 🚀 Kurulum

### Gereksinimler

- Unity 2022.3 LTS veya üzeri
- TextMeshPro (Unity Package Manager'dan)
- Android Build Support veya iOS Build Support

### Adımlar

1. **Projeyi Unity'de Aç**
   ```
   Unity Hub > Open > Bu klasörü seç
   ```

2. **TextMeshPro İmport Et**
   ```
   Window > TextMeshPro > Import TMP Essential Resources
   ```

3. **Sahneleri Kur**
   - `UNITY_SETUP_GUIDE.md` dosyasını takip et
   - Her sahne için detaylı kurulum talimatları içerir

4. **Test Et**
   - MainMenu sahnesini aç
   - Play butonuna bas

Detaylı kurulum için: [UNITY_SETUP_GUIDE.md](UNITY_SETUP_GUIDE.md)

## 🎯 Nasıl Oynanır?

1. **Ana Menü**: "Başla" butonuna tıklayın
2. **Maç Sırasında**: 
   - Ekranda bir olay gösterilir
   - 2-3 seçenek arasından birini seçin
   - Kararınızın sonuçlarını görün
   - Performans barınızı takip edin
3. **Maç Sonu**: 
   - Detaylı performans raporunuzu görün
   - "Tekrar Oyna" veya "Ana Menü"ye dönün

## 📊 Oyun Mekanikleri

### Performans Sistemi

**Performans Puanı**: 0-100 arası
- Başlangıç: 100
- Doğru kararlar: +5 ile +15 arası
- Yanlış kararlar: -5 ile -25 arası

**Notlar**:
- 90-100: Mükemmel
- 75-89: İyi
- 60-74: Orta
- 40-59: Zayıf
- 0-39: Çok Zayıf

### Etki Faktörleri

1. **Taraftar Memnuniyeti** (0-100)
   - Popüler kararlar: +
   - Cesur/doğru kararlar: -

2. **Stres Seviyesi** (0-100)
   - Zor kararlar stresi artırır
   - Doğru kararlar stresi azaltır

3. **İstatistikler**
   - Doğru karar sayısı
   - Toplam karar sayısı
   - Verilen kartlar (sarı/kırmızı)
   - Verilen fauller

## 🎨 Event Türleri

Oyunda 15 farklı event bulunmaktadır:

1. **Sert Müdahale** - Faul ve kart kararı
2. **Ofsayt Pozisyonu** - Ofsayt değerlendirmesi
3. **Zaman Kazanma** - Sarı kart kararı
4. **Elle Oynama Şüphesi** - Penaltı değerlendirmesi
5. **Simülasyon İddiası** - Dalma değerlendirmesi
6. **Oyuncu Gerginliği** - Kart yönetimi
7. **Avantaj Durumu** - Avantaj kararı
8. **Kaleci Faul** - Penaltı + kart
9. **Korner/Aut** - Basit karar
10. **Şiddet İçeren Hareket** - Kırmızı kart
11. **Oyuncu Sakatlığı** - İnsani karar
12. **Hatalı Taç** - Kural bilgisi
13. **Son Adam Faul** - Kırmızı kart kararı
14. **Korner'de İtiş** - Penaltı kararı
15. **Kaleciye Geri Pas** - Kural uygulaması

## 🔧 Genişletme

### Yeni Event Ekleme

1. Unity'de Assets/Resources/Events'e git
2. Sağ tık > Create > Referee Simulator > Match Event
3. Inspector'da alanları doldur:
   - Event ID (benzersiz)
   - Title (başlık)
   - Description (açıklama)
   - Options (2-3 seçenek)
   - Her seçenek için sonuçlar

Detaylı: [UNITY_SETUP_GUIDE.md](UNITY_SETUP_GUIDE.md) - Event Oluşturma bölümü

### Kod Mimarisi

**Singleton Pattern**: GameManager, SceneTransitionManager, AdMobManager

**ScriptableObject Pattern**: Event sistemi için

**Observer Pattern**: UI güncellemeleri için

**Event-Driven**: Tüm oyun akışı event tabanlı

## 📱 Build Alma

### Android

```
File > Build Settings
- Platform: Android
- Add Open Scenes (MainMenu, Match, Result)
- Build

Player Settings:
- Package Name: com.yourcompany.refereesimulator
- Minimum API: 21 (Android 5.0)
- Target API: Automatic
- Scripting Backend: IL2CPP
- Target Architectures: ARM64
```

### iOS

```
File > Build Settings
- Platform: iOS
- Add Open Scenes
- Build

Player Settings:
- Bundle Identifier: com.yourcompany.refereesimulator
- Target minimum iOS Version: 12.0
```

## 🎯 AdMob Entegrasyonu

### Şu Anki Durum
AdMobManager placeholder modda çalışıyor. Gerçek reklamlar için:

1. Google Mobile Ads SDK'yı import et
2. AdMob hesabı oluştur
3. Ad Unit ID'lerini al
4. AdMobManager Inspector'da ID'leri gir
5. AdMobManager.cs içindeki TODO'ları tamamla

Detaylı: [UNITY_SETUP_GUIDE.md](UNITY_SETUP_GUIDE.md) - AdMob Entegrasyonu

## 🐛 Sorun Giderme

### Events Yüklenmiyor
- Resources/Events klasörünü kontrol et
- .asset dosyalarının doğru formatta olduğundan emin ol

### UI Çalışmıyor
- Canvas'ta EventSystem var mı kontrol et
- Inspector'daki referansları kontrol et

### Scene Geçişi Çalışmıyor
- Build Settings'de sahnelerin ekli olduğunu kontrol et

Daha fazla: [UNITY_SETUP_GUIDE.md](UNITY_SETUP_GUIDE.md) - Sorun Giderme

## 📚 Kod Dokümantasyonu

Her script dosyası detaylı XML yorumları içerir:

```csharp
/// <summary>
/// Açıklama
/// </summary>
public void FunctionName() { }
```

Visual Studio veya Rider'da intellisense ile görüntülenebilir.

## 🎓 Öğrenme Kaynakları

Projede kullanılan Unity kavramları:
- Singleton Pattern
- ScriptableObjects
- UI System (Canvas, TextMeshPro)
- Scene Management
- Coroutines
- Event Systems

## 🤝 Katkıda Bulunma

Projeyi geliştirmek için:
1. Yeni event'ler ekleyin
2. UI/UX iyileştirmeleri yapın
3. Ses efektleri ekleyin
4. Animasyonlar ekleyin
5. Çoklu dil desteği ekleyin

## 📄 Lisans

Bu proje eğitim amaçlı oluşturulmuştur.

## 👨‍💻 Geliştirici Notları

### Kod Kalitesi
- Tüm scriptler SOLID prensiplere uygun yazılmıştır
- Her fonksiyon tek sorumluluk prensibi ile yazılmıştır
- Extensible yapı: Kolayca yeni özellikler eklenebilir

### Performans
- Object pooling kullanılabilir (gelecek güncellemeler için)
- Event sistemi Resources.Load kullanır (başlangıçta yüklenir)
- UI güncellemeleri optimize edilmiştir

### Test
- Play mode'da tam oyun akışı test edilebilir
- Console logları detaylı debug bilgisi verir
- Her event bağımsız test edilebilir

## 📞 İletişim

Sorularınız için:
- Unity Forums
- Stack Overflow (unity3d tag)
- Unity Learn

## 🎉 Teşekkürler

Unity 2D Referee Simulator kullandığınız için teşekkürler!

---

**Version**: 1.0  
**Unity Version**: 2022.3 LTS  
**Platform**: Android/iOS  
**Son Güncelleme**: 2025


