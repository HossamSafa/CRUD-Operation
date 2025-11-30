using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_CRUD_Operation
{
    internal class UserService
    {
        public void AddUser(List<User> users)
        {
            Console.WriteLine("\n==== ADD USER ====");

            Console.Write("Enter Name: ");
            string name = Console.ReadLine();

            if (!ValidationHelper.IsRequired(name))
            {
                Console.WriteLine("Name is required.");
                return;
            }

            Console.Write("Enter Email: ");
            string email = Console.ReadLine();

            if (!ValidationHelper.IsValidEmail(email))
            {
                Console.WriteLine("Invalid email format.");
                return;
            }

            Console.Write("Enter Phone Number: ");
            string phone = Console.ReadLine();

            if (!ValidationHelper.IsValidPhone(phone))
            {
                Console.WriteLine("Phone number must be digits only (Egyptian Number).");
                return;
            }

            if (users.Any(u => u.PhoneNumber == phone))
            {
                Console.WriteLine("User with this phone number already exists.");
                return;
            }

            users.Add(new User
            {
                Name = name,
                Email = email,
                PhoneNumber = phone
            });

            Console.WriteLine("User added successfully!");
        }

        public void UpdateUser(List<User> users)
        {
            Console.WriteLine("\n==== UPDATE USER ====");

            Console.Write("Enter Phone Number of user to update: ");
            string phone = Console.ReadLine();

            User user = users.FirstOrDefault(u => u.PhoneNumber == phone);

            if (user == null)
            {
                Console.WriteLine("User not found.");
                return;
            }

            Console.WriteLine("1-Edit Name");
            Console.WriteLine("2-Edit Email");
            Console.WriteLine("3-Edit Phone");
            Console.Write("Choose: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Enter New Name: ");
                    string name = Console.ReadLine();
                    if (ValidationHelper.IsRequired(name))
                    {
                        user.Name = name;
                        Console.WriteLine("Name updated.");
                    }
                    else
                        Console.WriteLine("Name is required.");
                    break;

                case "2":
                    Console.Write("Enter New Email: ");
                    string email = Console.ReadLine();
                    if (ValidationHelper.IsValidEmail(email))
                    {
                        user.Email = email;
                        Console.WriteLine("Email updated.");
                    }
                    else
                        Console.WriteLine("Invalid email.");
                    break;

                case "3":
                    Console.Write("Enter New Phone: ");
                    string newPhone = Console.ReadLine();
                    if (!ValidationHelper.IsValidPhone(newPhone))
                    {
                        Console.WriteLine("Invalid phone format.");
                        return;
                    }

                    if (users.Any(u => u.PhoneNumber == newPhone))
                    {
                        Console.WriteLine("Phone already exists.");
                        return;
                    }

                    user.PhoneNumber = newPhone;
                    Console.WriteLine("Phone updated.");
                    break;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }

        public void DeleteUser(List<User> users)
        {
            Console.WriteLine("\n==== DELETE USER ====");
            Console.Write("Enter Phone Number to delete: ");
            string phone = Console.ReadLine();

            User user = users.FirstOrDefault(u => u.PhoneNumber == phone);

            if (user != null)
            {
                users.Remove(user);
                Console.WriteLine($"User '{user.Name}' deleted.");
            }
            else
            {
                Console.WriteLine("User not found.");
            }
        }

        public void PrintAllUsers(List<User> users)
        {
            Console.WriteLine("\n==== ALL USERS ====");

            if (users.Count == 0)
            {
                Console.WriteLine("No users found.");
                return;
            }

            int counter = 1;

            foreach (var user in users)
            {
                Console.WriteLine($"User {counter}");
                Console.WriteLine($"Name: {user.Name}");
                Console.WriteLine($"Email: {user.Email}");
                Console.WriteLine($"Phone: {user.PhoneNumber}");
                Console.WriteLine("----------------------");
                counter++;
            }
        }
    }
}
