namespace Advanced_C__Session_3;

internal class PhoneBook
{
    /*
        Exercise 3: Phone Book
            1. Create a Collection  with 4 contacts (name → phone number)
            2. Add a new contact using [] syntax (add or update)
            3. Try adding a duplicate using .Add() — catch the exception and print the error
            4. Try adding a duplicate using .TryAdd() — print whether it succeeded
            5. Search for a contact that doesn’t exist
            6. Get a contact with a fallback of "Not Found"
            7. Print all Keys on one line, then all Values on another line
    */


    Dictionary<string, string> phoneBook = new Dictionary<string, string>
    {
        { "Omar", "1234567890" },
        { "Laila", "987654321" },    
        { "Ahmed", "555555555" },
        { "Sara", "111111111" },
        { "Youssef", "222222222" }
    };

    public PhoneBook()
    {
        PhoneBookStatistics();
    }

    public void DisplayPhoneBook()
    {
        Console.WriteLine("Phone Book:");
        foreach (var entry in phoneBook)
        {
            Console.WriteLine($"{entry.Key}: {entry.Value}");
        }
    }

    public void AddContact(string name, string number)
    {  
            phoneBook[name] = number;
    }

    public void AddContactWithBuiltInMethod(string name, string number)
    {
        try
        {
            phoneBook.Add(name, number);

        }
        catch (ArgumentException)
        {
            Console.WriteLine($"Contact '{name}' already exists. Could not add.");
        }
    }

    public void SafeContactAdding(string name, string number)
    {
        bool added = phoneBook.TryAdd(name, number);

        if(added)
        {
            Console.WriteLine($"Contact '{name}' added successfully.");
        }
        else
        {
            Console.WriteLine($"Contact '{name}' already exists. Could not add.");
        }
    }

    public void SearchContact(string name)
    {
        // Search for a contact that doesn’t exist

        Console.WriteLine("Trying to search directly" + phoneBook.TryGetValue(name, out string? number));

        // Get a contact with a fallback of "Not Found"
        Console.WriteLine("Trying to search safely");
        if (phoneBook.TryGetValue(name, out string? foundNumber))
        {
            Console.WriteLine($"Contact '{name}' found: {foundNumber}");
        }
        else
        {
            Console.WriteLine($"Contact '{name}' not found.");
        }
    }

    public void PrintKeysAndValues()
    {
        Console.WriteLine("Phone Book Keys:");
        foreach (var key in phoneBook.Keys)
        {
            Console.Write(key + ", ");
        }
        Console.WriteLine("\nPhone Book Values:");
        foreach (var value in phoneBook.Values)
        {
            Console.Write(value + ", ");
        }
    }

    public void PhoneBookStatistics(
        string AddName = "Ali", string AddNumber = "2020202020",
        string duplicateName = "Ahmed", string duplicateNumber = "555555555")
    {
        DisplayPhoneBook();
        AddContact(AddName, AddNumber);
        SafeContactAdding(AddName, AddNumber);
        AddContactWithBuiltInMethod(duplicateName, duplicateNumber);
        SearchContact("Abdo");
        PrintKeysAndValues();
    }

}
