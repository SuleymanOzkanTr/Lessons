using Lesson.Entities;
using Lesson.Helpers;


namespace Lesson;

public class Program
{

    public static void Main(string[] args)
    {
        #region Title

        string _teacherName = "Egitim alani";
        TitleHelper.PrintTitle(_teacherName);
        //Yukaridaki kodu degistirmeyiniz. Kendi kodunuzu lutfen asayiya giriniz.

        #endregion

        //Problem: Bir anne ile çocuğu markete gidiyor. Marketçi çocuğa 5 tane ürün sunuyor. Annesi çocuktan 3 tanesinden 1 er adet alabileceğini söylüyor.
        //. Seçilen ürünlerin toplam fiyatını ekrana yazdırınız.

        //Pseodo Code - Yalanci Kod
        //1- Ürünlerin fiyat ve isimlerini tanimla ***** !!!!
        //2- Ürünlerin isimlerini ve fiyatlarini ekrana yazdir *****!!!
        //3- Kullanıcıdan 3 adet ürün ismi al ***** !!!
        //4- Ürün isimlerine gore fiyatlari topla *****!!!
        //5- Toplam fiyati ekrana yazdir *****!!

        //string elma, armut, muz, çilek, karpuz;

        #region Eski kod
        /*string appple = "Elma";
        string pear = "Armut";
        string banana = "Muz";
        string strawberry = "Çilek";
        string watermelon = "Karpuz";

        double applePrice = 15.99;
        double pearPrice = 25.99;
        double bananaPrice = 35.99;
        double strawberryPrice = 45.99;
        double watermelonPrice = 55;

        double totalPrice = 0;

        Console.WriteLine("Marketimize Hoş Geldiniz");
        Console.WriteLine("Marketimizde Aşağıdaki Ürünler Bulunmaktadır.");
        Console.WriteLine($"{appple} : {applePrice} TL");
        Console.WriteLine($"{pear} : {pearPrice} TL");
        Console.WriteLine($"{banana} : {bananaPrice} TL");
        Console.WriteLine($"{strawberry} : {strawberryPrice} TL");
        Console.WriteLine($"{watermelon} : {watermelonPrice} TL");

        Console.WriteLine("Lütfen 3 adet ürün ismi giriniz");

        Console.Write("1. Ürün ismi: ");
        string firstProduct = Console.ReadLine().ToLower();

        Console.Write("2. Ürün ismi: ");
        string secondProduct = Console.ReadLine().ToLower();

        Console.Write("3. Ürün ismi: ");
        string thirtProduct = Console.ReadLine().ToLower();

        if (firstProduct == "elma")
        {
            totalPrice += applePrice;
        }
        else if (firstProduct == "armut")
        {
            totalPrice += pearPrice;
        }
        else if (firstProduct == "muz")
        {
            totalPrice += bananaPrice;
        }
        else if (firstProduct == "çilek")
        {
            totalPrice += strawberryPrice;
        }
        else if (firstProduct == "karpuz")
        {
            totalPrice += watermelonPrice;
        }

        if (secondProduct == "elma")
        {
            totalPrice += applePrice;
        }
        else if (secondProduct == "armut")
        {
            totalPrice += pearPrice;
        }
        else if (secondProduct == "muz")
        {
            totalPrice += bananaPrice;
        }
        else if (secondProduct == "çilek")
        {
            totalPrice += strawberryPrice;
        }
        else if (secondProduct == "karpuz")
        {
            totalPrice += watermelonPrice;
        }

        if (thirtProduct == "elma")
        {
            totalPrice += applePrice;
        }
        else if (thirtProduct == "armut")
        {
            totalPrice += pearPrice;
        }
        else if (thirtProduct == "muz")
        {
            totalPrice += bananaPrice;
        }
        else if (thirtProduct == "çilek")
        {
            totalPrice += strawberryPrice;
        }
        else if (thirtProduct == "karpuz")
        {
            totalPrice += watermelonPrice;
        }

        Console.Write("Ödeme için ne kadar verdiğinizi giriniz: ");

        double payment = Convert.ToDouble(Console.ReadLine());

        if (payment > totalPrice)
        {
            Console.WriteLine($"Para Üstü: {totalPrice - payment} TL");
        }
        else
        {
            Console.WriteLine("Yetersiz bakiye");
        }


        Console.ReadKey();*/

        #endregion

        Fruit customerFruit = new Fruit(); // Program.cs icinde Fruit classindan bir ornek olusturduk.

        customerFruit.Name = "Elma";

        customerFruit.Price = 15.99;




    }
}
