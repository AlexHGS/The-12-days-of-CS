

using System.Threading.Channels;

namespace TwelveDaysTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] gifts = { "Partridge in a Pear Tree", "Turtle Doves", "French Hens", "Calling Birds", "Gold Rings", "Geese a-laying", "Swans a-swimming", "Maids a-milking", "Ladies Dancing", "Lords a-leaping", "Pipers Piping", "Drummers Drumming" };
            Console.WriteLine("Pick a day of Christmas between 1-12");
            int day = Convert.ToInt32(Console.ReadLine());
            if (day == 1)
            {
                Console.WriteLine($"On the {day}st day of Christmas my True Love sent to me {day} {gifts[day - 1]}");
            }
            else if (day == 2)
            {
                Console.WriteLine($"On the {day}nd day of Christmas my True Love sent to me {day} {gifts[day - 1]}");
                Console.WriteLine($"And a {gifts[day - 2]}");
            }
            else if (day == 3)
            {
                Console.WriteLine($"On the {day}rd day of Christmas my True Love sent to me {day} {gifts[day - 1]},");
                Console.WriteLine($"{day - 1} {gifts[day - 2]},");
                Console.WriteLine($"And a {gifts[day - 3]}");
            }
            else
            {
                Console.WriteLine($"On the {day}th day of Christmas my True Love sent to me {day} {gifts[day - 1]},");
                for (int i = day + 1; i < day + day - 1; i++)
                {
                    Console.WriteLine($"{day + day - i} {gifts[day + day - i - 1]}");
                }
                Console.WriteLine("And a Partridge in a Pear Tree");
            }
            for (int i = 1; i < 13; i++)
            {
                int rnd = Random
                Console.WriteLine($"On which day is {gifts[i - (1-10)]} given?");
                int noDay = Convert.ToInt32(Console.ReadLine());
                if (noDay == day)
                {
                    Console.WriteLine("Correct"); 
                }

            }
                

            }

            }
           
                        
                            
                        
            


            //For a given input n, output the gift given on that day
            //For a given input n, output all the gifts for a given day
            //E.g.
            //on the 3rd day of Christmas my true love sent to me
            //3 French Hens
            //2 Turtle Doves
            //And a partridge in a pear tree
            //Create the full lyrics from the 1st day to the 12th and output them on screen


            // Extension
            //Create a game so that the program asks the user which day a given gift is from and keep going until all the correct presents have been guessed
            //Create a scoring system so that if the person guesses all right first time, they get a perfect score, but it penalises them each time they get a guess wrong
            //Adapt your program so that the user has a choice at the start of which task they would like to do


        }
    

