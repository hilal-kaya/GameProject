Tank Savaşı Projesi

> Ders: Oyun Programlama
> Öğrenci: Hilal Kaya
> Öğrenci No: 22360859046

---

## OYNANIŞ BAĞLANTISI (Live Demo)
Oyunun WebGL build alınmış, tarayıcı üzerinden oynanabilir versiyonuna aşağıdaki bağlantıdan ulaşabilirsiniz:

###  [ Oyunu Oynamak İçin Tıkla (itch.io)](https://hilal-kaya.itch.io/tank-sava-22360859046)

---

##  Nasıl Oynanır? 

1.  **Başlangıç:** Oyun ana menü ile başlar. Buradan "Müzik" ve "Efekt" ses seviyelerini ayarlayabilir, **OYNA** butonu ile arenaya giriş yapabilirsiniz.
2.  **Savaş:** Arenada rakibinizin canını sıfıra indirmek için top atışlarınızı ve mayınlarınızı stratejik kullanmalısınız.
3.  **Taktik:**
    * Rakip sürekli hareket halindedir, onu durdurmak için **EMP (E)** yeteneğinizi kullanın.
    * Rakip sizi takip ederken arkasına geçip **Mayın (X)** bırakarak tuzağa düşürün.
    * Duvarları siper olarak kullanın.
4.  **Sonuç:** Rakip tankın can değeri tükendiğinde patlar ve oyun sona erer.

---

##  Kontrol Şeması

| Tuş | Aksiyon | Açıklama |
| **W, A, S, D** | Hareket | Tankın ileri-geri gitmesi ve sağa-sola dönmesi. |
| **SPACE (Boşluk)**| Ateş Etme | Namludan rakibe doğru mermi fırlatır. |
| **X** | Mayın Bırakma | Tankın arkasına patlayıcı bir mayın bırakır (Tuzak). |
| **E** | EMP Dalgası | Etki alanındaki rakibi 3 saniyeliğine kilitler ve dondurur. |

---

## Teknik Detaylar
Bu proje, Unity Oyun Motoru kullanılarak geliştirilmiş, 3. şahıs kamera açısına sahip bir arena savaşı oyunudur. Projenin temel amacı, belirlenen kurallar çerçevesinde oyuncu ve rakip etkileşimlerini fizik motoru ve C# scriptleri aracılığıyla sağlamaktır.

Projeden beklenen "Yapay Zeka kullanmadan rakip tasarımı" kuralına sadık kalınmış; rakip davranışları zamanlayıcılar (Timers) ve rastgele vektörler (Random Vectors) ile kurgulanmıştır.

---

##  Oyun Mekanikleri (Aksiyonlar)

Proje, puanlama kriterlerine uygun olarak aşağıdaki 4 temel aksiyon üzerine kurulmuştur:

### 1. Oyuncu Aksiyonları
1.  **Temel Hareket:** `Rigidbody` fiziği kullanılarak tank kontrolü sağlanmıştır.
2.  **Mermi Sistemi:** Fizik tabanlı mermiler, `Trigger` sistemi ile rakibe temas ettiğinde hasar verir.
3.  **Tuzak Mekaniği:** Oyuncu arkasında statik bir mayın bırakır. Rakip buna çarparsa yüksek hasar alır.
4.  **Durum Etkisi (EMP):** `Physics.OverlapSphere` ile alan taranır ve rakip tankın hareket scripti geçici bir `Coroutine` ile durdurulur.

### 2. Rakip Karakter Davranışları
Rakip tank, karmaşık bir yapay zeka yerine prosedürel davranışlar sergiler:
* **Rastgele Gezinme:** Belirli aralıklarla rastgele yön seçer.
* **Otomatik Ateş:** Düzenli aralıklarla (Timer) ateş eder.
* **Defansif Mayın:** Rastgele zamanlarda mayın bırakır.
* **Fiziksel Saldırı:** Oyuncuya çarparsa (Collision) hasar verir.

### 3. Diğer Sistemler
* **Ses Sistemi:** Ana menüdeki sliderlar, Unity Audio Mixer parametrelerini (Logaritmik dB) kontrol eder.
* **Sınır Koruma:** Tankların arena dışına çıkması `Mathf.Clamp` komutu ile matematiksel olarak engellenmiştir.

---

## Dosya Yapısı

* `PlayerController.cs`: Oyuncu kontrolleri.
* `EnemyController.cs`: Rakip davranışları.
* `Health.cs`: Can ve hasar sistemi.
* `TankStatus.cs`: Sersemletme (Stun) efektleri.
* `MainMenuController.cs`: UI ve sahne yönetimi.

---
