# Gökiz — İHA Görev Planı Doğrulayıcı

*Gökiz: "gökyüzündeki iz"*

Gökiz, bir İHA görev planını uçuştan önce kontrol eder. Yasak bölgeye giren rota noktaları, hava aracının sınırları dışındaki irtifalar veya menzili aşan rotalar gibi sorunları raporlar.

> Eğitim amaçlı bir projedir. Gerçek bir hava aracına bağlanmaz ve gerçek uçuş güvenliği kararı vermez.

## Kullanılan teknolojiler
C#, .NET 10, WPF, NUnit

## Mimari
- **Gokiz.Core** – Modeller ve doğrulama mantığı (arayüzden bağımsız)
- **Gokiz.Tests** – NUnit testleri
- **Gokiz.Desktop** – WPF kullanıcı arayüzü

## Önem dereceleri
| Seviye | Anlamı |
|---|---|
| Valid | Bütün kontrollerden geçti |
| Warning | İncelenmesi gereken bir durum var |
| Critical | Kural ihlali, bu planla uçulmamalı |
| Invalid | Veri eksik veya bozuk, değerlendirilemiyor |

## Planlanan kurallar

**Aşama 1 – Veri bütünlüğü** (bir kontrol Invalid olursa Aşama 2 çalışmaz)

| Kod | Kontrol |
|---|---|
| DATA-001 | JSON dosyası okunabiliyor mu |
| DATA-002 | Zorunlu alanlar var mı |
| DATA-003 | Koordinatlar geçerli mi (NaN yok, enlem −90..90, boylam −180..180) |
| DATA-004 | Nokta kimlikleri benzersiz mi |
| DATA-005 | Sıra numaraları tutarlı mı |
| DATA-006 | En az bir kalkış noktası ve bir rota noktası var mı |

**Aşama 2 – Görev kuralları**

| Kod | Kontrol | Sonuç |
|---|---|---|
| ALT-001 | İrtifa hava aracının sınırları içinde mi | Critical |
| NFZ-001 | Nokta yasak bölgenin içinde mi | Critical |
| RNG-001 / RNG-002 | Rota + dönüş menzili aşıyor mu / sınıra yakın mı | Critical / Warning |
| WPT-001 | Ardışık iki nokta çok mu yakın | Warning |
| TRN-001 | Dönüş açısı çok mu keskin | Warning |

## Yol haritası
- [x] Faz 0 – Proje kurulumu
- [x] Faz 1 – Temel modeller, doğrulama tipleri, ilk testler
- [ ] Faz 2 – Coğrafi hesaplamalar (Haversine mesafe, yön açısı, nokta poligon içinde mi)
- [ ] Faz 3 – Aşama 1 kuralları ve JSON okuma
- [ ] Faz 4 – Aşama 2 kuralları
- [ ] Faz 5 – MissionValidator, Moq ve entegrasyon testleri
- [ ] Faz 6 – GitHub Actions ile sürekli entegrasyon, kod kapsamı
- [ ] Faz 7 – WPF arayüzü

## Bilinen sınırlamalar
- Yasak bölge kontrolü yalnızca rota noktalarını kapsar. İki nokta arasındaki rota parçasının yasak bölgeden geçmesi henüz tespit edilmiyor.

## Lisans
MIT
