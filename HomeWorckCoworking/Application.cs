using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorckCoworking
{
    public class Application
    {
        public void Run()
        {

        }

        private char MainMenu()
        {
            bool isValidInputKey = false;
            const char managementCityCommand = '1';
            const char managementCoworkingCommand = '2';
            const char managementFreelancerCommand = '3';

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
    }
}
