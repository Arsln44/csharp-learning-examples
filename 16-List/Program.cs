List<string> meyveler = new List<string>();
meyveler.Add("Elma");
meyveler.Add("Muz");
meyveler.Add("Kivi");
meyveler.Add("Karpuz");
meyveler.Add("Çilek");

foreach(var meyve in meyveler)
{
    Console.Write(meyve+" ");
}

meyveler.Remove("Muz");
meyveler.Remove("Elma");

Console.WriteLine("\n");

foreach(var meyve in meyveler)
{
    Console.Write(meyve+" ");
}