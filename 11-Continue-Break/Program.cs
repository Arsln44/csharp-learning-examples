while (true)
{

    Console.WriteLine("1-10 arasi bir sayi giriniz: ");
    int number = Convert.ToInt32(Console.ReadLine());

    if (number == 0)
    {
        Console.WriteLine("0 gecersiz bir giris");
        continue;
    }

    if (number == 5)
    {
        Console.WriteLine("Hedef sayiyi buldunuz!");
        break;
    }

    Console.WriteLine("Tekrar deneyiniz..");
}