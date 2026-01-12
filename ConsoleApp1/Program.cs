namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            #region Variant A 
            //{
            //    string filePath = "data.txt";
            //    string filePath1 =

            //    Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
            //    + "\\data.txt";

            //    File.WriteAllText(filePath, "Sabir");
            //    File.WriteAllText(filePath, "Sabir");

            //    Console.WriteLine("Fayl bu qovluqda yaradıldı:");
            //    Console.WriteLine(Path.GetFullPath(filePath));

            //    Console.ReadLine();
            //}

            #endregion

            #region Variant B 

            //string filePath = "lines.txt";

            //string[] lines = new string[3];

            //for (int i = 0; i < 3; i++)
            //{
            //    Console.Write($"Setir {i + 1}: ");
            //    lines[i] = Console.ReadLine();
            //}

            //File.WriteAllLines(filePath, lines);

            //string[] readlines = File.ReadAllLines(filePath);

            //Console.WriteLine();
            //Console.WriteLine($"Faylda {readlines.Length} setr var");

            //foreach (string line in readlines)
            //{
            //    Console.WriteLine(line);

            //}
            //Console.ReadLine();
            #endregion

            #region Variant C 

            //string filePath = "lines.txt";

            //if (!File.Exists(filePath))
            //{
            //    Console.WriteLine("Fayl tapilmadi!");
            //    return; 
            //}

            //string[] lines = File.ReadAllLines(filePath);
            //int salamCount = 0;

            //Console.WriteLine("BOYUK HERFLE METN: ");
            //Console.WriteLine("------------------");

            //foreach (string line in lines) 
            //{
            //    Console.WriteLine(line.ToUpper());
            //    string[] words = line.ToLower().Split(' '); 

            //    foreach (string word in words )
            //    {
            //        if ( word == "salam")
            //        {
            //            salamCount++;
            //        }
            //    }
            //}
            //Console.WriteLine();
            //Console.WriteLine($"salam sozu {salamCount} defe kecir");

            //Console.ReadLine();
            #endregion

            #region Variant D 
            //string filepath = "todolist.txt";

            //while (true)
            //{
            //    Console.WriteLine("--- TO DO LIST --- ");
            //    Console.WriteLine("1. Add Task");
            //    Console.WriteLine("2. View All");
            //    Console.WriteLine("3. Search Word");
            //    Console.WriteLine("4. Exit");
            //    Console.Write("Secim:");

            //    string choice = Console.ReadLine();

            //    if (choice == "1")
            //    {
            //        Console.Write("Task yaz:");
            //        string task = Console.ReadLine();

            //        string entry = $"{DateTime.Now} | {task}";
            //        File.AppendAllText(filepath, entry + Environment.NewLine);
            //        Console.WriteLine("Task Elave olundu");
            //    }
            //    else if (choice == "2")
            //    {
            //        if (File.Exists(filepath))
            //        {
            //            Console.WriteLine("Butun Tasklar");
            //            string text = File.ReadAllText(filepath);
            //            Console.WriteLine(text);
            //        }
            //        else if (choice == "3")
            //        {
            //            Console.Write("Axtarilacaq soz: ");
            //            string word = Console.ReadLine();
            //            if (!File.Exists(filepath))
            //            {
            //                Console.WriteLine("Fayl tapilmadi");
            //                continue;
            //            }
            //            string[] lines = File.ReadAllLines(filepath);
            //            bool found = false;
            //            Console.WriteLine("---NETICELER---");

            //            foreach (string line in lines)

            //            {
            //                if (line.ToLower().Contains(word.ToLower()))
            //                {
            //                    Console.WriteLine(line);
            //                    found = true;

            //                }
            //            }
            //            if (!found)
            //            {
            //                Console.WriteLine("Uygun task tapilmadi.");
            //            }
            //        }
            //        else if (choice == "4")
            //        {
            //            Console.WriteLine("Proqram bitdi");
            //            break;
            //        }
            //        else
            //        {
            //            Console.WriteLine("Yanlis secim");
            //        }
            #endregion

            #region Lab Task Mini Game
            //string recordFile = "record.txt";
            //string bestFile = "best_score.txt";

            //if (!File.Exists(recordFile))
            //{
            //    File.Create(recordFile).Close();
            //}

            //Console.Write("Oyuncu adini yaz: ");
            //string playername = Console.ReadLine();

            //Random rnd = new Random();
            //int secretNumber = rnd.Next(1, 101);
            //int attempts = 0;
            //Console.WriteLine("1-100 arasi reqem tapmaga calish");

            //while (true)
            //{
            //    Console.Write("reqemi daxil et:");
            //    string input = Console.ReadLine();
            //    if (!int.TryParse(input, out int guess))
            //    {
            //        Console.WriteLine("Zehmet olmasa reqem daxil et");
            //        continue;
            //    }
            //    attempts++;
            //    if (guess == secretNumber)
            //    {
            //        Console.WriteLine($"Tapdin! cehd sayi {attempts}");
            //        break;

            //    }
            //    else if (guess < secretNumber)
            //    {
            //        Console.WriteLine("Yuxari");

            //    }
            //    else
            //    {
            //        Console.WriteLine("Ashagi");
            //    }
            //}
            //string recordline = $"{playername} | {attempts} | {DateTime.Now}";
            //File.AppendAllText(recordFile, recordline + Environment.NewLine);

            //if (!File.Exists(bestFile))
            //{
            //    File.WriteAllText(bestFile, recordline);
            //    Console.WriteLine("Ilk record yazildi");
            //}
            //else
            //{
            //    string bestData = File.ReadAllText(bestFile);
            //    string[] parts = bestData.Split('|');

            //    int bestAttempts = int.Parse(parts[1]);

            //    if (attempts < bestAttempts)
            //    {
            //        File.WriteAllText(bestFile, recordline);
            //        Console.WriteLine("En yaxshi netice");

            //    }
            //    else
            //    {
            //        Console.WriteLine("Rekord qirilmadi");
            //    }

            //}
            //Console.WriteLine("Oyun bitdi");
            //Console.ReadLine();
            #endregion 
        }
    }
} 

    



    

    

