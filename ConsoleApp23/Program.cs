using ConsoleApp23.Models;

void menu()
{
    NoteManager noteManager = new NoteManager();
    Console.WriteLine("Вітаю у менеджері нотаток / файлів користувача!");
    while (true)
    {
        Console.WriteLine("=== МЕНЮ ===");
        Console.WriteLine("1. Створити нову нотатку\n" +
                          "2. Переглянути всі нотатки\n" +
                          "3. Відкрити нотатку\n" +
                          "4. Редагувати нотатку\n" +
                          "5. Видалити нотатку\n" +
                          "6. Інформація про файл (розмір, дата створення, останній доступ)\n" +
                          "7. Вийти");
        Console.WriteLine("Ваш вибір: ");
        string users_choice=Console.ReadLine();
        if (users_choice == "1")
        {
            noteManager.CreateNote();
        }
        else if (users_choice == "2")
        {
            noteManager.ViewAllNotes();
        }
        else if (users_choice == "3")
        {
            Console.Write("введіть назву нотатки для перегляду: ");
            string name = Console.ReadLine();
            noteManager.ViewNote(name);
        }
        else if (users_choice == "4")
        {
            Console.Write("введіть назву нотатки для редагування: ");
            string name = Console.ReadLine();
            noteManager.EditNote(name);
        }
        else if (users_choice == "5")
        {
            Console.Write("введіть назву нотатки для видалення: ");
            string name = Console.ReadLine();
            noteManager.DeleteNote(name);
        }
        else if (users_choice == "6")
        {
            Console.Write("введіть назву нотатки для отримання інформації: ");
            string name = Console.ReadLine();
            noteManager.ShowFileInfo(name);
        }
        else if (users_choice == "7")
        {
            Console.WriteLine("Виконується вихід...");
            break;
        }
    }
}

menu();