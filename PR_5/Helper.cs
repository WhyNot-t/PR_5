using PR_5.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PR_5
{
    public static class Helper
    {
        // Считывает непустую строку с консоли
        public static string ReadNonEmpty(string prompt)
        {
            string value;
            do
            {
                Console.Write(prompt);
                value = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(value))
                    Console.WriteLine("Поле не может быть пустым. Попробуйте снова.");

            } while (string.IsNullOrWhiteSpace(value));

            return value.Trim();
        }

        // Считывает логин с проверкой уникальности в БД
        public static string ReadUniqueLogin(string prompt, UserRepository repo)
        {
            string login;
            do
            {
                login = ReadNonEmpty(prompt);

                if (repo.LoginExists(login))
                    Console.WriteLine("Такой логин уже существует. Попробуйте другой.");

            } while (repo.LoginExists(login));

            return login;
        }

        // Считывает пароль без отображения символов на экране
        public static string ReadPassword(string prompt)
        {
            Console.Write(prompt);
            string password = "";

            ConsoleKeyInfo key;
            do
            {
                key = Console.ReadKey(intercept: true); // не показывает символ

                if (key.Key != ConsoleKey.Backspace && key.Key != ConsoleKey.Enter)
                {
                    password += key.KeyChar;
                    Console.Write("*"); // показываем звёздочку вместо символа
                }
                else if (key.Key == ConsoleKey.Backspace && password.Length > 0)
                {
                    password = password.Substring(0, password.Length - 1);
                    Console.Write("\b \b"); // стираем последнюю звёздочку
                }

            } while (key.Key != ConsoleKey.Enter);

            Console.WriteLine();
            return password;
        }
    }
}
