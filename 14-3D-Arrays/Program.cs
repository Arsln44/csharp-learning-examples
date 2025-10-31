int[,,] yolcuSayilari = new int[3,5,1];

yolcuSayilari[0, 0, 0] = 15;  // Otobüs 1, Sefer 1, 15 yolcu
yolcuSayilari[0, 1, 0] = 20;  // Otobüs 1, Sefer 2, 20 yolcu
yolcuSayilari[0, 2, 0] = 18;  // Otobüs 1, Sefer 3, 18 yolcu
yolcuSayilari[0, 3, 0] = 22;  // Otobüs 1, Sefer 4, 22 yolcu
yolcuSayilari[0, 4, 0] = 19;  // Otobüs 1, Sefer 5, 19 yolcu

yolcuSayilari[1, 0, 0] = 10;  // Otobüs 2, Sefer 1, 10 yolcu
yolcuSayilari[1, 1, 0] = 25;  // Otobüs 2, Sefer 2, 25 yolcu
yolcuSayilari[1, 2, 0] = 30;  // Otobüs 2, Sefer 3, 30 yolcu
yolcuSayilari[1, 3, 0] = 12;  // Otobüs 2, Sefer 4, 12 yolcu
yolcuSayilari[1, 4, 0] = 16;  // Otobüs 2, Sefer 5, 16 yolcu

yolcuSayilari[2, 0, 0] = 20;  // Otobüs 3, Sefer 1, 20 yolcu
yolcuSayilari[2, 1, 0] = 18;  // Otobüs 3, Sefer 2, 18 yolcu
yolcuSayilari[2, 2, 0] = 25;  // Otobüs 3, Sefer 3, 25 yolcu
yolcuSayilari[2, 3, 0] = 21;  // Otobüs 3, Sefer 4, 21 yolcu
yolcuSayilari[2, 4, 0] = 17;  // Otobüs 3, Sefer 5, 17 yolcu

// Veriyi yazdıralım:
for (int i = 0; i < 3; i++)  // Otobüsler
{
    Console.WriteLine($"Otobüs {i + 1}:");
    for (int j = 0; j < 5; j++)  // Seferler
    {
        Console.WriteLine($"  Sefer {j + 1}: {yolcuSayilari[i, j, 0]} yolcu");
    }
    Console.WriteLine();
}