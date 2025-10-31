int integerValue = 25;
Console.WriteLine($"int: {integerValue} - Tam sayilar icin kullanilir.");

long longValue = 123789456;
Console.WriteLine($"long: {longValue} - Daha buyuk tam sayilar icin kullanilir.");

short shortValue = 32256;
Console.WriteLine($"short: {shortValue} - Kucuk tam sayilar icin kullanilir.");

byte byteValue = 255;
Console.WriteLine($"byte: {byteValue} - 0 ile 255 arasindaki sayilari tutar.");

double doubleValue = 3.14159;
Console.WriteLine($"double: {doubleValue} - Yuksek hassasiyerli ondalikli sayilar icin kullanilir.");

float floatValue = 3.14f;
Console.WriteLine($"float: {floatValue} - Daha dusuk hassasiyetli ondalikli sayilar icin kullanilir.");

decimal decimalValue = 19.99m;
Console.WriteLine($"decimal: {decimalValue} - Finansal hesaplamalar icin kullanilir.");

bool boolValue = true;
Console.WriteLine($"bool: {boolValue} - Dogru (true) veya yanlis (false) degerleri alir.");

char charValue = 'A';
Console.WriteLine($"char: {charValue} - Tek bir karakteri tutar.");

string stringValue = "Hello World!";
Console.WriteLine($"string: {stringValue} - Karakter dizisi (metin) tutar.");

int? nullableIntValue = null;
Console.WriteLine($"int?: {nullableIntValue} - Nullable tip, null degeri alabilir.");

dynamic dynamicValue = 10;
Console.WriteLine($"dynamic: {decimalValue} - Turu calisma zamaninda belirlenir.");