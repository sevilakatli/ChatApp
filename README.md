# TCP/IP Sohbet Uygulaması (YMH219 - Nesne Yönelimli Programlama)

C# ve Windows Forms kullanılarak geliştirilmiş, TCP/IP soket programlama altyapısı ve çoklu iş parçacığı (multithreading) desteğiyle gerçek zamanlı mesajlaşma sağlayan istemci-sunucu sohbet uygulaması.

## Özellikler
- **İstemci-Sunucu Mimarisi:** `TcpListener` ve `TcpClient` sınıfları ile yerel ağ üzerinden çift yönlü veri iletişimi
- **Eşzamanlı Mesajlaşma:** Arka plan iş parçacıkları (Thread/Task) sayesinde arayüzü dondurmadan anlık mesaj alma ve gönderme
- **Bağlantı Yönetimi:** IP adresi ve port numarası üzerinden sunucu başlatma, bağlanma ve bağlantı durumu takibi

## Ekran Görüntüleri
![TCP/IP Sohbet Uygulaması - 1](chat1.png)
![TCP/IP Sohbet Uygulaması - 2](chat2.png)
