using System;

namespace PasswordCheckApp
{
    public class PasswordComplexityException : Exception
    {
        public PasswordComplexityException(string message) : base(message)
        {
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write("Enter your password: ");
                string password = Console.ReadLine();

                if (password.Length < 8)
                {
                    throw new PasswordComplexityException("Password must be at least 8 characters long.");
                }

                Console.WriteLine("Password accepted.");
            }
            catch (PasswordComplexityException ex)
            {
                Console.WriteLine($"Password Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Password check complete.");
            }
        }
    }
}