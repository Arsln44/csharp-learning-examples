Console.WriteLine("Bir sayi giriniz.");
int number = Convert.ToInt32(Console.ReadLine());
int value = 1;

while (value <= number)
{
    Console.Write(value+"→");
    value++;
}