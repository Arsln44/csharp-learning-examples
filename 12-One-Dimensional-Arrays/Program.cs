int[] notlar = {85,55,60,30,90};

// Tum notlari ekrana yazdirma
Console.Write("Ogrenci Notlari: ");
foreach (int not in notlar)
{
    Console.Write(not+" ");
}

// Ortalama Hesaplama
int toplam = 0;
for (int i = 0; i < notlar.Length; i++)
{
    toplam += notlar[i];
}

double ortalama = (double)toplam / notlar.Length;
Console.WriteLine("\nSinif not ortalamasi: "+ortalama);