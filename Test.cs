while (true)
{
    Console.Write("Input N (atau ketik 'exit' untuk keluar): ");
    string input = Console.ReadLine();
    
    if (input == "exit") break;
    
    int n = int.Parse(input);

    // Baris pertama
    Console.WriteLine(1);

    // Baris berikutnya
    for (int i = 1; i <= n - 1; i++)
    {
        for (int j = i; j <= i + i; j++)
        {
            Console.Write(j + " ");
        }
        Console.WriteLine();
    }
    
    Console.WriteLine(); // spasi antar hasil
}