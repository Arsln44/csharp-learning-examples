Console.WriteLine("Bir sayi giriniz:");
int number = Convert.ToInt32(Console.ReadLine());

switch (number)
{
    case 1:
        Console.WriteLine("Sayi 1.");
        break;
    case 2:
        Console.WriteLine("Sayi 2.");
        break;
    case 3:
        Console.WriteLine("Sayi 3.");
        break;
    default:
        Console.WriteLine("Geçersiz sayi.");
        break;
}
