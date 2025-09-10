namespace Lesson;

internal class TextBook
{



    #region ÖNCEKİ DERSLER//
    //////////////////////

    ////yazi veri tipi(variable type)  degisken adi(variable name)   degeri (value)
    //  string                          studentName =                "Merhaba +studentName";
    // int (integer)  tam sayi          number      =                      5;
    // double (ondalikli sayi)          numberTwo  =                     5.99;

    //1️⃣ Tam Sayılar(Integer Types)
    //Tip   Bit	Aralık	Açıklama
    //byte	8	0 … 255	Pozitif küçük sayılar
    //sbyte	8	-128 … 127	Pozitif/negatif küçük sayılar
    //short	16	-32,768 … 32,767	Orta boy tam sayılar
    //ushort	16	0 … 65,535	Pozitif orta boy tam sayılar
    //int	32	-2,147,483,648 … 2,147,483,647	Standart tam sayılar
    //uint	32	0 … 4,294,967,295	Pozitif standart tam sayılar
    //long	64	-9,223,372,036,854,775,808 … 9,223,372,036,854,775,807	Büyük tam sayılar
    //ulong	64	0 … 18,446,744,073,709,551,615	Pozitif büyük tam sayılar

    /*2️⃣ Ondalıklı Sayılar(Floating Point Types)
    Tip Bit	Aralık (yaklaşık)	Açıklama
    float	32	±1.5 × 10^-45 … ±3.4 × 10^38	Daha az hassas ondalık
    double	64	±5.0 × 10^-324 … ±1.7 × 10^308	Standart ondalıklı sayılar
    decimal	128	±1.0 × 10^-28 … ±7.9 × 10^28	Para ve hassas hesaplamalar için*/

    /*Temel Ölçü Birimleri
    Birim	Kaç Byte?	Açıklama
    1 Byte	1	En küçük veri birimi, genellikle 1 karakter tutar
    1 KB (Kilobyte)	1,024 Byte	Küçük dosyalar için
    1 MB (Megabyte)	1,024 KB = 1,048,576 Byte	Orta boyutlu dosyalar
    1 GB (Gigabyte)	1,024 MB = 1,073,741,824 Byte	Büyük dosyalar, hafıza ölçümü
    1 TB (Terabyte)	1,024 GB = 1,099,511,627,776 Byte	Çok büyük depolama*/


    //double numberThree = 5.99;//64

    //byte ageOneByte = 1;//8
    //sbyte ageOneSbyte = 127;//8-255
    //short age = 32767;//16
    //int ageOneInt = 2555;//32
    //long ageOne  = 9223372036854775807; //64

    //int deneme1 = 5; //hata verir
    //int deneme2 = 2;//hata verir

    //int number1 = 5;
    //int number2 = 10;

    //int sum = number1 + number2;

    //int number4 = 5;
    //double number5 = 2;//32

    //Console.Write(number4/ number5);
    //Console.ReadLine();
    //Console.WriteLine(sum);
    //Console.ReadKey();

    //string sayiOne = "5";
    //string sayiTwo = "10";

    ////birinci  Belinay= 0.5   Bahaddin=
    //Console.WriteLine(ageOne );

    //Console.WriteLine("************************");

    ////ikinci    Belinay=   Bahaddin=
    //Console.WriteLine(sayiOne +"* 2");








    //Yeni gorev: Ogrenci islerine gelen bir ogrenci artik memurlarin calismadigini goruyor.
    //Bir ekran ondan isim soy isim yas ve nereli oldugunu soruyor. 

    //Kullanicidan (ogrenciden) ismini soyismini yasini ve nereli oldugunu alip ,
    //ogrenci karti olarak ekrana yazdiran (alt alta bilgileri yazdiran) bir program yapiniz


    //string studentName;
    //string studentSurname;
    //string studentLocation;
    //string studentAge;

    //string questionOne = "Lutfen isminizi giriniz: ";


    //Console.Write(questionOne);
    //studentName = Console.ReadLine();
    //Console.Write("Lutfen soyisminizi giriniz: ");
    //studentSurname = Console.ReadLine();
    //Console.Write("Lutfen yasinizi giriniz: ");
    //studentAge = Console.ReadLine();
    //Console.Write("Lutfen nereli oldugunuzu giriniz: ");
    //studentLocation = Console.ReadLine();

    //Console.WriteLine("********************************");


    //Console.WriteLine("_____________________________");
    //Console.WriteLine("|Ogrenci Karti             |");
    //Console.WriteLine($"|Isim: {studentName}      |");
    //Console.WriteLine($"|Soyisim: {studentSurname}|");
    //Console.WriteLine($"|Yas: {studentAge}        |");
    //Console.WriteLine("|Nereli: {studentLocation}");
    //Console.WriteLine("_____________________________");

    //Console.WriteLine("Selamlar karicigim.\n " +
    //    "Artik aramizdaki kavgalari sonlandirmak adina senin icin bir program yaptim.\n" +
    //    "benden 4 tane sey istersen onlari otomatik siparis gecebileceksin.");

    //Console.WriteLine("Lutfen 4 istegini sirayla gir.");

    //Console. Write("1. istegin: ");
    //string firstDemand = Console.ReadLine();

    //Console. Write("2. istegin: ");
    //string secondDemand = Console.ReadLine();

    //Console. Write("3. istegin: ");
    //string thirdDemand = Console.ReadLine();
    //Console. Write("4. istegin: ");
    //string fourthDemand = Console.ReadLine();

    //Console.WriteLine("Tamam karicigim, istegini anladim.\n" +
    //    "Sana en kisa zamanda " + firstDemand + ", " + secondDemand + "," +
    //    " " + thirdDemand + " ve " + fourthDemand + " getirecegim.\n" +
    //    "Seni cok seviyorum.");

    //Console.ReadKey();

    //Console.Clear();

    //Console.WriteLine("   ***     ***   ");
    //Console.WriteLine(" ******* ******* ");
    //Console.WriteLine("*****************");
    //Console.WriteLine(" *****************");
    //Console.WriteLine("  *************** ");
    //Console.WriteLine("   *************  ");
    //Console.WriteLine("    ***********   ");
    //Console.WriteLine("     *********    ");
    //Console.WriteLine("      *******     ");
    //Console.WriteLine("       *****      ");
    //Console.WriteLine("        ***       ");
    //Console.WriteLine("         *        ");

    //string name = "Zikriye";
    //Console.WriteLine($"{name}");
    //Console.WriteLine("{name}selamlar");

    //Console.ReadKey();


    #endregion

    #region 02.09.2025 ÖDEVLER
       
    /*SORU 1
    Soru: “Sihirli Sayı Oyunu”
    Kullanıcıdan aklından bir sayı tutmasını isteyin.
    Kullanıcıya şu adımları sırayla yaptırın:
    Tuttuğun sayının iki katını al
    8 ekle
    2’ye böl
    Başta aklından tuttuğun sayıyı çıkar
    Kullanıcı sonucu ekrana yazacak.
    Program her zaman sonucu tahmin etmeli ve ekrana yazmalı.
    Görev:
    Console uygulaması yazın.
    Program, sonucu tahmin edip ekrana yazsın.
    İpucu: Matematiksel bir sihir var, sonucu her zaman program doğru tahmin edecek.*/

    /*
    int result;
    int addedNumber;
    const int fixedNumber = 2;

    Console.WriteLine("**************************");
    Console.WriteLine("*** SİHİRLİ SAYI OYUNU ***");
    Console.WriteLine("**************************\n\n\n");

    Console.WriteLine("Lütfen aklınızdan bir sayı tutunuz.\n\n>>>BU SAYIYI KİMSEYE SÖYLEMEYİNİZ!<<<\n\n");

    Console.Write("Devam için Enter'a basın!");
    Console.ReadKey();

    Console.WriteLine("Tuttuğunuz sayının 2 katını alarak ( 2 ile çarpın). \n\n>>>ÇIKAN SONUCU AKLINIZDA TUTUN.<<<\n\n");

    Console.Write("Devam için Enter'a basın!");
    Console.ReadKey();

    Console.Write("İlgili sayıya 1-100 arasında bir çift sayı EKLEYİN.\n\n>>>>SAYINIZI EKRANA GİRİNİZ<<<<\n\n");
    addedNumber = Convert.ToInt32(Console.ReadLine());
    //<-----------------------------


    Console.Write("\n\nDevam için Enter'a basın!");
    Console.ReadKey();

    Console.WriteLine($"Çıkan sonucu {fixedNumber}'ye bölün.\n\n");

    result = addedNumber / 2;

    Console.Write("Devam için Enter'a basın!");
    Console.ReadKey();

    Console.WriteLine("İlk tuttuğunuz sayıdan çıkartın.\n\n");

    Console.Write("Sonuç için Enter'a basın!");
    Console.ReadKey();

    Console.Clear();
    Console.WriteLine("*****************");
    Console.WriteLine($" *** CEVAP:{result} ***");
    Console.WriteLine("*****************\n\n");

    Console.WriteLine("DOĞRU MU? ^^\n");

    Console.ReadKey();
    Console.Clear();








    /*SORU 2: “Basit Yaş Tahmini”
    Kullanıcıdan doğum yılını girmesini isteyin.
    Kullanıcıdan geçerli yılı girmesini isteyin.
    Program, girilen iki sayıdan kullanıcının yaşını hesaplasın ve ekrana yazsın.
    Görev:
    Console uygulaması yazın.
    Kullanıcıdan alınan verilerle matematiksel işlemler kullanarak sonucu bulun.*/

    /*short birthDate;
    short currentYear;
    short age;

    Console.Write("Doğum Tarihinizi giriniz: ");

    birthDate = Convert.ToInt16(Console.ReadLine());

    Console.Write("\nGeçerli Yılı giriniz: ");

    currentYear = Convert.ToInt16(Console.ReadLine());

    age = (short)(currentYear - birthDate);

    Console.WriteLine($"\n\nYaşınız: {age}");

    Console.ReadKey();

    Console.Clear();

    /*SORU 3: “Ticaret Kar Hesaplayıcı”
    Kullanıcıdan başlangıç sermayesini girin (ör. örn. 1000 TL).
    Kullanıcıdan ticaretten elde edilecek yıllık kar oranını girin (örn. %20 → 20).
    Kullanıcıdan yatırım süresini yıl olarak girin.
    Program, basit kar hesabı ile toplam kazancı ve toplam parayı hesaplasın:
    Formüller:
    Kar = Sermaye × KarOranı/100 × Yıl
    ToplamPara = Sermaye + Kar
    Sonucu ekrana yazdırın:
    “Toplam kazanç: … TL”
    “Yatırımın sonunda toplam para: … TL”
    Görev:
    Console uygulaması yazın.
    Kullanıcının girdiği değerleri formüle koyarak sonucu hesaplayın.*/
    /*
    double initialCapital;
    double annualProfitRate;
    short investmentDuration;
    double profit;
    double totalMoney;

    Console.Write("Başlangıç sermayenizi giriniz (örn. 1000 TL): ");

    initialCapital = Convert.ToDouble(Console.ReadLine());

    Console.Write("\n\nTicaretten elde edilecek yıllık kar oranını giriniz (örn. %20 → 20): ");

    annualProfitRate = Convert.ToDouble(Console.ReadLine());

    Console.Write("\n\nYatırım süresini yıl olarak giriniz: ");

    investmentDuration = Convert.ToInt16(Console.ReadLine());


    profit = initialCapital * annualProfitRate / 100 * investmentDuration;
    totalMoney = initialCapital + profit;

    Console.WriteLine($"\n\nToplam kazanç: {profit} TL");
    Console.WriteLine($"\nYatırımın sonunda toplam para: {totalMoney} TL");

    Console.ReadKey();

    Console.Clear();
    */
    #endregion

    #region 02.09.2025 ders
    //degisken tipi-----degisken adi = deger;
    //bool isDeleted  = true;//1//false//0 ;

    //Console.WriteLine(Convert.ToInt32(isDeleted));

    //conditonal statements
    //if, else if, else


    //int age;
    //bool isAdult;

    //Console.WriteLine($"Yasinizi giriniz: ");
    //age = Convert.ToInt32(Console.ReadLine());


    //! = not  < = less than  > = greater than
    // < (kucuktur), >(buyuktur), <= (kucuk esittir), >=(buyuk essittir), ==, !=
    //&& = and  || = or

    //data types
    //using System.Transactions;

    //int age;
    //bool isAdult;
    ////string name;

    //Console.WriteLine($"Tc kimlik katinizi okutunuz");
    //age = Convert.ToInt32(Console.ReadLine());

    //if (age >= 18)
    //{
    //    isAdult = true;
    //    Console.WriteLine($"Reşitsiniz, islem yapabilirsiniz.");
    //}
    //else
    //{
    //    isAdult = false;
    //    Console.WriteLine($"Reşit değilsiniz, islem yapamazsiniz.");
    //}

    //if (isAdult==true)
    //{
    //    Console.WriteLine("Sigara SATIN ALABILIRSINIZ.");
    //}

    //Console.ReadKey();
    //// = Console.ReadLine();








    #endregion


    #region 05.09.2025 ÖDEVLER
    /*
    void MakeTitle(string title)
    {
        Console.WriteLine("******************");
        Console.WriteLine($"******{title}******");
        Console.WriteLine("******************\n");

        Console.WriteLine("Ödeve geçmek için 'Enter' a basınız!");

        Console.ReadKey();
        Console.Clear();
        string userFilePath = Directory.
        Console.WriteLine()
    }

    /*### Soru 1: Yaş Kontrolü (Zorluk Seviyesi: Kolay)

    Kullanıcının yaşını alan (int) ve 18 yaşından büyük olup olmadığını kontrol eden bir program yazınız. 
    18 yaşından büyükse "Ehliyet alabilirsiniz.", değilse "Ehliyet almak için yaşınız yeterli değil." mesajını veren programı yazınız.*/



    /*
    int userAge;
    string titleOne = "ÖDEV 1";





    MakeTitle(titleOne);

    Console.Write("\n\nLütfen yaşınızı giriniz: ");
    userAge = Convert.ToInt32(Console.ReadLine());

    if (userAge<18 && userAge >65)
    {
        Console.WriteLine("\n\nEhliyet almak için yaşınız yeterli değil.");
    }
    else
    {
        Console.WriteLine("\n\nEhliyet alabilirsiniz.");
    }

    Console.ReadKey();
    Console.Clear();

    /*### Soru 2: Sıcaklık Dönüşümü (Zorluk: Orta)

    Kullanıcıdan bir sıcaklık değeri (double) ve bu değerin Celsius mi Fahrenheit mı olduğunu belirten bir string alan, 
    ardından bu değeri diğer birime çeviren bir program yazınız. (Not: Dönüşüm için formülleri googleden öğreniniz. )*/
    /*
    string titleTwo = "ÖDEV 2";

    MakeTitle(titleTwo);

    double temperatureDegree;
    string temperatureUnit;
    double fahrenheit;
    double celsius;

    Console.WriteLine("Lütfen sıcaklık değerini giriniz: ");//32F = 0C  100C=212F
    temperatureDegree = Convert.ToDouble(Console.ReadLine());

    Console.WriteLine("Lütfen sıcaklık birimini giriniz (Celsius için C, Fahrenheit için F): ");
    temperatureUnit = Console.ReadLine().ToUpper();

    if (temperatureUnit == "C")
    {
        fahrenheit = (temperatureDegree * 9 / 5) + 32;
        Console.WriteLine($"\n\n{temperatureDegree}°C = {fahrenheit}°F");
    }
    else if (temperatureUnit == "F")
    {
        celsius = (temperatureDegree - 32) * 5 / 9;
        Console.WriteLine($"\n\n{temperatureDegree}°F = {celsius}°C");
    }
    else
    {
        Console.WriteLine("\n\nGeçersiz birim girdiniz. Lütfen 'C' veya 'F' giriniz.");
    }

    Console.ReadKey();
    Console.Clear();
    /*### Soru 3: Hesap Makinesi (Zor gibi☺)

    İki sayı (double) ve bir işlem operatörü (string 
    -+gibi) kullanıcıdan alan basit bir hesap makinesi programı yazınız. Program +, -, *, / işlemlerini desteklemelidir.
    /*
    string titleThree = "ÖDEV 3";

    MakeTitle(titleThree);

    double firstNumber;
    double secondNumber;
    string operation;
    double result;

    Console.Write("\n\nLütfen ilk sayıyı giriniz: ");

    firstNumber = Convert.ToDouble(Console.ReadLine());

    Console.Write("\n\nLütfen ikinci sayıyı giriniz: ");

    secondNumber = Convert.ToDouble(Console.ReadLine());

    Console.Write("\n\nLütfen yapmak istediğiniz işlemi giriniz (+, -, *, /): ");

    operation = Console.ReadLine();
    if (operation == "+")
    {
        result = firstNumber + secondNumber;
        Console.WriteLine($"\n\nSonuç: {firstNumber} + {secondNumber} = {result}");
    }
    else if (operation == "-")
    {
        result = firstNumber - secondNumber;
        Console.WriteLine($"\n\nSonuç: {firstNumber} - {secondNumber} = {result}");
    }
    else if (operation == "*")
    {
        result = firstNumber * secondNumber;
        Console.WriteLine($"\n\nSonuç: {firstNumber} * {secondNumber} = {result}");
    }
    else if (operation == "/")
    {
        if (firstNumber != 0)
        {
            result = firstNumber / secondNumber;
            Console.WriteLine($"\n\nSonuç: {firstNumber} / {secondNumber} = {result}");
        }
        else
        {
            Console.WriteLine("\n\nHata: Bir sayı sıfıra bölünemez.");
        }
    }
    else
    {
        Console.WriteLine("\n\nGeçersiz işlem operatörü girdiniz. Lütfen +, -, *, / operatörlerinden birini giriniz.");
    }
    Console.ReadKey();
    Console.Clear();
    */
    #endregion

    #region Ders konusu ve bonus odev


    //Console.WriteLine("Microsoft Windows [Version 10.0.26100.2605]\r\n" +
    //                  "(c) Microsoft Corporation. Tüm hakları saklıdır.");

    //string windowsUserPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

    //Console.WriteLine(windowsUserPath);

    //Console.ReadKey();

    /*Bonus Ödev: Kullanıcıdan 0-100 arası bir not alan ve bu nota karşılık gelen harf notunu ekrana yazdıran bir program yazınız. Harf notlarını şu şekilde belirleyin:
    90-100: A
    80-89: B
    70-79: C
    60-69: D
    0-59: F
    Ayrıca kullanıcı 0'dan küçük veya 100'den büyük bir değer girerse, "Geçersiz not" mesajı verilmelidir.*/
    /*
    int resultExam;

    Console.Write("Lütfen 0-100 arasında bir not giriniz: ");
    resultExam = Convert.ToInt32(Console.ReadLine());
    /*
    if (resultExam >= 90 && resultExam <= 100)
    {
        Console.WriteLine("\n\nHarf Notunuz: A");
    }
    else if (resultExam >= 80 && resultExam < 90)
    {
        Console.WriteLine("\n\nHarf Notunuz: B");
    }
    else if (resultExam >= 70 && resultExam < 80)
    {
        Console.WriteLine("\n\nHarf Notunuz: C");
    }
    else if (resultExam >= 60 && resultExam < 70)
    {
        Console.WriteLine("\n\nHarf Notunuz: D");
    }
    else if (resultExam >= 0 && resultExam < 60)
    {
        Console.WriteLine("\n\nHarf Notunuz: F");
    }
    else
    {
        Console.WriteLine("\n\nGeçersiz not girdiniz. Lütfen 0-100 arasında bir değer giriniz.");
    }*/



    //Console.WriteLine(smallCase.ToUpper());

    //Console.ReadKey();


    // variable types
    //string studentName = "Belinay";
    //int studentAge = 25;
    //double studentHeight = 1.70;
    //bool isStudent = true;
    //char studentFirstLetter = 'B';


    /*




    <---Unutmayınız Önemli: Ödevlerin başına bu şekilde giriş gösteren kodu yazınız. 
    Console.ReadKey() ile enter e basılınca başlangıç kısmını silen 
    Console.Clear() çalışsın ve ödeve konu program görünsün*/




    /*method
     ikiye
    deger donduren methodlar*/
    //string smallCase = "selamlar nasilsin";
    //string bigcase;

    //int number = 1;
    //int number2 = 2;
    //int ReturnToNumber()
    //{
    //    number = number2;
    //    return number;
    //}

    //Console.WriteLine(number);
    //Console.WriteLine(ReturnToNumber());

    //deger dondurmeyen methodlar (void)


    /*    *********************
        ***** ÖDEV 1*****
        ********************

            Ödeve geçmek için 'Enter' a basınız! 
        ______
        */
//        Maker.TitleMaker("Odev 1");
//Maker.TitleMaker("Odev 2");
//Maker.TitleMaker("Odev 3");

//Console.ReadKey();

//public static class Maker
//        {
//            public static void TitleMaker(string miniTittle)
//            {
//                Console.WriteLine("*********************");
//                Console.WriteLine($"********{miniTittle}******");
//                Console.WriteLine("*********************\n\n");

//                Console.WriteLine("Devam icin entere basin");
//                Console.ReadKey();
//                Console.Clear();
//            }
//        }




    #endregion

}