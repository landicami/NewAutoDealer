using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewAutoDealer
{
    internal class Car
    {
        private string make; // Brand of the car
        private string model; // Model of the car   
        private int year; // Year of manufacture
        private double price; // Price of the car
        private bool isUsed; // Indicates if the car is used or new
        //methods
        // handling input, calculations, and displaying information

        public void Start()
        {
            ReadMake();
            ReadModel();
            ReadYear();
            ReadPrice();
            ReadIsUsed();
            DisplayInfo();
        }
        public void ReadMake()
        {
            Console.Write("Enter the car make (brand): ");
            make = Console.ReadLine();
        }

        public void ReadModel()
        {
            Console.Write("Enter the car model: ");
            model = Console.ReadLine();
        }
        public void ReadYear()
        {
            Console.Write("Enter the car year of manufacture: ");
            year = int.Parse(Console.ReadLine());
        }
        public void ReadPrice()
        {
            Console.Write("Enter the car price: ");
            price = double.Parse(Console.ReadLine());
        }
        public void ReadIsUsed()
        {
            Console.Write("Is the car used? (yes/no): ");
            string input = Console.ReadLine().ToLower();
            isUsed = (input == "yes" || input == "y");
        }
        public void DisplayInfo()
        {
            Console.WriteLine("\nCar Information:");
            Console.WriteLine($"Make: {make}");
            Console.WriteLine($"Model: {model}");
            Console.WriteLine($"Year: {year}");
            Console.WriteLine($"Price: ${price}");
            Console.WriteLine($"Condition: {(isUsed ? "Used" : "New")}");
        }


    }
}
