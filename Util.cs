using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagmentSystem
{
    public class Util
    {
        public static void MenuStart(){
            Console.WriteLine("1. User elave et");
            Console.WriteLine("2. User axtar Id gore");
            Console.WriteLine("3. Butun userleri goster");
            Console.WriteLine("4. User silin");
            Console.WriteLine("0. Proqram cix");
        }

        public static void RunMenu(UserService userService)
        {

            bool looop = false;
            while (!looop) 
            {
                MenuStart();
                Console.Write("Menudan secim edin: ");
                int num = int.Parse(Console.ReadLine());

                switch (num)
                {
                    case 1:
                        AddUser(userService);
                        break;

                    case 2:
                        GetById(userService);
                        break;
                    case 3:
                        userService.GetAllUser();
                        break;
                    case 4:
                        DeleteUser(userService);
                        break;
                    case 0: 
                        looop = true;
                        Console.WriteLine("Proqram basa catdi");
                        break;
                    default:
                        Console.WriteLine("Yalnis secim , bir daha cehd edin.");
                        break;
                }



            }
        }

        private static void AddUser(UserService userService) 
        {
            Console.Write("Id: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Name: ");
            string name = Console.ReadLine();

            Console.Write("Email: ");
            string email = Console.ReadLine();

            Console.Write("Password: ");
            string password = Console.ReadLine();

            Console.Write("Age: ");
            int age = int.Parse(Console.ReadLine());

            User newUser = new User(id, name, email, password, age);
            userService.CreateUser(newUser);
        }

        private static void GetById(UserService userService)
        {
            Console.Write("Axtardiqiniz user id dagil et: ");
            int id = int.Parse(Console.ReadLine());
            userService.GetUserById(id);
        }

        private static void DeleteUser(UserService userService) 
        {
            Console.Write("Silinecek user sec: ");
            int id = int.Parse(Console.ReadLine());
            userService.DeleteUser(id);
        }

       
    }
}
