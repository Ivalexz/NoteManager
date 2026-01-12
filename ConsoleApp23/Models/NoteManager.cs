namespace ConsoleApp23.Models;

public class NoteManager
{
    string folderPath="D:\\it_step\\c#\\ConsoleApp23\\ConsoleApp23\\notes\\";

    public void CreateNote()
    {
        Directory.CreateDirectory(folderPath);
        Console.Write("Введіть назву нотатки для створення: ");
        string name = Console.ReadLine();
        string filePath = Path.Combine(folderPath, name + ".txt");
        
        FileInfo fileInfo=new FileInfo(filePath);
        
        if (!fileInfo.Exists)
        {
            File.WriteAllText(filePath, "");
            Console.WriteLine("Файл створено за шляхом: " + filePath);
        }
        else
        {
            Console.WriteLine("Файл з такою назвою вже існує");
        }
    }

    public void ViewAllNotes()
    {
        if (!Directory.Exists(folderPath))
        {
            Console.WriteLine("Нотаток ще немає");
        }
        else
        {
            string[] files = Directory.GetFiles(folderPath, "*.txt");
            foreach (var file in files)
            {
                Console.WriteLine(file);
            }
        }
    }
    public void ViewNote(string name)
    {
        string filePath = Path.Combine(folderPath, name + ".txt");

        if (!File.Exists(filePath))
        {
            Console.WriteLine("Файл не знайдено");
        }
        else
        {
            string text = File.ReadAllText(filePath);
            Console.WriteLine("Текст нотатки:");
            Console.WriteLine(text);
        }
    }
    
    public void EditNote(string name)
    {
        string filePath = Path.Combine(folderPath, name + ".txt");
        if (!File.Exists(filePath))
        {
            Console.WriteLine("Файл не знайдено");
        }
        else
        {
            Console.WriteLine("Введіть новий текст:");
            string newText = Console.ReadLine();

            File.WriteAllText(filePath, newText);
            Console.WriteLine("Файл успішно відредаговано");
        }
    }
    
    public void DeleteNote(string name)
    {
        string filePath = Path.Combine(folderPath, name + ".txt");

        if (File.Exists(filePath))
        {
            File.Delete(filePath);
            Console.WriteLine("Файл видалено успішно!");
        }
        else
        {
            Console.WriteLine("Файл не знайдено");
        }
    }

    public void ShowFileInfo(string name)
    {
        string filePath = Path.Combine(folderPath, name + ".txt");

        if (!File.Exists(filePath))
        {
            Console.WriteLine("Файл не знайдено.");
        }
        else
        {
            FileInfo info = new FileInfo(filePath);

            Console.WriteLine($"Розмір: {info.Length} байт");
            Console.WriteLine($"Дата створення: {info.CreationTime}");
            Console.WriteLine($"Останній доступ: {info.LastAccessTime}");
        }
    }
}