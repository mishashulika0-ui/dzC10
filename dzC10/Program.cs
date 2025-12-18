using System;
using System.IO;

class Program
{
    static void Main()
    {
        string currentDir;

        while (true)
        {
            Console.Write("Введіть початкову директорію:\n> ");
            currentDir = Console.ReadLine();

            if (Directory.Exists(currentDir))
                break;

            Console.WriteLine("Директорія не існує!\n");
        }

        while (true)
        {
            Console.Clear();
            Console.WriteLine("Поточна директорія:");
            Console.WriteLine(currentDir);
            Console.WriteLine();

            string[] dirs = Directory.GetDirectories(currentDir);
            string[] files = Directory.GetFiles(currentDir);

            Console.WriteLine("Кількість директорій: " + dirs.Length);
            Console.WriteLine("Кількість файлів: " + files.Length);

            Console.WriteLine("\nDirectories:");
            if (dirs.Length == 0)
                Console.WriteLine("No dirs");
            else
            {
                for (int i = 0; i < dirs.Length; i++)
                    Console.WriteLine($"{i + 1}) {Path.GetFileName(dirs[i])}");
            }

            Console.WriteLine("\nFiles:");
            if (files.Length == 0)
                Console.WriteLine("No files");
            else
            {
                foreach (string file in files)
                    Console.WriteLine(Path.GetFileName(file));
            }

            Console.WriteLine("\nМеню:");
            Console.WriteLine("1) Створити файл");
            Console.WriteLine("2) Видалити файл");
            Console.WriteLine("3) Створити папку");
            Console.WriteLine("4) Видалити папку");
            Console.WriteLine("5) Назад");
            Console.WriteLine("6) Перейти в папку (номер)");
            Console.WriteLine("7) Вийти");

            Console.Write("\n> ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.Write("Назва файлу: ");
                string name = Console.ReadLine();
                Console.Write("Текст файлу: ");
                string text = Console.ReadLine();

                File.WriteAllText(Path.Combine(currentDir, name), text);
            }
            else if (choice == "2")
            {
                Console.Write("Назва файлу: ");
                string name = Console.ReadLine();
                string path = Path.Combine(currentDir, name);

                if (File.Exists(path))
                    File.Delete(path);
                else
                    Console.WriteLine("Файл не знайдено!");
            }
            else if (choice == "3")
            {
                Console.Write("Назва папки: ");
                string name = Console.ReadLine();
                Directory.CreateDirectory(Path.Combine(currentDir, name));
            }
            else if (choice == "4")
            {
                Console.Write("Назва папки: ");
                string name = Console.ReadLine();
                string path = Path.Combine(currentDir, name);

                if (Directory.Exists(path))
                    Directory.Delete(path, true);
                else
                    Console.WriteLine("Папку не знайдено!");
            }
            else if (choice == "5")
            {
                string parent = Directory.GetParent(currentDir)?.FullName;
                if (parent != null)
                    currentDir = parent;
            }
            else if (choice == "6")
            {
                Console.Write("Номер папки: ");
                int index;

                if (int.TryParse(Console.ReadLine(), out index) &&
                    index > 0 && index <= dirs.Length)
                {
                    currentDir = dirs[index - 1];
                }
                else
                {
                    Console.WriteLine("Невірний номер!");
                }
            }
            else if (choice == "7")
            {
                break;
            }

            Console.WriteLine("\nНатисніть Enter...");
            Console.ReadLine();
        }
    }
}
