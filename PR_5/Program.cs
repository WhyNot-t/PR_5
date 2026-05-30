using System;
using PR_5.Models;

namespace PR_5
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Создание новой учетной записи для пользователя");
            Console.WriteLine();

            var repo = new UserRepository();

            string firstName = Helper.ReadNonEmpty("Введите имя пользователя: ");
            string lastName = Helper.ReadNonEmpty("Введите фамилию пользователя: ");
            string login = Helper.ReadUniqueLogin("Введите логин пользователя: ", repo);
            string password = Helper.ReadPassword("Введите пароль пользователя: ");

            string passwordHash = PR_5_Hash_Passwords.Hash.HashPassword(password);
            Console.WriteLine($"Хешированный пароль пользователя: {passwordHash}");

            Console.WriteLine();
            Console.WriteLine("Выберите тип пользователя:");
            Console.WriteLine("1 - Сотрудник");
            Console.WriteLine("2 - Клиент");
            Console.Write("Ваш выбор: ");
            string choice = Console.ReadLine();

            var user = new User
            {
                Login = login,
                PasswordHash = passwordHash,
                Role = "Менеджер"
            };

            if (choice == "1")
            {
                var employees = repo.GetAllEmployees();

                if (employees.Count == 0)
                {
                    Console.WriteLine("Сотрудники не найдены в БД.");
                    Console.ReadKey();
                    return;
                }

                Console.WriteLine();
                Console.WriteLine("Список сотрудников:");
                foreach (var emp in employees)
                    Console.WriteLine($"  {emp.Key} — {emp.Value}");

                Console.Write("Введите ID сотрудника: ");
                if (int.TryParse(Console.ReadLine(), out int empId) && employees.ContainsKey(empId))
                {
                    user.EmployeeId = empId;
                    user.Role = "Менеджер";
                }
                else
                {
                    Console.WriteLine("Неверный ID. Отмена.");
                    Console.ReadKey();
                    return;
                }
            }
            else if (choice == "2")
            {
                var clients = repo.GetAllClients();

                if (clients.Count == 0)
                {
                    Console.WriteLine("Клиенты не найдены в БД.");
                    Console.ReadKey();
                    return;
                }

                Console.WriteLine();
                Console.WriteLine("Список клиентов:");
                foreach (var cl in clients)
                    Console.WriteLine($"  {cl.Key} — {cl.Value}");

                Console.Write("Введите ID клиента: ");
                if (int.TryParse(Console.ReadLine(), out int clientId) && clients.ContainsKey(clientId))
                {
                    user.ClientId = clientId;
                    user.Role = "Клиент";
                }
                else
                {
                    Console.WriteLine("Неверный ID. Отмена.");
                    Console.ReadKey();
                    return;
                }
            }
            else
            {
                Console.WriteLine("Неверный выбор. Отмена.");
                Console.ReadKey();
                return;
            }

            try
            {
                repo.AddUser(user);
                Console.WriteLine("Учетная запись добавлена");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при добавлении: {ex.Message}");
            }

            Console.ReadKey();
        }
    }
}