using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorckCoworking
{
    public class Application
    {
        private const char managementCityCommand = '1';
        private const char managementCoworkingCommand = '2';
        private const char managementFreelancerCommand = '3';
        private const char ExitCommand = 'e';
        private const bool intercept = true;

        private List<City> _cities = new List<City>();

        public void Run()
        {
            bool isRunProgram = true;

            while (isRunProgram)
            { 
                char inputCommand = MainMenu();

                switch (inputCommand)
                {
                    case managementCityCommand:
                        ManagementCity();
                        break;

                    case managementCoworkingCommand:
                        ManagementCoworking();
                        break;

                    case managementFreelancerCommand:
                        ManagementFreelancer();
                        break;

                }
            }
        }

        private char MainMenu()
        {
            bool isValidInputKey = false;

            while (isValidInputKey == false)
            {
                Console.Clear();
                Console.WriteLine("--Сеть коворкингов \"ООО КОВОРКИНГ\"--");
                Console.WriteLine("--Главное меню--");
                Console.WriteLine($"{managementCityCommand}. Управление городом");
                Console.WriteLine($"{managementCoworkingCommand}. Управление коворкингами");
                Console.WriteLine($"{managementFreelancerCommand}. Управление фрилансерами");
                Console.WriteLine("(Для выбора пункта меню, нажмите на соответсвующию кнопку)");

                char inputKey = Console.ReadKey().KeyChar;

                switch (inputKey)
                {
                    case managementCityCommand:
                        isValidInputKey = true;
                        return managementCityCommand;
                        break;

                    case managementCoworkingCommand:
                        isValidInputKey = true;
                        return managementCoworkingCommand;
                        break;


                    case managementFreelancerCommand:
                        isValidInputKey = true;
                        return managementFreelancerCommand;
                        break;
                }
            }
            return ' ';
        }

        private void ManagementCity()
        {
            const char AddCityCommand = '1';
            const char DeleteCityCommand = '2';
            const char ViewAllCityCommand = '3';

            bool s = true;

            while (s)
            {
                Console.Clear();

                Console.WriteLine("--Сеть коворкингов \"ООО КОВОРКИНГ\"--");
                Console.WriteLine("--Управление городами--");
                Console.WriteLine($"{AddCityCommand}. Добавить город");
                Console.WriteLine($"{DeleteCityCommand}. Удалить город");
                Console.WriteLine($"{ViewAllCityCommand}. Отобразить все города");
                Console.WriteLine("(Для выбора пункта меню, нажмите на соответсвующию кнопку)");

                char inputKey = Console.ReadKey(intercept).KeyChar;

                if (inputKey == AddCityCommand)
                {
                    bool isValidCityName = false;

                    Console.WriteLine("\n Введите название города");
                    Console.WriteLine("Название города должно быть от 4 символов");
                    Console.WriteLine($"Чтобы выйти напишите \"{ExitCommand}\"");

                    while (isValidCityName == false)
                    {
                        string cityName = Console.ReadLine().Trim();

                        if (cityName.ToUpper() == ExitCommand.ToString())
                        {
                            isValidCityName = true;
                        }
                        else if (cityName == null || cityName.Length  < 4)
                        {
                            Console.WriteLine("Ошибка: Имя города меньше 4 символов!");
                        }
                        else
                        {
                            City city = new City(cityName);
                            _cities.Add(city);
                            isValidCityName = true;

                            Console.WriteLine("Город успешно добавлен!");
                            Console.WriteLine("Для продолжения нажмите любую кнопку");
                            Console.ReadKey(intercept);
                        }
                    }
                }
                else if (inputKey == DeleteCityCommand)
                {
                    bool isValidCityName = false;

                    Console.WriteLine("\n--Введите название города для удаления--");
                    Console.WriteLine("-Название города должно быть от 4 символов-");
                    Console.WriteLine($"Чтобы выйти напишите \"{ExitCommand}\"");

                    while (isValidCityName == false)
                    {
                        string cityName = Console.ReadLine().Trim();

                        if (cityName.ToUpper() == ExitCommand.ToString())
                        {
                            isValidCityName = true;
                        }
                        else if (cityName == null || cityName.Length < 4)
                        {
                            Console.WriteLine("Ошибка: Имя города меньше 4 символов!");
                        }
                        else
                        {
                            bool isCityExists = false;
                            City targetDeleteCity = null;

                            foreach (City city in _cities)
                            {
                                if (city.GetName() == cityName)
                                {
                                   isCityExists = true;
                                   targetDeleteCity = city;
                                }
                            }

                            if (isCityExists)
                            {
                                isValidCityName = true;
                                _cities.Remove(targetDeleteCity);

                                Console.WriteLine("Город успешно удалён!");
                                Console.WriteLine("Для продолжения нажмите любую кнопку");
                                Console.ReadKey(intercept);
                            }
                            else 
                            {
                                Console.WriteLine("Город с таким именем не найден!");
                            }
                        }
                    }
                }
                else if (inputKey == ViewAllCityCommand)
                {
                    if (_cities.Count > 0)
                    {
                        foreach (City city in _cities)
                        {
                            string cityName = city.GetName();
                            Console.WriteLine(cityName);
                        }

                        Console.WriteLine("Для продолжения нажмите любую кнопку");
                        Console.ReadKey(intercept);
                    }
                    else
                    {
                        Console.WriteLine(_cities.Count);
                        Console.WriteLine("В системе нет городов!");
                        Console.WriteLine("Для продолжения нажмите любую кнопку");
                        Console.ReadKey(intercept);
                    }
                }
                else if (inputKey == ExitCommand)
                {
                    s = false;
                }
            }
        }

        private void ManagementCoworking()
        {

        }

        private void ManagementFreelancer()
        {

        }
    }
}
