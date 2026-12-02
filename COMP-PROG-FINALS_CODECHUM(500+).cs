using System;
using System.Linq; // // allows us to use LINQ methods like .Max() and .Min() to easily find the highest and lowest temperatures in our array without using loops.

class Program
{
    static void Main()
    {
        // MAIN MENU
        Console.WriteLine("======================================================");
        Console.WriteLine("           CLIMA: WEEKLY TEMPERATURE ANALYZER");
        Console.WriteLine("======================================================");
        Console.WriteLine("[1] Start Temperature Computation");
        Console.WriteLine("[2] Exit Program");
        Console.Write("Enter your choice: ");

        int choice;

        while (!int.TryParse(Console.ReadLine(), out choice) || (choice != 1 && choice != 2))
        // We used int.TryParse() and a while loop to make sure the user enters a valid menu choice.
        // TryParse() checks if the user's input is valid and helps prevent the program from crashing due to incorrect input.
        {
            Console.Write("Invalid choice! Enter 1 or 2: ");
        }

        if (choice == 2)
        {
            Console.WriteLine("Program exited.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine("Please enter the temperature for each day of the week:");
        Console.WriteLine("======================================================");

        // INPUT VALIDATION FOR TEMPERATURES
        // We created a method called GetValidTemperature() to check the temperature inputs. This helps us reuse the same validation code for all seven days without repeating the entire validation process
        double mon = GetValidTemperature("Monday");

        double tues = GetValidTemperature("Tuesday");

        double wed = GetValidTemperature("Wednesday");

        double thurs = GetValidTemperature("Thursday");

        double fri = GetValidTemperature("Friday");

        double sat = GetValidTemperature("Saturday");

        double sun = GetValidTemperature("Sunday");

        double[] temperatures = { mon, tues, wed, thurs, fri, sat, sun };

        string[] days = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };

        Console.WriteLine();
        Console.WriteLine("======================================================");
        Console.WriteLine();
        Console.WriteLine("Monday: " + mon + "°C");
        Console.WriteLine("Tuesday: " + tues + "°C");
        Console.WriteLine("Wednesday: " + wed + "°C");
        Console.WriteLine("Thursday: " + thurs + "°C");
        Console.WriteLine("Friday: " + fri + "°C");
        Console.WriteLine("Saturday: " + sat + "°C");
        Console.WriteLine("Sunday: " + sun + "°C");

        Console.WriteLine();
        Console.WriteLine("======================================================");

        // INPUT VALIDATION FOR DISPLAY UNIT
        Console.Write("Which temperature unit would you like to convert to? (C/F/K): ");
        string unit = Console.ReadLine().ToLower().Trim(); // used .Trim so that the program accepts the input even if the user accidentally adds spaces

        while (unit != "c" && unit != "f" && unit != "k")
        {
            Console.Write("Invalid unit! Please enter C, F, or K: ");
            unit = Console.ReadLine().ToLower().Trim();
        }

        if (unit == "c")
        {
            Console.WriteLine("Showing the temperatures in Celsius.");
            Console.WriteLine("The temperatures in Celsius are:");
            {
                Console.WriteLine("monday: " + mon + "°C");
                Console.WriteLine("tuesday: " + tues + "°C");
                Console.WriteLine("wednesday: " + wed + "°C");
                Console.WriteLine("thursday: " + thurs + "°C");
                Console.WriteLine("friday: " + fri + "°C");
                Console.WriteLine("saturday: " + sat + "°C");
                Console.WriteLine("sunday: " + sun + "°C");
            }
        }
        else if (unit == "f")
        {
            Console.WriteLine("Showing the temperatures in Fahrenheit.");
            Console.WriteLine("The temperatures in Fahrenheit are:");
            {
                double monf = (mon * 9 / 5) + 32;
                double tuesf = (tues * 9 / 5) + 32;
                double wedf = (wed * 9 / 5) + 32;
                double thursf = (thurs * 9 / 5) + 32;
                double frif = (fri * 9 / 5) + 32;
                double satf = (sat * 9 / 5) + 32;
                double sunf = (sun * 9 / 5) + 32;
                Console.WriteLine("Monday: " + monf + "°F");
                Console.WriteLine("Tuesday: " + tuesf + "°F");
                Console.WriteLine("Wednesday: " + wedf + "°F");
                Console.WriteLine("Thursday: " + thursf + "°F");
                Console.WriteLine("Friday: " + frif + "°F");
                Console.WriteLine("Saturday: " + satf + "°F");
                Console.WriteLine("Sunday: " + sunf + "°F");
            }
        }
        else if (unit == "k")
        {
            Console.WriteLine("Showing the temperatures in Kelvin.");
            Console.WriteLine();
            Console.WriteLine("The temperatures in Kelvin are:");
            {
                double monk = mon + 273.15;
                double tuesk = tues + 273.15;
                double wedk = wed + 273.15;
                double thursk = thurs + 273.15;
                double frik = fri + 273.15;
                double satk = sat + 273.15;
                double sunk = sun + 273.15;
                Console.WriteLine("Monday: " + monk + " K");
                Console.WriteLine("Tuesday: " + tuesk + " K");
                Console.WriteLine("Wednesday: " + wedk + " K");
                Console.WriteLine("Thursday: " + thursk + " K");
                Console.WriteLine("Friday: " + frik + " K");
                Console.WriteLine("Saturday: " + satk + " K");
                Console.WriteLine("Sunday: " + sunk + " K");
            }
        }
        else
        {
            Console.WriteLine("Invalid unit entered. Please enter either Celsius, Fahrenheit, or Kelvin.");
            Console.WriteLine("========================================================================");
        }

        Console.WriteLine();
        Console.WriteLine("======================================================");

        int hotDays = 0;
        int comfortableDays = 0;
        int chillyDays = 0;

        Console.WriteLine("Daily Temperature Report: ");
        Console.WriteLine();

        // Monday
        if (mon >= 30)
        {
            Console.WriteLine("Monday: The weather feels warm or very hot.");
            Console.WriteLine("Best clothes to wear: Sando, cotton shorts, tsinelas, and cap/sunglasses.");
            Console.WriteLine("Best thing to do: Eat halo-halo, stay in the shade, and drink lots of cold water.");
            hotDays++;
            Console.WriteLine();
        }
        else if (mon > 20 && mon < 30)
        {
            Console.WriteLine("Monday: The weather is generally comfortable.");
            Console.WriteLine("Best clothes to wear: Presko cotton t-shirt, maong or shorts, and sneakers or tsinelas.");
            Console.WriteLine("Best thing to do: Go for a walk, play basketball, or tambay outside with friends.");
            comfortableDays++;
            Console.WriteLine();
        }
        else
        {
            Console.WriteLine("Monday: The air feels cool or chilly.");
            Console.WriteLine("Best clothes to wear: Hoodie or jacket, maong or jogging pants, and medyas with sneakers.");
            Console.WriteLine("Best thing to do: Drink hot coffee or tsokolate, eat hot lugaw, and relax indoors.");
            chillyDays++;
            Console.WriteLine();
        }

        // Tuesday
        if (tues >= 30)
        {
            Console.WriteLine("Tuesday: The weather feels warm or very hot.");
            Console.WriteLine("Best clothes to wear: Sando, cotton shorts, tsinelas, and cap/sunglasses.");
            Console.WriteLine("Best thing to do: Eat halo-halo, stay in the shade, and drink lots of cold water.");
            hotDays++;
            Console.WriteLine();
        }
        else if (tues > 20 && tues < 30)
        {
            Console.WriteLine("Tuesday: The weather is generally comfortable.");
            Console.WriteLine("Best clothes to wear: Presko cotton t-shirt, maong or shorts, and sneakers or tsinelas.");
            Console.WriteLine("Best thing to do: Go for a walk, play basketball, or tambay outside with friends.");
            comfortableDays++;
            Console.WriteLine();
        }
        else
        {
            Console.WriteLine("Tuesday: The air feels cool or chilly.");
            Console.WriteLine("Best clothes to wear: Hoodie or jacket, maong or jogging pants, and medyas with sneakers.");
            Console.WriteLine("Best thing to do: Drink hot coffee or tsokolate, eat hot lugaw, and relax indoors.");
            chillyDays++;
            Console.WriteLine();
        }

        // Wednesday
        if (wed >= 30)
        {
            Console.WriteLine("Wednesday: The weather feels warm or very hot.");
            Console.WriteLine("Best clothes to wear: Sando, cotton shorts, tsinelas, and cap/sunglasses.");
            Console.WriteLine("Best thing to do: Eat halo-halo, stay in the shade, and drink lots of cold water.");
            hotDays++;
            Console.WriteLine();
        }
        else if (wed > 20 && wed < 30)
        {
            Console.WriteLine("Wednesday: The weather is generally comfortable.");
            Console.WriteLine("Best clothes to wear: Presko cotton t-shirt, maong or shorts, and sneakers or tsinelas.");
            Console.WriteLine("Best thing to do: Go for a walk, play basketball, or tambay outside with friends.");
            comfortableDays++;
            Console.WriteLine();
        }
        else
        {
            Console.WriteLine("Wednesday: The air feels cool or chilly.");
            Console.WriteLine("Best clothes to wear: Hoodie or jacket, maong or jogging pants, and medyas with sneakers.");
            Console.WriteLine("Best thing to do: Drink hot coffee or tsokolate, eat hot lugaw, and relax indoors.");
            chillyDays++;
            Console.WriteLine();
        }

        // Thursday
        if (thurs >= 30)
        {
            Console.WriteLine("Thursday: The weather feels warm or very hot.");
            Console.WriteLine("Best clothes to wear: Sando, cotton shorts, tsinelas, and cap/sunglasses.");
            Console.WriteLine("Best thing to do: Eat halo-halo, stay in the shade, and drink lots of cold water.");
            hotDays++;
            Console.WriteLine();
        }
        else if (thurs > 20 && thurs < 30)
        {
            Console.WriteLine("Thursday: The weather is generally comfortable.");
            Console.WriteLine("Best clothes to wear: Presko cotton t-shirt, maong or shorts, and sneakers or tsinelas.");
            Console.WriteLine("Best thing to do: Go for a walk, play basketball, or tambay outside with friends.");
            comfortableDays++;
            Console.WriteLine();
        }
        else
        {
            Console.WriteLine("Thursday: The air feels cool or chilly.");
            Console.WriteLine("Best clothes to wear: Hoodie or jacket, maong or jogging pants, and medyas with sneakers.");
            Console.WriteLine("Best thing to do: Drink hot coffee or tsokolate, eat hot lugaw, and relax indoors.");
            chillyDays++;
            Console.WriteLine();
        }

        // Friday
        if (fri >= 30)
        {
            Console.WriteLine("Friday: The weather feels warm or very hot.");
            Console.WriteLine("Best clothes to wear: Sando, cotton shorts, tsinelas, and cap/sunglasses.");
            Console.WriteLine("Best thing to do: Eat halo-halo, stay in the shade, and drink lots of cold water.");
            hotDays++;
            Console.WriteLine();
        }
        else if (fri > 20 && fri < 30)
        {
            Console.WriteLine("Friday: The weather is generally comfortable.");
            Console.WriteLine("Best clothes to wear: Presko cotton t-shirt, maong or shorts, and sneakers or tsinelas.");
            Console.WriteLine("Best thing to do: Go for a walk, play basketball, or tambay outside with friends.");
            comfortableDays++;
            Console.WriteLine();
        }
        else
        {
            Console.WriteLine("Friday: The air feels cool or chilly.");
            Console.WriteLine("Best clothes to wear: Hoodie or jacket, maong or jogging pants, and medyas with sneakers.");
            Console.WriteLine("Best thing to do: Drink hot coffee or tsokolate, eat hot lugaw, and relax indoors.");
            chillyDays++;
            Console.WriteLine();
        }

        // Saturday
        if (sat >= 30)
        {
            Console.WriteLine("Saturday: The weather feels warm or very hot.");
            Console.WriteLine("Best clothes to wear: Sando, cotton shorts, tsinelas, and cap/sunglasses.");
            Console.WriteLine("Best thing to do: Go swimming or eat halo-halo, stay in the shade, and drink cold water.");
            hotDays++;
            Console.WriteLine();
        }
        else if (sat > 20 && sat < 30)
        {
            Console.WriteLine("Saturday: The weather is generally comfortable.");
            Console.WriteLine("Best clothes to wear: Presko cotton t-shirt, maong or shorts, and sneakers or tsinelas.");
            Console.WriteLine("Best thing to do: Go for a walk, play basketball, or tambay outside with friends.");
            comfortableDays++;
            Console.WriteLine();
        }
        else
        {
            Console.WriteLine("Saturday: The air feels cool or chilly.");
            Console.WriteLine("Best clothes to wear: Makapal na jacket or hoodie, maong or jogging pants, and medyas.");
            Console.WriteLine("Best thing to do: Drink hot tsokolate or champorado and stay cozy at home.");
            chillyDays++;
            Console.WriteLine();
        }

        // Sunday
        if (sun >= 30)
        {
            Console.WriteLine("Sunday: The weather feels warm or very hot.");
            Console.WriteLine("Best clothes to wear: Sando, cotton shorts, tsinelas, and cap/sunglasses.");
            Console.WriteLine("Best thing to do: Eat halo-halo, stay in the shade, and drink lots of cold water.");
            hotDays++;
            Console.WriteLine();
        }
        else if (sun > 20 && sun < 30)
        {
            Console.WriteLine("Sunday: The weather is generally comfortable.");
            Console.WriteLine("Best clothes to wear: Presko cotton t-shirt, maong or shorts, and sneakers or tsinelas.");
            Console.WriteLine("Best thing to do: Go for a walk, play basketball, or tambay outside with friends.");
            comfortableDays++;
            Console.WriteLine();
        }
        else
        {
            Console.WriteLine("Sunday: The air feels cool or chilly.");
            Console.WriteLine("Best clothes to wear: Hoodie or jacket, maong or jogging pants, and medyas with sneakers.");
            Console.WriteLine("Best thing to do: Drink hot coffee or tsokolate, eat hot lugaw, and relax indoors.");
            chillyDays++;
            Console.WriteLine();
        }

        Console.WriteLine();
        Console.WriteLine("======================================================");

        Console.WriteLine("Weekly Average Computation:");
        double sum = mon + tues + wed + thurs + fri + sat + sun;
        double averageC = sum / 7;
        double averageF = (averageC * 9 / 5) + 32;
        double averageK = averageC + 273.15;

        if (unit == "c")
        {
            Console.WriteLine("The weekly average temperature is: " + averageC.ToString("F2") + "°C"); // we used .ToString("F2") to convert a number into a string (text) and format it to display exactly 2 decimal places.
        }
        else if (unit == "f")
        {
            Console.WriteLine("The weekly average temperature is: " + averageF.ToString("F2") + "°F"); // we used .ToString("F2") to convert a number into a string (text) and format it to display exactly 2 decimal places.
        }
        else if (unit == "k")
        {
            Console.WriteLine("The weekly average temperature is: " + averageK.ToString("F2") + " K"); // we used .ToString("F2") to convert a number into a string (text) and format it to display exactly 2 decimal places.
        }
        else
        {
            Console.WriteLine("Invalid Input");
        }

        Console.WriteLine();
        Console.WriteLine("======================================================");
        Console.WriteLine("Hottest and Coldest Day of the week:"); // we will only get the first coldest and hottest day of the week, not all tied days.

        double hottest = temperatures.Max(); // looks at all 7 temperatures and saves the highest temperature inside the variable hottest.
        double coldest = temperatures.Min(); // looks at all 7 temperatures and saves the lowest temperature inside the variable coldest.

        int hottestIndex = Array.IndexOf(temperatures, hottest);
        int coldestIndex = Array.IndexOf(temperatures, coldest);
        // These two lines are used to find the position of the hottest and coldest temperatures in the temperatures array, so the program can identify which day they belong to using the days array.


        double hottestConverted = 0; // for changing whether user chooses Celsius, Fahrenheit, or Kelvin.
        double coldestConverted = 0; // for changing whether user chooses Celsius, Fahrenheit, or Kelvin.

        if (unit == "c")
        {
            hottestConverted = hottest;
            coldestConverted = coldest;

            Console.WriteLine("Hottest Day: " + days[hottestIndex] + " - " + hottestConverted + "°C");
            Console.WriteLine("Coldest Day: " + days[coldestIndex] + " - " + coldestConverted + "°C");
        }

        else if (unit == "f")
        {
            hottestConverted = (hottest * 9 / 5) + 32;
            coldestConverted = (coldest * 9 / 5) + 32;

            Console.WriteLine("Hottest Day: " + days[hottestIndex] + " - " + hottestConverted + "°F");
            Console.WriteLine("Coldest Day: " + days[coldestIndex] + " - " + coldestConverted + "°F");
        }

        else if (unit == "k")
        {
            hottestConverted = hottest + 273.15;
            coldestConverted = coldest + 273.15;

            Console.WriteLine("Hottest Day: " + days[hottestIndex] + " - " + hottestConverted + " K");
            Console.WriteLine("Coldest Day: " + days[coldestIndex] + " - " + coldestConverted + " K");
        }

        else
        {
            Console.WriteLine("Invalid Input");
        }

        Console.WriteLine();
        Console.WriteLine("======================================================");

        Console.WriteLine("Temperature Range Computation:");
        double range = hottest - coldest;

        if (unit == "c")
        {
            Console.WriteLine("The temperature range for the week is: " + range + "°C");
        }
        else if (unit == "f")
        {
            double rangeF = range * 9 / 5;
            Console.WriteLine("The temperature range for the week is: " + rangeF + "°F");
        }
        else if (unit == "k")
        {
            Console.WriteLine("The temperature range for the week is: " + range + " K");
        }
        else
        {
            Console.WriteLine("Invalid Input");
        }


        Console.WriteLine();
        Console.WriteLine("======================================================");
        Console.WriteLine("Temperature Classification:");
        Console.WriteLine();

        for (int i = 0; i < days.Length; i++)
        {
            Console.Write(days[i] + ": ");

            if (temperatures[i] >= 30)
            {
                Console.Write("Hot");
            }
            else if (temperatures[i] > 20 && temperatures[i] < 30)
            {
                Console.Write("Comfortable");
            }
            else
            {
                Console.Write("Chilly");
            }

            // Comparison with weekly average
            if (temperatures[i] > averageC)
            {
                Console.WriteLine(" | Above Weekly Average");
            }
            else if (temperatures[i] < averageC)
            {
                Console.WriteLine(" | Below Weekly Average");
            }
            else
            {
                Console.WriteLine(" | Equal to Weekly Average");
            }
        }

        Console.WriteLine();
        Console.WriteLine("======================================================");

        Console.WriteLine("Weekly Outfit & Weather Summary:");
        Console.WriteLine("Hot days: " + hotDays);
        Console.WriteLine("Comfortable days: " + comfortableDays);
        Console.WriteLine("Chilly days: " + chillyDays);
        Console.WriteLine();

        if (hotDays >= 4)
        {
            Console.WriteLine("Weekly Tip: Mostly mainit this week! Wear presko clothes like sando, bring a face towel, and drink plenty of water.");
        }
        else if (chillyDays >= 4)
        {
            Console.WriteLine("Weekly Tip: Mostly malamig this week! Always bring a hoodie or jacket when going out.");
        }
        else
        {
            Console.WriteLine("Weekly Tip: Mixed weather this week! Bring an extra t-shirt and a light jacket just in case.");
        }

        Console.WriteLine();
        Console.WriteLine("======================================================");

        Console.WriteLine("Visual Temperature Representation:");
        Console.WriteLine();
        for (int i = 0; i < days.Length; i++)
        {
            double convertedTemp = temperatures[i];
            
            // we used .ToString("F2") to convert a number into a string and format it to display exactly 2 decimal places.
            if (unit == "c") {
                convertedTemp = temperatures[i];
                Console.Write(days[i] + " (" + convertedTemp.ToString("F2") + "°C): "); 
            }

            else if (unit == "f") {
                convertedTemp = (temperatures[i] * 9 / 5) + 32;
                Console.Write(days[i] + " (" + convertedTemp.ToString("F2") + "°F): "); 
            }

            else if (unit == "k") {
                convertedTemp = temperatures[i] + 273.15;
                Console.Write(days[i] + " (" + convertedTemp.ToString("F2") + " K):  ");
            }

            else {
                Console.WriteLine("Invalid Input");
            }


            int barLength = (int)Math.Round(convertedTemp / 5); // divide to 5 is used to make the visual bar shorter
                                                                // math round rounds the result to the nearest whole number so it can determine how many # symbols to print.
            for (int j = 0; j < barLength; j++)
            {
                Console.Write("#");
            }

            Console.WriteLine();
        }
        
        Console.WriteLine();
        Console.WriteLine("======================================================");
        Console.WriteLine("Analysis completed.");
    }

    // INPUT VALIDATION METHOD
    static double GetValidTemperature(string day)
    // We created a method called GetValidTemperature() to check the temperature inputs. This helps us reuse the same validation code for all seven days without repeating the entire validation process
    {
        double temperature;

        Console.Write("Temperature for " + day + ": ");

        while (!double.TryParse(Console.ReadLine(), out temperature)) // out allows TryParse to assign the converted number to the temp variable
        {
            Console.Write("Invalid input! Please enter a valid numerical temperature for " + day + ": ");
        }

        return temperature;
    }
}