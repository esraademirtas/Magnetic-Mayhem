# Magnetic Mayhem 🧲

**Magnetic Mayhem**, Unity 3D ve C# kullanılarak geliştirilmiş, manyetik çekim ve fizik tabanlı sıra tabanlı (turn-based) bir mobil strateji oyunudur. 

Oyuncuların, masadaki devasa taşların manyetik çekim alanlarını (radar) ve etki kuvvetlerini hesaplayarak hamle yapmalarını gerektiren dinamik ve rekabetçi bir yapıya sahiptir.

## 🚀 Proje Mimarisi ve Teknik Detaylar

Bu proje, sadece bir oyun olmanın ötesinde, temiz kod yazımı (Clean Code), yazılım mimarisi desenleri ve Unity fizik motorunun limitlerinin kullanıldığı bir mühendislik çalışmasıdır.

* **Özelleştirilmiş Fizik Motoru:** Rigidbody kısıtlamaları (constraints) ve alan tetikleyicileri (Triggers) manipüle edilerek, objeler arası anlık kuvvet aktarımı (`AddForce` / `AddTorque`) ve sönümleme (damping) mekanikleri kurgulanmıştır.
* **Singleton Tasarım Deseni:** Oyunun tüm yaşam döngüsü (Game Loop), sıra tabanlı akışı ve ceza/puan sistemleri merkezi bir `GameManager` üzerinden State Management (Durum Yönetimi) kurallarına uygun olarak yönetilmektedir.
* **Algoritmik Envanter Yönetimi:** Oyuncuların kenardaki taş dizilimleri için çok boyutlu (Grid/Matrix) matematiksel algoritmalar yazılmış, harcanan taşların yerine yenilerinin kaydırılması (shift) dinamik olarak sağlanmıştır.
* **Matematiksel Sınır Kontrolü:** Oyun zemininde görünmez eliptik sınırlar oluşturulmuş, trigonometrik hesaplamalar ile dışarı çıkmaya çalışan objeler alan içerisine hapsedilmiştir.
* **Responsive UI:** Canvas Scaler ve gelişmiş Anchor optimizasyonları sayesinde, oyun arayüzü tüm mobil cihaz çözünürlüklerinde yatay (Landscape) olarak kusursuz çalışmaktadır.

## 🛠️ Kullanılan Teknolojiler

* **Oyun Motoru:** Unity 3D
* **Programlama Dili:** C#
* **Versiyon Kontrol:** Git & GitHub

## 🕹️ Nasıl Oynanır?

1. Her iki oyuncunun da ekranın kenarlarında kendi taş envanteri (Grid dizilimi) bulunur.
2. Sırası gelen oyuncu, sahaya yeni bir taş yerleştirir.
3. Taşların devasa bir manyetik çekim alanı (radar) vardır. Eğer sahaya konan taş, diğer taşların menziline girerse fizik motoru tetiklenir ve taşlar şiddetle birbirine çarpar.
4. Çarpışan taşlar oyuncuya "Ceza Taşı" olarak geri döner ve envanteri uzar.
5. Elindeki tüm taşları sahaya ilk yerleştiren (envanterini sıfırlayan) oyuncu oyunu kazanır!
