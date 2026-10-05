
using System;
using System.Collections.Generic;





Uygulama program = new Uygulama();
program.Menu();


class Gorev
{
    public string GorevAdi { get; set; }
    public string Aciklama { get; set; }
    public string Oncelik { get; set; }
    public bool Tamamlandi { get; set; }
}


class Uygulama
{
    private static List<Gorev> gorevler = new List<Gorev>();


    public void Menu()
    {
        while (true)
        {
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.BackgroundColor = ConsoleColor.White;

            Console.WriteLine("****\\ KİŞİSEL GÖREV TAKİP UYGULAMASI //****");

            Console.ResetColor();
            Console.BackgroundColor = ConsoleColor.Yellow;
            Console.ForegroundColor = ConsoleColor.Black;

            Console.WriteLine("**------------------------------------------**");
            Console.WriteLine("1 -- Gorev Ekle");
            Console.WriteLine("2 -- Gorevleri Listele");
            Console.WriteLine("3 -- Gorev Ara");
            Console.WriteLine("4 -- Gorevi Tamamlandi Olarak Isaretle");
            Console.WriteLine("5 -- Gorev Sil");
            Console.WriteLine("6 -- Istatistikleri Goster");
            Console.WriteLine("0 -- Cikis");
            Console.WriteLine("**------------------------------------------**");

            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Write("Seciminizi yapiniz: ");
            Console.ResetColor();

            string secim = Console.ReadLine();//seçim alır sonra switch case metodunu çağırır ve onun ile seçim yapılmayı sağlar.


            switch (secim)
            {
                case "1":
                    Gorevekle(gorevler);
                    break;

                case "2":
                    GorevleriListele(gorevler);
                    break;

                case "3":
                    GorevAra(gorevler);//görev arama metodu çağırılır.
                    break;

                case "4":
                    Gorevitamamlandiolarakisaretle(gorevler);
                    break;

                case "5":
                    GorevSil(gorevler);
                    break;

                case "6":
                    İstatistikleriGoster(gorevler);
                    break;

                case "0":
                    cıkıs();
                    break;

                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Lütfen rakam kullanarak secim yapiniz!!");
                    Console.ResetColor();
                    break;
            }
        }
    }


   
    public void Gorevekle(List<Gorev> gorevler1)//Görev ekleme metodu..
    {
        Console.WriteLine("*****=YENI GOREV EKLE=*****");

        Console.Write("Gorev Adini Giriniz: ");
        string gorevAdi = Console.ReadLine();

        Console.Write("Gorev Aciklamasini Giriniz: ");
        string aciklama = Console.ReadLine();

        Console.Write("Gorev Onceligini Giriniz (Düşük, Orta, Yüksek): ");
        string oncelik = Console.ReadLine();

        oncelik = oncelik.ToUpper();

        if (oncelik != "DÜŞÜK" && oncelik != "ORTA" && oncelik != "YÜKSEK")//kullanıcıdan alınan öncelik değerini kontrol eder ve geçerli değilse hata mesajı verir.
        {
            Console.WriteLine("HATA! Lutfen Dusuk, Orta veya Yuksek giriniz.");
            Console.ReadLine();
            return;
        }
        Console.WriteLine("Devam etmek icin ENTER'a basiniz...");
        Console.ReadLine();
      



        Gorev yeniGorev = new Gorev
        {
            GorevAdi = gorevAdi,
            Aciklama = aciklama,
            Oncelik = oncelik,
            Tamamlandi = false
        };


        gorevler1.Add(yeniGorev);


        Console.ForegroundColor = ConsoleColor.DarkGreen;
        Console.WriteLine("Gorev basariyla eklendi!");
        Console.ResetColor();

        Console.WriteLine("Devam etmek icin ENTER'a basiniz...");
        Console.ReadLine();
    }


    
    static void GorevleriListele(List<Gorev> gorevler)//Yazılan görevleri listeleme metodu
    {
        if (gorevler.Count == 0)//görevleri sayar ve eğer görev yoksa kullanıcıya mesaj verir.
        {
            Console.WriteLine("Listelenecek bir gorev yok.");

            Console.WriteLine("Devam etmek icin ENTER'a basiniz...");
            Console.ReadLine();

            return;//görev yoksa metotdan çıkar.
        }


        Console.WriteLine("*****=GOREVLER LISTESI=*****");


        foreach (Gorev gorev in gorevler)
        {
            Console.WriteLine("------------------------------------");

            Console.WriteLine("Görevin Adı: " + gorev.GorevAdi);
            Console.WriteLine("Görevin Açıklaması: " + gorev.Aciklama);
            Console.WriteLine("Görevin Öncelik Düzeyi: " + gorev.Oncelik);

            if (gorev.Tamamlandi)
            {
                Console.WriteLine("Durum: Tamamlandi");
            }
            else
            {
                Console.WriteLine("Durum: Tamamlanmadi");
            }
        }


        
        Console.WriteLine("LİSTELEME BİTTİ");

        Console.WriteLine("Devam etmek icin ENTER'a basiniz...");
        Console.ReadLine();
    }


   
    private void GorevAra(List<Gorev> gorevler1)
    {
        Console.Write("Aramak Istediginiz Gorevin Adini Giriniz: ");

        string arananGorev = Console.ReadLine();

        bool bulundu = false;


        foreach (Gorev gorev in gorevler1)
        {
            if (gorev.GorevAdi.ToUpper().Contains(arananGorev.ToUpper()))
            {
                Console.ForegroundColor = ConsoleColor.Green;

                Console.WriteLine("\nAranan Gorev Bulundu!\n");

                Console.ResetColor();

                Console.WriteLine("Gorev Adi: " + gorev.GorevAdi);
                Console.WriteLine("Aciklama: " + gorev.Aciklama);
                Console.WriteLine("Oncelik: " + gorev.Oncelik);

                if (gorev.Tamamlandi)
                {
                    Console.WriteLine("Durum: Tamamlandi");
                }
                else
                {
                    Console.WriteLine("Durum: Tamamlanmadi");
                }

                bulundu = true;//görev bulunduysa bulundu değişkenini true yapar.
            }
        }


        if (!bulundu)//görev bulunamadıysa kullanıcıya mesaj verir.
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Aranan Gorev Bulunamadi!");
            Console.ResetColor();
        }


        Console.WriteLine("Devam etmek icin ENTER'a basiniz...");
        Console.ReadLine();
    }


   
    private void Gorevitamamlandiolarakisaretle(List<Gorev> gorevler1)
    {
        Console.Write("Tamamladığınız Istediginiz Gorevin Adini Giriniz: ");

        string arananGorevAdi = Console.ReadLine();

        bool bulundu = false;


        foreach (Gorev gorev in gorevler1)
        {
            if (gorev.GorevAdi == arananGorevAdi)//görev adı listede varsa tamamlandı olarak işaretler ve  mesaj verir.
            {
                gorev.Tamamlandi = true;

                bulundu = true;

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("GOREV TAMAMLANDI!");
                Console.ResetColor();

                break;
            }
        }


        if (!bulundu)//görev adı listede yoksa kullanıcıya mesaj verir.
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Bu isimde bir gorev bulunamadi!");
            Console.ResetColor();
        }


        Console.WriteLine("Devam etmek icin ENTER'a basiniz...");
        Console.ReadLine();
    }

  
private void GorevSil(List<Gorev> gorevler1)
    {
        Console.Write("Silmek Istediginiz Gorevin Adini Giriniz: ");

        string silinecekGorevAdi = Console.ReadLine();


        for (int i = 0; i < gorevler1.Count; i++)
        {
            if (silinecekGorevAdi == gorevler1[i].GorevAdi)
            {
                gorevler1.RemoveAt(i);

                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine("Gorev basariyla silindi!");
                Console.ResetColor();

                Console.WriteLine("Devam etmek icin ENTER'a basiniz...");
                Console.ReadLine();

                return;
            }
        }


        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Silinecek Gorev Bulunamadi!");
        Console.ResetColor();

        Console.WriteLine("Devam etmek icin ENTER'a basiniz...");
        Console.ReadLine();
    }



    
    

   
    private void İstatistikleriGoster(List<Gorev> gorevler1)
    {
        int toplam = gorevler1.Count;

        int tamamlanan = 0;

        int tamamlanmayan = 0;


       
        foreach (Gorev gorev in gorevler1)
        {
            if (gorev.Tamamlandi)
            {
                tamamlanan++;
            }
            else
            {
                tamamlanmayan++;
            }
        }


        
        double tamamlamaOrani = 0;//Ondalıklı sonuç geleceği için double kullandım..


        if (toplam > 0)
        {
            tamamlamaOrani =  (double)tamamlanan / toplam * 100;
        }


        Console.WriteLine("*****=ISTATISTIKLER=*****");

      

        Console.WriteLine(
            "Toplam Gorev Sayisi: " + toplam);

        Console.WriteLine(
            "Tamamlanan Gorev Sayisi: " + tamamlanan);

        Console.WriteLine(
            "Tamamlanmayan Gorev Sayisi: " + tamamlanmayan);

        Console.WriteLine(
            "Tamamlama Orani: %" +
            tamamlamaOrani.ToString("0.00"));

        Console.WriteLine("------------------------------------");


        Console.WriteLine("Devam etmek icin ENTER'a basiniz...");
        Console.ReadLine();
    }


    static void cıkıs()//çıkış metodu
    {
        Console.WriteLine("Çıkış işlemi yapılıyor......");

        Environment.Exit(0);
    }
}






        

    


