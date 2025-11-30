namespace OOP_CRUD_Operation
{
    internal class Program
    {
       
        static void Main(string[] args)
        {
            List<User> users = new List<User>();
            UserService service = new UserService();

            while (true)
            {
                Console.WriteLine("\n===== MENU =====");
                Console.WriteLine("1- Add User");
                Console.WriteLine("2- Update User");
                Console.WriteLine("3- Delete User");
                Console.WriteLine("4- Print All Users");
                Console.WriteLine("5- Exit");
                Console.Write("Choose: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": service.AddUser(users); break;
                    case "2": service.UpdateUser(users); break;
                    case "3": service.DeleteUser(users); break;
                    case "4": service.PrintAllUsers(users); break;
                    case "5": return;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }
    }
}
