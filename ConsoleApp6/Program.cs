namespace ConsoleApp6
{
    public class Program
    {
        static ServerConnection server = new ServerConnection("http://localhost:3000");
        static void Main(string[] args)
        {
            while (true)
            {
                MenuHandler();
            }
        }


        static void MenuHandler()
        {
            PrintMenu();
            int num = ValidateNumber(1, 4);
            SwitchMenu(num);
            Console.ReadKey();
        }

        static void PrintMenu()
        {
            Console.Clear();
            Console.WriteLine("[1] - Adatok listázása\n");
            Console.WriteLine("[2] - Adat létrehozása\n");
            Console.WriteLine("[3] - Adat törlése\n");
            Console.WriteLine("[4] - Kilépés\n");
        }

        static int ValidateNumber(int min = int.MinValue, int max = int.MaxValue)
        {
            Console.WriteLine("Kérem adjon meg egy számot: ");
            string line = Console.ReadLine().Trim(' ', ',', '.');
            int result = 0;
            if (int.TryParse(line, out result))
            {
                if (result <= max && result >= min)
                {
                    return result;
                }
                else
                {
                    Console.WriteLine("A szám nem a megadott határértéken belül van!");
                }
            }
            else
            {
                Console.WriteLine("Nem szám lett megadva!");
            }
            result = ValidateNumber(min, max);
            return result;
        }

        static void SwitchMenu(int num)
        {
            switch (num)
            {
                case 1:
                    Function1();
                    break;
                case 2:
                    Function2();
                    break;
                case 3:
                    Function3();
                    break;
                case 4:
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Nincs ilyen menüpont!");
                    break;
            }
        }

        static async Task LoadBrands()
        {
            server.brands = await server.GetBrands();
        }

        static async Task LoadCars()
        {
            server.cars = await server.GetCars();
        }

        static async Task LoadOwners()
        {
            server.owners = await server.GetOwners();
        }

        static async void Function1()
        {
            Console.Clear();
            Console.WriteLine("[1] - Brands | [2] - Cars | [3] - Owners | [0] - Vissza");
            int choice = ValidateNumber(0, 3);
            switch (choice)
            {
                case 0:
                    MenuHandler();
                    break;
                case 1:
                    await LoadBrands();
                    Function1Write(server.brands);
                    break;
                case 2:
                    await LoadCars();
                    Function1Write(server.cars);
                    break;
                case 3:
                    await LoadOwners();
                    Function1Write(server.owners);
                    break;
                default:
                    break;
            }
        }

        static void Function1Write<T>(List<T> list)
        {
            foreach (var item in list)
            {
                Console.WriteLine(item);
            }
        }

        static void Function2()
        {
            Console.Clear();
            Console.WriteLine("[1] - Brands | [2] - Cars | [3] - Owners | [0] - Vissza");
            int choice = ValidateNumber(0, 3);
            switch (choice)
            {
                case 0:
                    MenuHandler();
                    break;
                case 1:
                    CreateBrand();
                    break;
                case 2:
                    CreateCar();
                    break;
                case 3:
                    CreateOwner();
                    break;
                default:
                    break;
            }
        }

        static void CreateBrand()
        {
            Console.Write("Név: ");
            string name = Console.ReadLine().Trim();
            Console.Write("Kezdési év, ");
            int startYear = ValidateNumber(1800, DateTime.Now.Year);
            Console.Write("Ország: ");
            string country = Console.ReadLine().Trim();
            Console.Write("Gyártási év, ");
            int makeYear = ValidateNumber(1800, DateTime.Now.Year);

            server.PostBrand(name, startYear, country, makeYear);
            Console.WriteLine("Sikeres hozzáadás!");
        }

        static void CreateCar()
        {
            Console.Write("Brand id, ");
            int brandID = ValidateNumber(0, 5000);
            Console.Write("Modell: ");
            string model = Console.ReadLine().Trim();
            Console.Write("Teljesítmény: ");
            string performance = Console.ReadLine().Trim();
            Console.Write("Gyártási év, ");
            int makeYear = ValidateNumber(1800, DateTime.Now.Year);
            Console.Write("Kerék méret, ");
            int wheelSize = ValidateNumber(0, 1000);
            server.PostCar(brandID, model, performance, makeYear, wheelSize);
            Console.WriteLine("Sikeres hozzáadás!");
        }

        static void CreateOwner()
        {
            Console.Write("Kocsi id, ");
            int carID = ValidateNumber(0, 5000);
            Console.Write("Név: ");
            string name = Console.ReadLine().Trim();
            Console.Write("Cím: ");
            string address = Console.ReadLine().Trim();
            Console.Write("Születési év, ");
            int birthYear = ValidateNumber(1800, DateTime.Now.Year);
            server.PostOwner(carID, name, address, birthYear);
            Console.WriteLine("Sikeres hozzáadás!");
        }

        static void Function3()
        {
            Console.Clear();
            Console.WriteLine("[1] - Brands | [2] - Cars | [3] - Owners | [0] - Vissza");
            int choice = ValidateNumber(0, 3);
            switch (choice)
            {
                case 0:
                    MenuHandler();
                    break;
                case 1:
                    Function3Delete(server.brands);
                    break;
                case 2:
                    Function3Delete(server.cars);
                    break;
                case 3:
                    Function3Delete(server.owners);
                    break;
                default:
                    break;
            }
        }

        static async Task Function3Delete<T>(List<T> list)
        {
            Console.Clear();
            Function1Write(list);
            int id = ValidateNumber(0, 5000);
            if (id == 0)
            {
                MenuHandler();
            }

            await server.DeleteItem<T>(id);
            Console.WriteLine("Sikeres törlés!");
        }
    }
}
