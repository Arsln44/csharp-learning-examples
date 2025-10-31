Dictionary<int,string> ogrenciler = new Dictionary<int, string>();

ogrenciler.Add(1,"Burak");
ogrenciler.Add(2,"Alp");
ogrenciler.Add(3,"Arslan");

foreach (var ogrenci in ogrenciler)
{
    Console.Write(ogrenci+" ");
}