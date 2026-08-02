using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorckCoworking
{
    public class Application
    {
        private const char _ManagementCityCommand = '1';
        private const char _ManagementCoworkingCommand = '2';
        private const char _ManagementFreelancerCommand = '3';
        private const char _ExitCommand = 'Е';
        private const bool _Intercept = true;

        private List<City> _cities = new List<City>();
        private List<Freelancer> _freelancers = new List<Freelancer>();

        public void Run()
        {
            bool isRunProgram = true;

            while (isRunProgram)
            { 
                char inputCommand = MainMenu();

                switch (inputCommand)
                {
                    case _ManagementCityCommand:
                        ManagementCity();
                        break;

                    case _ManagementCoworkingCommand:
                        ManagementCoworking();
                        break;

                    case _ManagementFreelancerCommand:
                        ManagementFreelancer();
                        break;

                    case _ExitCommand:
                        isRunProgram = false;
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
                Console.WriteLine($"{_ManagementCityCommand}. Управление городом");
                Console.WriteLine($"{_ManagementCoworkingCommand}. Управление коворкингами");
                Console.WriteLine($"{_ManagementFreelancerCommand}. Управление фрилансерами");
                Console.WriteLine($"{_ExitCommand}. Выход");
                Console.WriteLine("(Для выбора пункта меню, нажмите на соответсвующию кнопку)");

                char inputKey = Console.ReadKey().KeyChar;

                switch (inputKey)
                {
                    case _ManagementCityCommand:
                        isValidInputKey = true;
                        return _ManagementCityCommand;
                        break;

                    case _ManagementCoworkingCommand:
                        isValidInputKey = true;
                        return _ManagementCoworkingCommand;
                        break;


                    case _ManagementFreelancerCommand:
                        isValidInputKey = true;
                        return _ManagementFreelancerCommand;
                        break;

                    case _ExitCommand:
                        isValidInputKey= true;
                        return _ExitCommand;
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

            bool isManagementCity = true;

            while (isManagementCity)
            {
                Console.Clear();

                Console.WriteLine("--Сеть коворкингов \"ООО КОВОРКИНГ\"--");
                Console.WriteLine("--Управление городами--");
                Console.WriteLine($"{AddCityCommand}. Добавить город");
                Console.WriteLine($"{DeleteCityCommand}. Удалить город");
                Console.WriteLine($"{ViewAllCityCommand}. Отобразить все города");
                Console.WriteLine($"{_ExitCommand}. Выход");
                Console.WriteLine("(Для выбора пункта меню, нажмите на соответсвующию кнопку)");

                char inputKey = Console.ReadKey(_Intercept).KeyChar;

                if (inputKey == AddCityCommand)
                {
                    bool isValidCityName = false;

                    Console.WriteLine("\n Введите название города");
                    Console.WriteLine("Название города должно быть от 4 символов");
                    Console.WriteLine($"Чтобы выйти напишите \"{_ExitCommand}\"");

                    while (isValidCityName == false)
                    {
                        string cityName = Console.ReadLine().Trim();

                        if (cityName.ToUpper() == _ExitCommand.ToString())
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
                            Console.ReadKey(_Intercept);
                        }
                    }
                }
                else if (inputKey == DeleteCityCommand)
                {
                    bool isValidCityName = false;

                    Console.WriteLine("\n--Введите название города для удаления--");
                    Console.WriteLine("-Название города должно быть от 4 символов-");
                    Console.WriteLine($"Чтобы выйти напишите \"{_ExitCommand}\"");

                    while (isValidCityName == false)
                    {
                        string cityName = Console.ReadLine().Trim();

                        if (cityName.ToUpper() == _ExitCommand.ToString())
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
                                Console.ReadKey(_Intercept);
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
                        Console.ReadKey(_Intercept);
                    }
                    else
                    {
                        Console.WriteLine(_cities.Count);
                        Console.WriteLine("В системе нет городов!");
                        Console.WriteLine("Для продолжения нажмите любую кнопку");
                        Console.ReadKey(_Intercept);
                    }
                }
                else if (inputKey == _ExitCommand)
                {
                    isManagementCity = false;
                }
            }
        }

        private void ManagementCoworking()
        {
            const char AddCoworkingCommand = '1';
            const char DeleteCoworkingCommand = '2';
            const char ViewAllCoworkingCommand = '3';

            bool isManagementCoworking = true;

            while (isManagementCoworking)
            {
                Console.Clear();

                Console.WriteLine("--Сеть коворкингов \"ООО КОВОРКИНГ\"--");
                Console.WriteLine("--Управление коворкингами--");
                Console.WriteLine($"{AddCoworkingCommand}. Добавить коворкинг");
                Console.WriteLine($"{DeleteCoworkingCommand}. Удалить коворкинг");
                Console.WriteLine($"{ViewAllCoworkingCommand}. Отобразить все коворкинги");
                Console.WriteLine($"{_ExitCommand}. Выход");
                Console.WriteLine("(Для выбора пункта меню, нажмите на соответсвующию кнопку)");

                char inputKey = Console.ReadKey(_Intercept).KeyChar;

                if (inputKey == AddCoworkingCommand)
                {
                    bool isValidCityName = false;

                    Console.WriteLine("\n Введите название города для добавленния коворкинга");
                    Console.WriteLine("Название города должно быть от 4 символов");
                    Console.WriteLine($"Чтобы выйти напишите \"{_ExitCommand}\"");

                    while (isValidCityName == false)
                    {
                        string cityName = Console.ReadLine().Trim();

                        if (cityName.ToUpper() == _ExitCommand.ToString())
                        {
                            isValidCityName = true;
                        }
                        else if (cityName == null || cityName.Length < 4)
                        {
                            Console.WriteLine("Ошибка: Имя города меньше 4 символов!");
                        }
                        else
                        {
                            City targetCity = null;

                            foreach (City city in _cities)
                            {
                                if (city.GetName() == cityName)
                                {
                                    targetCity = city;
                                }
                            }

                            if (targetCity != null)
                            {
                                isValidCityName = true;
                                bool isValidCoworkingName = false;

                                while (isValidCoworkingName == false)
                                {
                                    Console.WriteLine("Введите название коворкинга");
                                    Console.WriteLine("Название коворкинга должно быть от 4 символов");
                                    Console.WriteLine($"Чтобы выйти напишите \"{_ExitCommand}\"");

                                    string coworkingName = Console.ReadLine().Trim();

                                    if (coworkingName.ToUpper() == _ExitCommand.ToString())
                                    {
                                        isValidCoworkingName = true;
                                    }
                                    else if (coworkingName == null || coworkingName.Length < 4)
                                    {
                                        Console.WriteLine("Ошибка: Имя коворкинга меньше 4 символов!");
                                    }
                                    else
                                    {
                                        isValidCoworkingName = true;
                                        targetCity.AddCoworking(coworkingName);

                                        Console.WriteLine("Коворкинг успешно добавлен!");
                                        Console.WriteLine("Для продолжения нажмите любую кнопку");
                                        Console.ReadKey(_Intercept);
                                    }

                                }
                            }
                            else
                            {
                                Console.WriteLine("В системе не найден город с этим именем!");
                            }
                        }
                    }
                }
                else if (inputKey == DeleteCoworkingCommand)
                {
                    bool isValidCityName = false;

                    Console.WriteLine("\n Введите название города для удаления коворкинга");
                    Console.WriteLine("Название города должно быть от 4 символов");
                    Console.WriteLine($"Чтобы выйти напишите \"{_ExitCommand}\"");

                    while (isValidCityName == false)
                    {
                        string cityName = Console.ReadLine().Trim();

                        if (cityName.ToUpper() == _ExitCommand.ToString())
                        {
                            isValidCityName = true;
                        }
                        else if (cityName == null || cityName.Length < 4)
                        {
                            Console.WriteLine("Ошибка: Имя города меньше 4 символов!");
                        }
                        else
                        {
                            City targetCity = null;

                            foreach (City city in _cities)
                            {
                                if (city.GetName() == cityName)
                                {
                                    targetCity = city;
                                }
                            }

                            if (targetCity != null)
                            {
                                isValidCityName = true;
                                bool isValidCoworkingName = false;

                                while (isValidCoworkingName == false)
                                {
                                    Console.WriteLine("Введите название коворкинга");
                                    Console.WriteLine("Название коворкинга должно быть от 4 символов");
                                    Console.WriteLine($"Чтобы выйти напишите \"{_ExitCommand}\"");

                                    string coworkingName = Console.ReadLine().Trim();

                                    if (coworkingName.ToUpper() == _ExitCommand.ToString())
                                    {
                                        isValidCoworkingName = true;
                                    }
                                    else if (coworkingName == null || coworkingName.Length < 4)
                                    {
                                        Console.WriteLine("Ошибка: Имя коворкинга меньше 4 символов!");
                                    }
                                    else
                                    {
                                        isValidCoworkingName = true;
                                        targetCity.DeleteCoworking(coworkingName);

                                        Console.WriteLine("Коворкинг успешно удалён!");
                                        Console.WriteLine("Для продолжения нажмите любую кнопку");
                                        Console.ReadKey(_Intercept);
                                    }

                                }
                            }
                            else
                            {
                                Console.WriteLine("В системе не найден город с этим именем!");
                            }
                        }
                    }
                }
                else if (inputKey == ViewAllCoworkingCommand)
                {
                    if (_cities.Count > 0)
                    {
                        foreach (City city in _cities)
                        {
                            bool isListCoworkingNotOver = true;

                            for (int index = 0; isListCoworkingNotOver; index++)
                            {
                                isListCoworkingNotOver = city.GetNameCoworkingAt(index, out string coworkingName);
                                Console.WriteLine(coworkingName);
                            }
                        }

                        Console.WriteLine("Для продолжения нажмите любую кнопку");
                        Console.ReadKey(_Intercept);
                    }
                    else
                    {
                        Console.WriteLine("В системе нет городов!");
                        Console.WriteLine("Для продолжения нажмите любую кнопку");
                        Console.ReadKey(_Intercept);
                    }
                }
                else if (inputKey == _ExitCommand)
                {
                    isManagementCoworking = false;
                }
            }

        }

        private void ManagementFreelancer()
        {
            const char CreateFreelancerCommand = '1';
            const char DeleteFreelancerCommand = '2';
            const char ViewAllFreelancerCommand = '3';
            const char AddSubscriptionCommand = '4';
            const char DeleteSubscriptionCommand = '5';

            bool isManagementFreelancer = true;

            while (isManagementFreelancer)
            {
                Console.Clear();

                Console.WriteLine("--Сеть коворкингов \"ООО КОВОРКИНГ\"--");
                Console.WriteLine("--Управление коворкингами--");
                Console.WriteLine($"{CreateFreelancerCommand}. Создать фрилансера в систему");
                Console.WriteLine($"{DeleteFreelancerCommand}. Удалить фрилансера");
                Console.WriteLine($"{ViewAllFreelancerCommand}. Отобразить всех фрилансеров");
                Console.WriteLine($"{AddSubscriptionCommand}. Добавить абонемент фрилансеру");
                Console.WriteLine($"{DeleteSubscriptionCommand}. Удалить абонемент фрилансеру");
                Console.WriteLine($"{_ExitCommand}. Выход");
                Console.WriteLine("(Для выбора пункта меню, нажмите на соответсвующию кнопку)");

                char inputKey = Console.ReadKey(_Intercept).KeyChar;

                if (inputKey == CreateFreelancerCommand)
                {
                    bool isValidFreelancerName = false;

                    Console.WriteLine("\n Введите имя фрилансера");
                    Console.WriteLine("Имя должно быть от 3 символов");
                    Console.WriteLine($"Чтобы выйти напишите \"{_ExitCommand}\"");

                    while (isValidFreelancerName == false)
                    {
                        string freelancerName = Console.ReadLine().Trim();

                        if (freelancerName.ToUpper() == _ExitCommand.ToString())
                        {
                            isValidFreelancerName = true;
                        }
                        else if (freelancerName == null || freelancerName.Length < 3)
                        {
                            Console.WriteLine("Ошибка: Имя меньше 3 символов!");
                        }
                        else
                        {
                            isValidFreelancerName = true;
                            Freelancer freelancer = new Freelancer(freelancerName);
                            _freelancers.Add(freelancer);

                            Console.WriteLine("Фрилансер успешно создан!");
                            Console.WriteLine("Для продолжения нажмите любую кнопку");
                            Console.ReadKey(_Intercept);
                        }
                    }
                }
                else if (inputKey == DeleteFreelancerCommand)
                {
                    bool isValidFreelancerName = false;

                    Console.WriteLine("\n Введите имя фрилансера для удаления");
                    Console.WriteLine("Имя должно быть от 3 символов");
                    Console.WriteLine($"Чтобы выйти напишите \"{_ExitCommand}\"");

                    while (isValidFreelancerName == false)
                    {
                        string freelancerName = Console.ReadLine().Trim();

                        if (freelancerName.ToUpper() == _ExitCommand.ToString())
                        {
                            isValidFreelancerName = true;
                        }
                        else if (freelancerName == null || freelancerName.Length < 3)
                        {
                            Console.WriteLine("Ошибка: Имя меньше 3 символов!");
                        }
                        else
                        {
                            Freelancer targetFrelancer = null;

                            foreach (Freelancer freelancer in _freelancers)
                            {
                                if (freelancer.GetName() == freelancerName)
                                {
                                    targetFrelancer = freelancer;
                                }
                            }

                            bool isListCoworkingNotOver = true;

                            if (targetFrelancer == null)
                            {
                                Console.WriteLine("Фрилансер с этим именем не найден в системе!");
                            }
                            else
                            {
                                foreach (City city in _cities)
                                {
                                    city.DeleteFrelancerFromAllCoworking(targetFrelancer.GetName());
                                }
                                _freelancers.Remove(targetFrelancer);
                                isValidFreelancerName = true;

                                Console.WriteLine("Фрилансер успешно удалён!");
                                Console.WriteLine("Для продолжения нажмите любую кнопку");
                                Console.ReadKey(_Intercept);
                            }
                        }
                    }
                }
                else if (inputKey == ViewAllFreelancerCommand)
                {
                    if (_freelancers.Count > 0)
                    {
                        foreach (Freelancer freelancer in _freelancers)
                        {
                            string freelancerName = freelancer.GetName();
                            Console.WriteLine(freelancerName);
                        }

                        Console.WriteLine("Для продолжения нажмите любую кнопку");
                        Console.ReadKey(_Intercept);
                    }
                    else
                    {
                        Console.WriteLine("В системе нет фрилансеров!");
                        Console.WriteLine("Для продолжения нажмите любую кнопку");
                        Console.ReadKey(_Intercept);
                    }
                }
                else if (inputKey == AddSubscriptionCommand)
                {
                    bool isValidCityName = false;

                    Console.WriteLine("\n Введите название города для добавленния абоннемента");
                    Console.WriteLine("Название города должно быть от 4 символов");
                    Console.WriteLine($"Чтобы выйти напишите \"{_ExitCommand}\"");

                    while (isValidCityName == false)
                    {
                        string cityName = Console.ReadLine().Trim();

                        if (cityName.ToUpper() == _ExitCommand.ToString())
                        {
                            isValidCityName = true;
                        }
                        else if (cityName == null || cityName.Length < 4)
                        {
                            Console.WriteLine("Ошибка: Имя города меньше 4 символов!");
                        }
                        else
                        {
                            City targetCity = null;

                            foreach (City city in _cities)
                            {
                                if (city.GetName() == cityName)
                                {
                                    targetCity = city;
                                }
                            }

                            if (targetCity != null)
                            {
                                isValidCityName = true;
                                bool isValidCoworkingName = false;

                                while (isValidCoworkingName == false)
                                {
                                    Console.WriteLine("Введите название коворкинга");
                                    Console.WriteLine("Название коворкинга должно быть от 4 символов");
                                    Console.WriteLine($"Чтобы выйти напишите \"{_ExitCommand}\"");

                                    string coworkingName = Console.ReadLine().Trim();

                                    if (coworkingName.ToUpper() == _ExitCommand.ToString())
                                    {
                                        isValidCoworkingName = true;
                                    }
                                    else if (coworkingName == null || coworkingName.Length < 4)
                                    {
                                        Console.WriteLine("Ошибка: Имя коворкинга меньше 4 символов!");
                                    }
                                    else
                                    {
                                        Console.WriteLine("Введите имя фрилансера");
                                        Console.WriteLine("Имя должно быть от 3 символов");
                                        Console.WriteLine($"Чтобы выйти напишите \"{_ExitCommand}\"");

                                        bool isValidFreelancerName = false;

                                        while (isValidFreelancerName == false)
                                        {
                                            string freelancerName = Console.ReadLine().Trim();

                                            if (freelancerName.ToUpper() == _ExitCommand.ToString())
                                            {
                                                isValidFreelancerName = true;
                                            }
                                            else if (freelancerName == null || freelancerName.Length < 3)
                                            {
                                                Console.WriteLine("Ошибка: Имя меньше 3 символов!");
                                            }
                                            else
                                            {
                                                Freelancer targetFreelancer = null;

                                                foreach (Freelancer freelancer in _freelancers)
                                                {
                                                    if (freelancer.GetName() == freelancerName)
                                                    {
                                                        targetFreelancer = freelancer;
                                                    }
                                                }

                                                if (targetFreelancer != null)
                                                {
                                                    bool isSubscription = targetCity.AddFreelancerToCoworking(coworkingName, targetFreelancer);

                                                    if (isSubscription)
                                                    {
                                                        isValidCoworkingName = true;
                                                        isValidFreelancerName = true;

                                                        Console.WriteLine("Абонемент успешно добавлен!");
                                                        Console.WriteLine("Для продолжения нажмите любую кнопку");
                                                        Console.ReadKey(_Intercept);
                                                    }
                                                    else
                                                    {
                                                        isValidFreelancerName = true;
                                                        Console.WriteLine("Ошибка: Такого каворкинга не существует");
                                                    }
                                                }
                                                else
                                                {
                                                    Console.WriteLine("Фрилансера с этим именем не существует");
                                                }
                                            }
                                        }
                                    }

                                }
                            }
                            else
                            {
                                Console.WriteLine("В системе не найден город с этим именем!");
                            }
                        }
                    }
                }
                else if (inputKey == DeleteSubscriptionCommand)
                {
                    bool isValidCityName = false;

                    Console.WriteLine("\n Введите название города для удаления абоннемента");
                    Console.WriteLine("Название города должно быть от 4 символов");
                    Console.WriteLine($"Чтобы выйти напишите \"{_ExitCommand}\"");

                    while (isValidCityName == false)
                    {
                        string cityName = Console.ReadLine().Trim();

                        if (cityName.ToUpper() == _ExitCommand.ToString())
                        {
                            isValidCityName = true;
                        }
                        else if (cityName == null || cityName.Length < 4)
                        {
                            Console.WriteLine("Ошибка: Имя города меньше 4 символов!");
                        }
                        else
                        {
                            City targetCity = null;

                            foreach (City city in _cities)
                            {
                                if (city.GetName() == cityName)
                                {
                                    targetCity = city;
                                }
                            }

                            if (targetCity != null)
                            {
                                isValidCityName = true;
                                bool isValidCoworkingName = false;

                                while (isValidCoworkingName == false)
                                {
                                    Console.WriteLine("Введите название коворкинга");
                                    Console.WriteLine("Название коворкинга должно быть от 4 символов");
                                    Console.WriteLine($"Чтобы выйти напишите \"{_ExitCommand}\"");

                                    string coworkingName = Console.ReadLine().Trim();

                                    if (coworkingName.ToUpper() == _ExitCommand.ToString())
                                    {
                                        isValidCoworkingName = true;
                                    }
                                    else if (coworkingName == null || coworkingName.Length < 4)
                                    {
                                        Console.WriteLine("Ошибка: Имя коворкинга меньше 4 символов!");
                                    }
                                    else
                                    {
                                        Console.WriteLine("Введите имя фрилансера");
                                        Console.WriteLine("Имя должно быть от 3 символов");
                                        Console.WriteLine($"Чтобы выйти напишите \"{_ExitCommand}\"");

                                        bool isValidFreelancerName = false;

                                        while (isValidFreelancerName == false)
                                        {
                                            string freelancerName = Console.ReadLine().Trim();

                                            if (freelancerName.ToUpper() == _ExitCommand.ToString())
                                            {
                                                isValidFreelancerName = true;
                                            }
                                            else if (freelancerName == null || freelancerName.Length < 3)
                                            {
                                                Console.WriteLine("Ошибка: Имя меньше 3 символов!");
                                            }
                                            else
                                            {
                                                bool isSubscription = targetCity.DeleteFrelancerFromCoworking(coworkingName, freelancerName);

                                                if (isSubscription)
                                                {
                                                    isValidCoworkingName = true;
                                                    isValidFreelancerName = true;

                                                    Console.WriteLine("Абонемент успешно удалён!");
                                                    Console.WriteLine("Для продолжения нажмите любую кнопку");
                                                    Console.ReadKey(_Intercept);
                                                }
                                                else
                                                {
                                                    isValidFreelancerName = true;
                                                    Console.WriteLine("Ошибка: Такого каворкинга не существует");
                                                }
                                            }
                                        }
                                    }

                                }
                            }
                            else
                            {
                                Console.WriteLine("В системе не найден город с этим именем!");
                            }
                        }
                    }
                }
                else if (inputKey == _ExitCommand)
                {
                    isManagementFreelancer = false;
                }
            }
        }
    }
}