HashSet<string> sehirler = new HashSet<string>();

sehirler.Add("İstanbul");
sehirler.Add("Malatya");
sehirler.Add("Trabzon");
sehirler.Add("Antalya");
sehirler.Add("İzmir");
sehirler.Add("Erzurum");

foreach (var sehir in sehirler)
{
    Console.WriteLine(sehir);
}

sehirler.Remove("Trabzon");
Console.WriteLine("\nDaha güzel bir liste ↓");

foreach (var sehir in sehirler)
{
    Console.WriteLine(sehir);
}