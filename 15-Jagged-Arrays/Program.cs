// Jagged array tanımlıyoruz: 3 sınıf, her sınıfın farklı öğrenci sayısı
int[][] ogrenciSayilari = new int[3][];

// Her sınıfın öğrenci sayısını belirliyoruz
ogrenciSayilari[0] = new int[] { 25, 30, 22 };  // Sınıf 1: 25, 30, 22 öğrenci
ogrenciSayilari[1] = new int[] { 20, 18 };      // Sınıf 2: 20, 18 öğrenci
ogrenciSayilari[2] = new int[] { 28, 25, 27, 23 }; // Sınıf 3: 28, 25, 27, 23 öğrenci

// Tüm sınıfların öğrenci sayılarını yazdırıyoruz
for (int i = 0; i < ogrenciSayilari.Length; i++)
{
    Console.WriteLine($"\n{i+1}. sinifin ogrenci sayilari:");
    foreach (var sayi in ogrenciSayilari[i])
    {
        Console.Write(sayi+" ");
    }
}
