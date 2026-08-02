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
        private const char ExitCommand = 'E';

        public void Run()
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

        }

        private void ManagementCoworking()
        {

        }

        private void ManagementFreelancer()
        {

        }
    }
}
