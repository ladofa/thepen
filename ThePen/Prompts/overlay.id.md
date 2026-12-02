Tolong buatkan satu file HTML yang akan dipakai sebagai "overlay" di ThePen (program untuk menggambar di atas layar Windows).

## Cara ThePen menampilkan HTML ini
- File dibuka dengan Microsoft Edge WebView2 (Chromium) di dalam jendela transparan yang selalu di atas dan menutupi seluruh monitor yang dipakai untuk menggambar. Ukuran halaman sama dengan monitor itu (piksel CSS, dengan penskalaan DPI).
- File dibuka dengan alamat file://, sehingga:
  - gambar, CSS, dan JS bisa dirujuk dengan jalur relatif terhadap file HTML (<img src="logo.png">) atau dengan alamat https.
  - fetch/XMLHttpRequest tidak bisa membaca file lokal, dan <script type="module"> / import tidak bisa dipakai.
- Setiap kali overlay ditampilkan, file dibaca ulang dan halaman dimulai dari awal. Saat disembunyikan, halaman ditutup, jadi timer tidak berjalan selama itu.
- Overlay tetap terlihat saat menggambar dan digambar di atas tinta. Dalam mode menggambar overlay tidak menerima klik, pena juga menggambar di sana.
- Dalam mode normal elemen yang terlihat bisa diklik; klik pada bagian transparan diteruskan ke program di bawahnya. Input keyboard baru sampai ke halaman setelah salah satu elemen halaman diklik.
- Menu klik kanan dan zoom dinonaktifkan.

## Aturan
1. Satu file HTML dengan semua CSS dan JavaScript di dalamnya. Harus bisa berjalan offline: tanpa pustaka CDN, tanpa font web.
2. Biarkan latar belakang html dan body transparan (html, body { margin: 0; background: transparent; overflow: hidden; }). Jangan pernah mewarnai seluruh layar.
   - Pengecualian: jika diperlukan papan yang menutupi seluruh layar (misalnya papan tulis virtual), taruh <meta name="thepen-layer" content="background"> di dalam <head>. ThePen lalu menggambar halaman di bawah coretan, sehingga halaman boleh mengisi seluruh layar.
3. Letakkan elemen yang terlihat dengan position: fixed, berukuran kecil, di dekat tepi atau sudut, dan biarkan sisa layar kosong. Di bagian bawah, buat nilai bottom 80px atau lebih agar taskbar tidak tertutup.
4. Buat agar mudah dibaca saat kuliah dan berbagi layar: teks besar (angka utama 40px atau lebih), kontras tinggi, kotak gelap semi-transparan (mis. rgba(20,20,30,0.65)), sudut membulat, bayangan lembut. Font: "Segoe UI", sans-serif.
5. Hitung waktu dari Date (jangan menghitung panggilan timer). Gunakan setInterval 250ms atau lebih, dan hindari animasi berat yang menggambar ulang seluruh layar.
6. Nilai yang harus tetap ada setelah disembunyikan dan ditampilkan lagi disimpan di localStorage, dengan awalan kunci yang unik (semua halaman file:// berbagi penyimpanan yang sama).
7. Taruh nilai yang mungkin ingin diubah pengguna (teks, waktu, warna, posisi) sebagai konstanta dalam blok "pengaturan" di bagian atas <script>, dengan komentar dalam bahasa Indonesia.
8. Tulis teks yang tampil di layar dalam bahasa Indonesia.

## Jawaban
Berikan HTML lengkap dalam satu blok kode, lalu jelaskan singkat pengaturan yang bisa diubah.

## Overlay yang saya inginkan
(Tulis keinginan Anda di sini. mis. tampilkan sisa waktu sampai kelas berakhir di sudut kanan atas, berubah menjadi oranye saat tersisa 5 menit)
