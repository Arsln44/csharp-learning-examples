LinkedList<string> sehirler = new LinkedList<string>();

sehirler.AddLast("İstanbul");
sehirler.AddLast("Ankara");
sehirler.AddFirst("İzmir");

foreach (var sehir in sehirler)
{
    Console.WriteLine(sehir);
}