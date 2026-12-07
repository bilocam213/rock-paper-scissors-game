var rastgele = new Random();
string[] secenekler = { "Taş", "Kağıt", "Makas" };

int oyuncuPuan = 0;
int bilgisayarPuan = 0;

Console.WriteLine("=== TAŞ - KAĞIT - MAKAS ===");

while (true)
{
    Console.WriteLine();
    Console.WriteLine("1) Taş");
    Console.WriteLine("2) Kağıt");
    Console.WriteLine("3) Makas");
    Console.WriteLine("0) Çıkış");
    Console.Write("Seçimin: ");

    if (!int.TryParse(Console.ReadLine(), out int secim) || secim < 0 || secim > 3)
    {
        Console.WriteLine("Geçersiz seçim, tekrar dene.");
        continue;
    }

    if (secim == 0)
    {
        break;
    }

    int oyuncu = secim - 1;                 // 0, 1 veya 2
    int bilgisayar = rastgele.Next(0, 3);   // 0, 1 veya 2

    Console.WriteLine($"Sen: {secenekler[oyuncu]} | Bilgisayar: {secenekler[bilgisayar]}");

    if (oyuncu == bilgisayar)
    {
        Console.WriteLine("Berabere!");
    }
    else if ((oyuncu + 1) % 3 == bilgisayar)
    {
        // Kağıt taşı, makas kağıdı, taş makası yener
        // Bilgisayarın seçimi oyuncunun bir sonrakiyse bilgisayar kazanır
        Console.WriteLine("Bilgisayar kazandı!");
        bilgisayarPuan++;
    }
    else
    {
        Console.WriteLine("Sen kazandın!");
        oyuncuPuan++;
    }

    Console.WriteLine($"Skor -> Sen: {oyuncuPuan} | Bilgisayar: {bilgisayarPuan}");
}

Console.WriteLine("Oynadığın için teşekkürler!");