Console.WriteLine("Lütfen yaşınızı giriniz: ");
        int age;
        if (int.TryParse(Console.ReadLine(), out age))
        {
            // Kullanıcıdan sınav notunu alalım
            Console.WriteLine("Lütfen sınav notunuzu giriniz (0-100 arası): ");
            byte score;
            if (byte.TryParse(Console.ReadLine(), out score))
            {
                // Kullanıcıdan erişim iznini alalım
                Console.WriteLine("Erişim izniniz var mı? (true/false): ");
                bool hasPermission;
                if (bool.TryParse(Console.ReadLine(), out hasPermission))
                {
                    // Mantık operatörlerini kullanarak farklı koşulları kontrol edelim
                    // AND (&&), OR (||), NOT (!) operatörlerini içeren örnekler:

                    // 1. && (Ve) - Yaş 18'den büyük ve sınav notu 50'den yüksekse başarılı sayılır.
                    if (age >= 18 && score > 50)
                    {
                        Console.WriteLine("Yaşınız ve notunuz yeterli. Başarılı oldunuz!");
                    }
                    else
                    {
                        Console.WriteLine("Yaşınız veya notunuz yeterli değil.");
                    }

                    // 2. || (Veya) - Yaş 18'den büyükse veya erişim izniniz varsa erişim izni verilir.
                    if (age >= 18 || hasPermission)
                    {
                        Console.WriteLine("Erişim izniniz var.");
                    }
                    else
                    {
                        Console.WriteLine("Erişim izniniz yok.");
                    }

                    // 3. ! (Değil) - Erişim izniniz yoksa uyarı verilir.
                    if (!hasPermission)
                    {
                        Console.WriteLine("Erişim izniniz olmadığı için sisteme giriş yapamazsınız.");
                    }
                    else
                    {
                        Console.WriteLine("Sisteme giriş yapabilirsiniz.");
                    }

                    // 4. && (Ve) + ! (Değil) - Yaş 18'den küçükse ve erişim izni yoksa, sınav sonucu başarısız kabul edilir.
                    if (age < 18 && !hasPermission)
                    {
                        Console.WriteLine("Yaşınız küçük ve erişim izniniz yok, sınav sonucunuz başarısız.");
                    }

                    // 5. || (Veya) + ! (Değil) - Yaşınız 18'den küçükse ve sınav notunuz 50'den düşükse başarısız sayılır.
                    if (age < 18 || score < 50)
                    {
                        Console.WriteLine("Yaşınız veya notunuz düşük, başarısız oldunuz.");
                    }

                    // 6. Karmaşık bir örnek: Yaş 18'den büyükse ve sınav notu 60'ın üzerindeyse başarılı sayılır, ancak erişim izni yoksa,
                    // kullanıcıya giriş yapılamaz mesajı gösterilir.
                    if (age > 18 && score > 60 && !hasPermission)
                    {
                        Console.WriteLine("Başarılı oldunuz, ancak erişim izniniz yok.");
                    }
                    else if (age > 18 && score > 60 && hasPermission)
                    {
                        Console.WriteLine("Başarılı oldunuz ve sisteme giriş yapabilirsiniz.");
                    }
                    else
                    {
                        Console.WriteLine("Başarısız oldunuz.");
                    }
                }
                else
                {
                    Console.WriteLine("Geçersiz erişim izni girdiniz.");
                }
            }
            else
            {
                Console.WriteLine("Geçersiz sınav notu girdiniz.");
            }
        }
        else
        {
            Console.WriteLine("Geçersiz yaş girdiniz.");
        }