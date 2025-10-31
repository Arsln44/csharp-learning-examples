int key = 25;
int number;  // number değişkenini burada tanımlıyoruz

do
{
    Console.WriteLine("0-100 arasi bir sayi giriniz: ");
    number = Convert.ToInt32(Console.ReadLine());
} while (number != key);  // Bu koşul döngüden çıkmayı kontrol eder
    Console.WriteLine("Tebrikler, doğru sayiyi buldunuz!");