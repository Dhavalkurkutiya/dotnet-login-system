using System;
using System.Data.SqlClient;
using AuthApp.Models;
using AuthApp.Services;
using AuthApp.Data;


class Program
{
    static void Main()
    {
        // Initialize database and tables
        DatabaseInitializer.Initialize();

        AuthService auth = new AuthService();

        Console.Write("1. Register\n2. Login\nChoose an option: ");
        
        
        int choice = int.Parse(Console.ReadLine());

        if(choice == 1) 
        {
            User user = new User();
            Console.WriteLine("Username: ");
            user.username = Console.ReadLine();

            Console.WriteLine("Password: ");
            user.password = Console.ReadLine();

            user.role = "user";

            auth.Register(user);
            Console.WriteLine("User Registered Successfully");

        }
        else if (choice == 2)
        {
            Console.WriteLine("Username: ");
            string u  = Console.ReadLine();
            
            Console.WriteLine("Password: ");
            string p = Console.ReadLine();

            bool success = auth.Login(u, p);

            if(success)
            {
                Console.WriteLine("Login Successful");
            }
            else
            {
                Console.WriteLine("Login Failed");
            }
        }
    }
}
