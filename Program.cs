namespace Menu;

public class Program
{
    public static void Main(string[] args)
    {
        int optionIdx = RequiredMenu(["foo", "bar"]);
        Console.WriteLine($"You selected option {optionIdx}!");
    }

    public static int RequiredMenu(string [] options)
    {
        Console.CursorVisible = false;
        int selection = 0;
        while (true)
        {
            for (int i = 0; i < options.Length; i++)
            {
                // Add an asterisk to the selected entry.
                char selectionMarker = (i == selection) ? '*' : ' ';
                Console.WriteLine($"{selectionMarker} {options[i]}");
            }
            // Clear out the char the user typed.
            Console.Write(' ');
            Console.SetCursorPosition(0, Console.CursorTop);

            // Exit if the user has confirmed a selection.
            ConsoleKeyInfo input = Console.ReadKey();
            if (input.Key == ConsoleKey.Enter)
            {
                break;
            }

            // Allow options to be selected with numbers.
            int newSelection;
            if (int.TryParse(input.KeyChar.ToString(), out newSelection)) 
            {
                if (newSelection > 0 && newSelection <= options.Length)
                {
                    selection = newSelection - 1;
                }
            }

            // Allow arrow keys to move between options.
            else if (input.Key == ConsoleKey.UpArrow)
            {
                if (selection > 0) selection -= 1;
            }
            else if (input.Key == ConsoleKey.DownArrow)
            {
                if (selection < options.Length - 1) selection += 1;
            }
            Console.SetCursorPosition(0, Console.CursorTop - options.Length);
        }
        Console.CursorVisible = false;
        return selection;
    }
}
