Queue<string> kuyruk = new Queue<string>();

kuyruk.Enqueue("Burak");
kuyruk.Enqueue("Yunus");
kuyruk.Enqueue("Furkan");
kuyruk.Enqueue("Erdem");
kuyruk.Enqueue("Ahmet");
kuyruk.Enqueue("Yakup");
kuyruk.Enqueue("Kadir");
kuyruk.Enqueue("İsmail");

foreach (var kisi in kuyruk)
{
    Console.Write(kisi+"→");
}

Console.WriteLine();
Console.WriteLine("Kuyrugun basindaki kisi: "+kuyruk.Peek());

Console.WriteLine(kuyruk.Peek()+" isini halletti ve kuruktan cikti");
kuyruk.Dequeue();

Console.WriteLine("Yeni kuyruk");


foreach (var kisi in kuyruk)
{
    Console.Write(kisi+"→");
}