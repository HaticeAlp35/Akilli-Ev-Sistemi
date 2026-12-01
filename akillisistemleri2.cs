using System;
using System.Collections.Generic;

namespace EvCihazYonetimi
{
    // ayarlanabilen cihazlar için interface açtık
    interface IAyarlanabilir
    {
        void Ayarla(int deger);
    }

    // ana cihaz sınıfımız, artık soyut (abstract) yaptık
    abstract class Cihaz
    {
        // ortak özellikler
        public int Kimlik { get; set; }
        public string Ad { get; set; }
        public bool AcikMi { get; set; }

        // ilk oluştuğunda kapalı başlasın
        public Cihaz(int kimlik, string ad)
        {
            Kimlik = kimlik;
            Ad = ad;
            AcikMi = false;
        }

        // cihazı açma
        public void Ac()
        {
            if (AcikMi)
            {
                Console.WriteLine("Bu cihaz zaten açık durumda.");
            }
            else
            {
                AcikMi = true;
                Console.WriteLine(Ad + " açıldı.");
            }
        }

        // cihazı kapatma
        public void Kapat()
        {
            if (!AcikMi)
            {
                Console.WriteLine("Bu cihaz zaten kapalı durumda.");
            }
            else
            {
                AcikMi = false;
                Console.WriteLine(Ad + " kapatıldı.");
            }
        }

        // her cihaz kendi bilgisini yazdırsın diye abstract yaptık
        public abstract void BilgileriGoster();
    }

    // lamba sınıfı hem cihazdan türüyor hem ayarlanabiliyor
    class Lamba : Cihaz, IAyarlanabilir
    {
        private int parlaklik;
        public int Parlaklik
        {
            get { return parlaklik; }
            set
            {
                // sadece 1-100 arası kabul edilsin
                if (value >= 1 && value <= 100)
                {
                    parlaklik = value;
                    Console.WriteLine($"{Ad} parlaklığı %{parlaklik} olarak ayarlandı.");
                }
                else
                {
                    Console.WriteLine("Hata: Parlaklık 1 ile 100 arasında olmalıdır! Mevcut değer korundu.");
                }
            }
        }

        public Lamba(int kimlik, string ad) : base(kimlik, ad)
        {
            parlaklik = 50; // başlangıçta %50 olsun
        }

        public void Ayarla(int deger)
        {
            Parlaklik = deger;
        }

        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"ID: {Kimlik} | Ad: {Ad} | Tür: Lamba | Durum: {durum} | Parlaklık: %{Parlaklik}");
        }
    }

    // klima sınıfı
    class Klima : Cihaz, IAyarlanabilir
    {
        private int hedefSicaklik;
        public int HedefSicaklik
        {
            get { return hedefSicaklik; }
            set
            {
                // sıcaklık 16-30 arası olmalı
                if (value >= 16 && value <= 30)
                {
                    hedefSicaklik = value;
                    Console.WriteLine($"{Ad} hedef sıcaklığı {hedefSicaklik} °C olarak ayarlandı.");
                }
                else
                {
                    Console.WriteLine("Hata: Sıcaklık 16 ile 30 °C arasında olmalıdır! Mevcut değer korundu.");
                }
            }
        }

        public Klima(int kimlik, string ad) : base(kimlik, ad)
        {
            hedefSicaklik = 24; // başlangıçta 24 derece
        }

        public void Ayarla(int deger)
        {
            HedefSicaklik = deger;
        }

        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"ID: {Kimlik} | Ad: {Ad} | Tür: Klima | Durum: {durum} | Hedef Sıcaklık: {hedefSicaklik} °C");
        }
    }

    // güvenlik sistemi ayarlanmadığı için interface bağlamadık
    class GuvenlikSistemi : Cihaz
    {
        public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad)
        {
        }

        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"ID: {Kimlik} | Ad: {Ad} | Tür: Güvenlik Sistemi | Durum: {durum}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // cihazları bu listede tutucaz
            List<Cihaz> cihazlar = new List<Cihaz>();

            // test etmek için başlangıçta birkaç örnek ekledim
            cihazlar.Add(new Lamba(1, "Salon Lambası"));
            cihazlar.Add(new Klima(2, "Oturma Odası Kliması"));
            cihazlar.Add(new GuvenlikSistemi(3, "Dış Kapı Kamerası"));

            // çıkış diyene kadar menü dönsün
            while (true)
            {
                Console.WriteLine("\n--- AKILLI EV CİHAZ YÖNETİMİ ---");
                Console.WriteLine("1 - Cihazları Listele");
                Console.WriteLine("2 - Yeni Cihaz Ekle");
                Console.WriteLine("3 - Cihaz Aç");
                Console.WriteLine("4 - Cihaz Kapat");
                Console.WriteLine("5 - Cihaz Ayarla");
                Console.WriteLine("0 - Çıkış");
                Console.Write("Seçiminiz: ");
                string secim = Console.ReadLine();

                Console.WriteLine();

                if (secim == "1")
                {
                    Console.WriteLine("--- Kayıtlı Cihazlar ---");
                    foreach (var c in cihazlar)
                    {
                        c.BilgileriGoster();
                    }
                }
                else if (secim == "2")
                {
                    Console.Write("Cihaz Kimliği (Sayı): ");
                    int yeniId = int.Parse(Console.ReadLine());

                    // aynı id var mı kontrolü
                    bool idVarMi = false;
                    foreach (var c in cihazlar)
                    {
                        if (c.Kimlik == yeniId)
                        {
                            idVarMi = true;
                            break;
                        }
                    }

                    if (idVarMi)
                    {
                        Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz zaten var! Eklenemedi.");
                    }
                    else
                    {
                        Console.Write("Cihaz Adı: ");
                        string yeniAd = Console.ReadLine();

                        Console.WriteLine("Cihaz Türü Seçin (0: Lamba, 1: Klima, 2: GuvenlikSistemi): ");
                        int turSecim = int.Parse(Console.ReadLine());

                        // seçilen türe göre nesne oluşturuyoruz
                        Cihaz yeniCihaz = null;
                        if (turSecim == 0)
                        {
                            yeniCihaz = new Lamba(yeniId, yeniAd);
                        }
                        else if (turSecim == 1)
                        {
                            yeniCihaz = new Klima(yeniId, yeniAd);
                        }
                        else if (turSecim == 2)
                        {
                            yeniCihaz = new GuvenlikSistemi(yeniId, yeniAd);
                        }
                        else
                        {
                            Console.WriteLine("Hata: Geçersiz cihaz türü seçtiniz!");
                        }

                        if (yeniCihaz != null)
                        {
                            cihazlar.Add(yeniCihaz);
                            Console.WriteLine("Yeni cihaz başarıyla eklendi.");
                        }
                    }
                }
                else if (secim == "3")
                {
                    Console.Write("Açmak istediğiniz cihazın kimliği: ");
                    int acilacakId = int.Parse(Console.ReadLine());

                    // listede cihazı arıyoruz
                    Cihaz bulunan = null;
                    foreach (var c in cihazlar)
                    {
                        if (c.Kimlik == acilacakId)
                        {
                            bulunan = c;
                            break;
                        }
                    }

                    if (bulunan == null)
                    {
                        Console.WriteLine("Hata: Böyle bir kimliğe sahip cihaz bulunamadı!");
                    }
                    else
                    {
                        bulunan.Ac();
                    }
                }
                else if (secim == "4")
                {
                    Console.Write("Kapatmak istediğiniz cihazın kimliği: ");
                    int kapatilacakId = int.Parse(Console.ReadLine());

                    Cihaz bulunan = null;
                    foreach (var c in cihazlar)
                    {
                        if (c.Kimlik == kapatilacakId)
                        {
                            bulunan = c;
                            break;
                        }
                    }

                    if (bulunan == null)
                    {
                        Console.WriteLine("Hata: Böyle bir kimliğe sahip cihaz bulunamadı!");
                    }
                    else
                    {
                        bulunan.Kapat();
                    }
                }
                else if (secim == "5")
                {
                    Console.Write("Ayarlamak istediğiniz cihazın kimliği: ");
                    int ayarlanacakId = int.Parse(Console.ReadLine());

                    // cihazı bulalım
                    Cihaz bulunan = null;
                    foreach (var c in cihazlar)
                    {
                        if (c.Kimlik == ayarlanacakId)
                        {
                            bulunan = c;
                            break;
                        }
                    }

                    if (bulunan == null)
                    {
                        Console.WriteLine("Hata: Böyle bir kimliğe sahip cihaz bulunamadı!");
                    }
                    else if (bulunan is IAyarlanabilir)
                    {
                        // kapalıysa ayarlanmasın
                        if (!bulunan.AcikMi)
                        {
                            Console.WriteLine("Hata: Kapalı durumdaki bir cihaz ayarlanamaz! Önce cihazı açın.");
                        }
                        else
                        {
                            if (bulunan is Lamba)
                            {
                                Console.Write("Yeni parlaklık değeri (1-100): ");
                            }
                            else if (bulunan is Klima)
                            {
                                Console.Write("Yeni hedef sıcaklık değeri (16-30): ");
                            }

                            int yeniDeger = int.Parse(Console.ReadLine());
                            IAyarlanabilir ayarlanabilirCihaz = (IAyarlanabilir)bulunan;
                            ayarlanabilirCihaz.Ayarla(yeniDeger);
                        }
                    }
                    else
                    {
                        // güvenlik sistemi seçilirse burası çalışır
                        Console.WriteLine("Hata: Bu cihaz ayarlanabilir bir cihaz değildir!");
                    }
                }
                else if (secim == "0")
                {
                    Console.WriteLine("Programdan çıkılıyor...");
                    break;
                }
                else
                {
                    Console.WriteLine("Geçersiz seçim yaptınız, tekrar deneyin.");
                }
            }
        }
    }
}
