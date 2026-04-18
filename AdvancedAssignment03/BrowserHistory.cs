namespace Advanced_C__Session_3;

internal class BrowserHistory
{
    /*
    Exercise 6: Browser History (Undo)
    Simulate browser back/forward 
        1. Create a Stack<string> for browser history
        2. Push 5 URLs: "google.com", "github.com", "stackoverflow.com", "youtube.com", "claude.ai"
        3. Use Peek to see the current page (top of stack)
        4. Press "back" 3 times using Pop — print each page you leave
        5. Print the current page after going back
        6. Try TryPop on an empty stack — what happens?

    */

    Stack<string> history = new Stack<string>();

    public BrowserHistory()
    {
        history.Push("www.google.com");
        history.Push("www.github.com");
        history.Push("www.stackoverflow.com");
        history.Push("www.youtube.com");
        history.Push("www.claude.ai");

        showHistory();
        ClearHistory();
    }


    public void showHistory()
    {
        Console.WriteLine("Browser History:");
        Console.WriteLine("The top link is: " + history.Peek());
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($"Press back number {i} : {history.Pop()}");
            Console.WriteLine("Current Page after going back: " + history.Peek());
        }

        foreach (var link in history)
        {
            Console.WriteLine("The history now is: " + link);
        }
    }


    public void ClearHistory()
    {
        history.Clear();
        Console.WriteLine("Browser history cleared.");

        Console.WriteLine(history.TryPop(out _));
    }
}
