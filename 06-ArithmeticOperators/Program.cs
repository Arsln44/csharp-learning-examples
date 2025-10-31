Console.WriteLine("Birinci sayıyı giriniz: ");
        double number1 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("İkinci sayıyı giriniz: ");
        double number2 = Convert.ToDouble(Console.ReadLine());

        // Aritmetik işlemleri yapalım ve sonuçları ekrana yazdıralım

        // Toplama
        double sum = number1 + number2;
        Console.WriteLine($"Toplama: {number1} + {number2} = {sum}");

        // Çıkarma
        double difference = number1 - number2;
        Console.WriteLine($"Çıkarma: {number1} - {number2} = {difference}");

        // Çarpma
        double product = number1 * number2;
        Console.WriteLine($"Çarpma: {number1} * {number2} = {product}");

        // Bölme
        if (number2 != 0)
        {
            double quotient = number1 / number2;
            Console.WriteLine($"Bölme: {number1} / {number2} = {quotient}");
        }
        else
        {
            Console.WriteLine("Bölme hatası! İkinci sayı sıfır olamaz.");
        }

        // Modül (Kalan)
        if (number2 != 0)
        {
            double remainder = number1 % number2;
            Console.WriteLine($"Modül: {number1} % {number2} = {remainder}");
        }
        else
        {
            Console.WriteLine("Modül hatası! İkinci sayı sıfır olamaz.");
        }