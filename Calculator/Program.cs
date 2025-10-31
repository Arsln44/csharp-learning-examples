Console.WriteLine("Hesap Makinesi");

Console.Write("1. Sayiyi giriniz: ");
int number1 = Convert.ToInt32(Console.ReadLine());

Console.Write("2. Sayiyi giriniz: ");
int number2 = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Yapmak istediğiniz işlemi seçin:");
Console.WriteLine("1. Toplama\n2. Çikarma\n3. Çarpma\n4. Bölme");
int choice = Convert.ToInt32(Console.ReadLine());

switch (choice)
{
    case 1:
        Console.WriteLine("Sonuç: " + (number1 + number2));
        break;
    case 2:
        Console.WriteLine("Sonuç: " + (number1 - number2));
        break;
    case 3:
        Console.WriteLine("Sonuç: " + (number1 * number2));
        break;
    case 4:
        if (number2 != 0)
        {
            Console.WriteLine("Sonuç: " + ((double)number1 / number2)); // Double'a çevirerek ondalıklı sonuç alıyoruz
        }
        else
        {
            Console.WriteLine("Hata: Bir sayi sifira bölünemez!");
        }
        break;
    default:
        Console.WriteLine("Geçersiz seçim yaptiniz.");
        break;
}
