using System;

Console.WriteLine("Bir sayi giriniz: ");
int number;
if (int.TryParse(Console.ReadLine(), out number)) // Kullanıcıdan alınan değeri kontrol et
{
    if (number > 0)
    {
        Console.WriteLine("Girdiginiz sayi pozitif");
    }
    else if (number < 0)
    {
        Console.WriteLine("Girdiginiz sayi negatif");
    }
    else
    {
        Console.WriteLine("Girdiginiz sayi sifir");
    }
}
else
{
    Console.WriteLine("Geçersiz bir sayi girdiniz.");
}

Console.WriteLine("Sinav notunuzu giriniz: ");
byte score;
if (byte.TryParse(Console.ReadLine(), out score)) // Notun geçerli olup olmadığını kontrol et
{
    if (score > 50)
    {
        Console.WriteLine("Basarili Oldunuz.");
    }
    else
    {
        Console.WriteLine("Basarisiz Oldunuz.");
    }
}
else
{
    Console.WriteLine("Geçersiz bir not girdiniz.");
}