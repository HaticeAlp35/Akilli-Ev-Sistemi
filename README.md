## Hafta 2 Güncellemeleri

* **Hafta 1'deki Cihaz sınıfı Hafta 2'de nasıl değişti?**
  Hafta 1'de tek başına nesne üretebildiğimiz normal bir sınıftı ve cihaz türünü `enum` ile tutuyorduk. Hafta 2'de ise bütün cihazların ortak özelliklerini (`Kimlik`, `Ad`, `AcikMi`) ve ortak metotlarını (`Ac`, `Kapat`) barındıran soyut (`abstract`) bir temel sınıfa dönüştürüldü. Artık doğrudan `Cihaz` sınıfından nesne üretilmiyor, alt sınıflara miras veriyor.

* **Neden Lamba, Klima ve GuvenlikSistemi ayrı sınıflara ayrıldı?**
  Her cihazın kendine özel özellikleri ve davranışları olduğu için (örneğin lambanın parlaklığı, klimanın hedef sıcaklığı var ama güvenlik sisteminde bunlar yok) tek bir sınıf içinde tutmak yerine kalıtım (inheritance) kullanarak kendi sınıflarına ayırdık. Böylece her cihaz kendi bilgilerini ve özelliklerini bağımsız yönetebiliyor.

* **IAyarlanabilir neden yalnızca lamba ve klimada kullanıldı?**
  Çünkü lamba (parlaklık) ve klima (sıcaklık) açıldıktan sonra değerleri değiştirilebilen cihazlardır. Güvenlik sistemi ise sadece açılıp kapatılabilen, ekstra bir ayarı olmayan bir cihaz olduğu için bu interface'i ona uygulamadık.
