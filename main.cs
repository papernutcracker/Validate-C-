using System;
using System.Text.RegularExpressions;

public interface IValidator
{
    bool Validate(string data);
}

public class PasswordValidator : IValidator
{
    public bool Validate(string data)
    {
        if (string.IsNullOrWhiteSpace(data)) 
            return false;

        if (data.Length < 8) 
            return false;

        if (!Regex.IsMatch(data, @"\d")) 
            return false;

        if (!Regex.IsMatch(data, @"[A-Z]")) 
            return false;

        return true;
    }
}
public class EmailValidator : IValidator
{
    public bool Validate(string data)
    {
        if (string.IsNullOrWhiteSpace(data)) return false;

        string emailPattern = @"^[a-zA-Z0-9_.+-]+@[a-zA-Z0-9-]+\.[a-zA-Z0-9-.]+$";
        return Regex.IsMatch(data, emailPattern);
    }
}

public class Program
{
    public static void Main()
    {
        IValidator emailValidator = new EmailValidator();
        IValidator passwordValidator = new PasswordValidator();

        Console.WriteLine("=== New User Registration ===\n");

        string userInputEmail = "";
        bool isEmailValid = false;

        while (!isEmailValid)
        {
            Console.Write("Enter your email address (Latin letters only): ");
            userInputEmail = Console.ReadLine();

            if (emailValidator.Validate(userInputEmail))
            {
                Console.WriteLine("Success: Email format is correct.");
                isEmailValid = true;
            }
            else
            {
                Console.WriteLine("Error: Invalid email format or non-Latin characters used. Please try again.\n\n");
            }
        }

        string userInputPassword = "";
        bool isPasswordValid = false;

        while (!isPasswordValid)
        {
            Console.Write("Enter your password (min. 8 characters, 1 digit, 1 uppercase letter): ");
            userInputPassword = Console.ReadLine();

            if (passwordValidator.Validate(userInputPassword))
            {
                Console.WriteLine("Success: Password is strong and valid.");
                isPasswordValid = true;
            }
            else
            {
                Console.WriteLine("Error: Password does not meet security requirements. Please try again.\n");
            }
        }

        Console.WriteLine("\n=== Registration Complete ===");
        Console.WriteLine($"Your Email: {userInputEmail}");
        Console.WriteLine($"Your Password: {userInputPassword}");

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}
