using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praktika_4_vrode
{
internal class Program
        {
            ////Задание 1 пароль
            //static string password; // Общая переменная для всех методов

            //static void Main()
            //{
            //    ShowFull(); // Запускаем отчет
            //}

            //// 1. Проверка длины
            //static bool CheckDlina()
            //{
            //    return password.Length >= 8;
            //}

            //// 2. Проверка на наличие цифр
            //static bool CheckNum()
            //{
            //    foreach (char c in password)
            //    {
            //        if (char.IsDigit(c)) return true;
            //    }
            //    return false;
            //}

            //// 3. Проверка на заглавные буквы
            //static bool CheckUpper()
            //{
            //    foreach (char c in password)
            //    {
            //        if (char.IsUpper(c)) return true;
            //    }
            //    return false;
            //}

            //// 4.результат (вызывает проверки)
            //static bool norm()
            //{
            //    if (CheckDlina() && CheckNum() && CheckUpper()) return true;
            //    else return false;
            //}

            //// 5. Отчет
            //static void ShowFull()
            //{
            //    Console.Write("Введите пароль: ");
            //    password = Console.ReadLine();

            //    Console.WriteLine("Длина больше 8? " + CheckDlina());
            //    Console.WriteLine("Цифра есть или нет? " + CheckNum());
            //    Console.WriteLine("Есть заглавная буква? " + CheckUpper());

            //    if (norm()) Console.WriteLine("Пароль подходит!");
            //    else Console.WriteLine("Пароль не подходит!");
            //}

            //Задание 2 кофемашина

        static int coffee = 10;
        static int milk = 5;
        static int sugar = 15;

        static void Main()
        {
            while (true)
            {
                Console.WriteLine("\n--- Меню ---");
                Console.WriteLine("1. Эспрессо (будет использовано 1 кофе 0 молока 0 ахара)");
                Console.WriteLine("2. Латте (будет использовано 1 кофе 2 молока 0 сахара)");
                Console.WriteLine("3. Капучино (будет использовано 1 кофе 1 молоко 0 сахара)");
                Console.WriteLine("4. Добавить сахар в напиток");
                Console.WriteLine("5. Показать остатки продуктов");
                Console.WriteLine("6. Заправить кофемашину");
                Console.WriteLine("7. Выход");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                if (choice == "1") MakeEspresso();
                else if (choice == "2") MakeLatte();
                else if (choice == "3") MakeCappuccino();
                else if (choice == "4") AddSugar();
                else if (choice == "5") ShowResources();
                else if (choice == "6") Refill();
                else if (choice == "7") break;
                else Console.WriteLine("Неверный ввод.");
            }
        }

        static bool CheckResources(int needCoffee, int needMilk, int needSugar)
        {
            return coffee >= needCoffee && milk >= needMilk && sugar >= needSugar;
        }

        static void MakeCoffee(string name, int needCoffee, int needMilk, int needSugar)
        {
            if (CheckResources(needCoffee, needMilk, needSugar))
            {
                coffee -= needCoffee;
                milk -= needMilk;
                sugar -= needSugar;
                Console.WriteLine($"{name} готов");
            }
            else
            {
                Console.WriteLine("Недостаточно продуктов");
            }
        }

        static void MakeEspresso()
        {
            MakeCoffee("Эспрессо", 1, 0, 0);
        }

        static void MakeLatte()
        {
            MakeCoffee("Латте", 1, 2, 0);
        }

        static void MakeCappuccino()
        {
            MakeCoffee("Капучино", 1, 1, 0);
        }

        static void AddSugar()
        {
            if (sugar > 0)
            {
                sugar--;
                Console.WriteLine("Добавлен 1 сахар");
            }
            else
            {
                Console.WriteLine("Сахар закончился");
            }
        }

        static void ShowResources()
        {
            Console.WriteLine("\n--- Остатки ---");
            Console.WriteLine($"Кофе: {coffee} порций");
            Console.WriteLine($"Молоко: {milk} порций");
            Console.WriteLine($"Сахар: {sugar} порций");
        }

        static void Refill()
        {
            coffee = 10;
            milk = 5;
            sugar = 15;
            Console.WriteLine("Кофемашина заправлена");
        }
    }
}
