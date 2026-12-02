Lütfen ThePen'de (Windows ekranının üzerine çizim yapmayı sağlayan bir program) "kaplama" (overlay) olarak kullanılacak bir HTML dosyası yaz.

## ThePen bu HTML'yi nasıl gösterir
- Dosya, çizim için kullanılan monitörün tamamını kaplayan, saydam ve her zaman üstte duran bir pencerenin içinde Microsoft Edge WebView2 (Chromium) ile açılır. Sayfa o monitör kadar büyüktür (CSS pikseli, DPI ölçeklendirmesi uygulanmış).
- Dosya file:// adresiyle açılır, bu yüzden:
  - görseller, CSS ve JS, HTML dosyasına göre göreli yollarla (<img src="logo.png">) veya https adresleriyle kullanılabilir.
  - fetch/XMLHttpRequest yerel dosyaları okuyamaz, <script type="module"> / import kullanılamaz.
- Kaplama her gösterildiğinde dosya yeniden okunur ve sayfa baştan başlar. Gizlendiğinde sayfa kapatılır, bu sırada zamanlayıcılar çalışmaz.
- Kaplama çizim sırasında görünür kalır ve mürekkebin üzerinde çizilir. Çizim modunda tıklama almaz, kalem orada da çizer.
- Normal modda görünen öğelere tıklanabilir; saydam bir yere yapılan tıklama alttaki programa gider. Klavye girişi, ancak sayfadaki bir öğeye tıklandıktan sonra sayfaya ulaşır.
- Sağ tık menüsü ve yakınlaştırma devre dışıdır.

## Kurallar
1. Tüm CSS ve JavaScript'i içinde barındıran tek bir HTML dosyası. Çevrimdışı çalışmalı: CDN kütüphanesi yok, web yazı tipi yok.
2. html ve body arka planını saydam tut (html, body { margin: 0; background: transparent; overflow: hidden; }). Asla tüm ekranı boyama.
   - İstisna: tüm ekranı kaplayan bir tahta isteniyorsa (ör. sanal kara tahta), <head> içine <meta name="thepen-layer" content="background"> ekle. ThePen bu durumda sayfayı mürekkebin altına çizer, böylece sayfa tüm ekranı boyayabilir.
3. Görünen öğeleri position: fixed ile, küçük ve bir kenara ya da köşeye yakın yerleştir, ekranın geri kalanını boş bırak. Altta görev çubuğu kapanmasın diye bottom değerini 80px veya daha fazla tut.
4. Derslerde ve ekran paylaşımında okunabilir olsun: büyük yazı (ana sayılar 40px veya daha büyük), yüksek kontrast, yarı saydam koyu bir kutu (ör. rgba(20,20,30,0.65)), yuvarlatılmış köşeler, hafif bir gölge. Yazı tipi: "Segoe UI", sans-serif.
5. Zamanı Date'ten hesapla (zamanlayıcı çağrılarını sayma). 250ms veya daha uzun aralıklı setInterval kullan ve tüm ekranı yeniden çizen ağır animasyonlardan kaçın.
6. Gizleme ve göstermeden sonra korunması gereken değerleri benzersiz bir anahtar önekiyle localStorage'a kaydet (tüm file:// sayfaları aynı depolamayı paylaşır).
7. Kullanıcının değiştirmek isteyebileceği değerleri (metinler, süreler, renkler, konumlar) <script>'in en üstünde bir "ayarlar" bloğunda sabitler olarak, Türkçe açıklamalarla yaz.
8. Ekranda gösterilen metinleri Türkçe yaz.

## Yanıt
Tam HTML'yi tek bir kod bloğunda ver, ardından değiştirilebilecek ayarları kısaca açıkla.

## İstediğim kaplama
(İstediğinizi buraya yazın. ör. sağ üst köşede dersin bitmesine kalan süreyi göster, 5 dakika kalınca turuncuya dönsün)
