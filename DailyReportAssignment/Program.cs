using System;
internal class Program
{
    static void Main(string[] args)
    {
        // This C# code prints "The Tech Academy." to the console window and moves the cursor to a new line.
        Console.WriteLine("The Tech Academy.");
        // This C# code prints "Student Daily Report." to the console window and moves the cursor to a new line.
        Console.WriteLine("Student Daily Report.");

        // This C# code prints question "What is your name?" to the console window and moves the cursor to a new line.
        // String yourName creates a text variable named yourName in memory and stores whatever the user typed into it.
        // Console.Readline pauses the program and waits for the user to type text on their keyboard and press enter.
        Console.WriteLine("What is your name?");
        string yourName = Console.ReadLine();

        // This C# code prints question "What course are you on?" to the console window and moves the cursor to a new line.
        // String courseName creates a text variable named courseName in memory and stores whatever the user typed into it.
        // Console.Readline pauses the program and waits for the user to type text on their keyboard and press enter.
        Console.WriteLine("What course are you on?");
        string courseName = Console.ReadLine();

        // This C# code prints question "What page number are you on?" to the console window and moves the cursor to a new line.
        // Console.ReadLine() returns a string, so we convert it to an int
        Console.WriteLine("What page number are you on?");
        int pageNumber = Convert.ToInt32(Console.ReadLine());

        // Console .WriteLine displays text on screen with the message to user: Do you need help with anything? Please answer 
        // true or false.
        //bool needsHelp = Declares  a variable named needsHelp and saves the converted true false result inside it
        // Convert ToBoolean takes that string and attempts to turn it into a boolean (true or false). It suceeds once the user
        //types true or false.
        // Console.Readline pauses the program and waits for the user to type text on their keyboard and press enter.
        Console.WriteLine("Do you need help with anything? Please answer \"true\" or \"false.\"");
        bool needsHelp = Convert.ToBoolean(Console.ReadLine());

        // This C# code prints question "Were there any positive experiences you'd like to share? Please be specific"
        //to the console window and moves the cursor to a new line.
        // String positiveExperiences creates a text variable named positiveExperiences in memory and stores whatever the user typed into it
        Console.WriteLine("Were there any positive experiences you'd like to share? Please be specific");
        string positiveExperiences = Console.ReadLine();

        // This C# code prints question "Thank you for your answers. An instructor will respond to this shortly. Have a great day!"
        //to the console window and moves the cursor to a new line.
        // Console.Readline pauses the program and waits for the user to type text on their keyboard and press enter.
        Console.WriteLine("Thank you for your answers. An instructor will respond to this shortly. Have a great day!");
        Console.ReadLine();
    }
}





    



