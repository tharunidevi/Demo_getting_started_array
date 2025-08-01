using System;
using System.Collections.Generic;  
using System.Data.Common;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Demo_getting_started_array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("step by step implementation of Arrays in C#");
            //S1: Declare an array
            //s2: Initalize an array
            //s3: Access array ele with for loop and foreach loop
            // s4: Standard operations on array like sorting, searching,
            //s6: Jagged array in C#
            //s7: What are different limitations 

            string[] names = new string[5];
            names[0] = "john";
            names[1] = "Jane";
            names[2] = "Doe";
            names[3] = "Alice";
            names[4] = "Bob";
            Console.WriteLine("Accessing array ele using foreach loop");
            foreach (string name in names)  //read only loop
            {
                Console.WriteLine(name);
            }
            Console.WriteLine("Accessing array ele using loop");
            for (int i = 0; i < names.Length; i++)
            {
                Console.WriteLine($"elements at index {i} {names[i]}");
            }
            double[] salaries = new double[] { 5000.0, 6000.0, 450, 700, 5500 };
            Console.WriteLine("Salaries before sorting");
            foreach (double salary in salaries)
            {
                Console.WriteLine(salary);
            }
            Array.Sort(salaries);
            Console.WriteLine("Salaries after sorting");
            foreach (double salary in salaries)
            {
                Console.WriteLine(salary);
            }

            string searchName = "Alice";
            int index = Array.IndexOf(salaries, searchName);
        }
    }

    //As a developer we need to work on seat booking system, we can use array to store the seat numbers and their availability status.
    //thre are 50 rows and 10 columns of seats in the theatre, we can use a 2D array to represent the seating arrangement.
    //intially all seats are avialble, when a user books a seat it shul dbe marked as booked.
    //We need to create a logic for displaying the seating arrangement , allowing users to book seats, and displaying the booked seats.
    //Creating a 2D array to represent the seating arrangement
    // Step 1: Declare a 2D array for seating arrangement with rows and columns
    //Step 2: Initialize the 2D array with seat numbers and availability status
    //Step 3: Display the seating arrangement after initialization and before booking
    //Step 4: Allow users to book seats by selecting a seat number
    //Step 5: Display the seating arrangement after booking

}