string[,] urunler = {
    {"Muz","5TL"},
    {"Elma","10TL"},
    {"Portakal","15TL"}
};

Console.WriteLine("Market Ürünleri:");
for (int i = 0; i<urunler.GetLength(0); i++)
{
    Console.WriteLine(urunler[i, 0] + " - " + urunler[i, 1]);
}