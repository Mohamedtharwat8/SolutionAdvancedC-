namespace Advanced_C__Session_3;

internal class EmailValidator
{
    /*
        Exercise 4: Unique Email Validator
        Use Collection to manage unique email addresses.
            1. Create a HashSet<string> with a case-insensitive comparer: new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            2. Add these emails: "ahmed@test.com", "AHMED@test.com", "sara@test.com", "Sara@Test.Com"
            3. Print Count — how many are actually stored? Explain why.
            4. Create two sets: Set A = {1,2,3,4,5} and Set B = {4,5,6,7,8}
            5. Print the result of: UnionWith, IntersectWith, ExceptWith
            6. Use IsSubsetOf to check if {1,2} is a subset of Set A
    */


    HashSet<string> emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "ahmed@test.com",
        "AHMED@test.com",
        "sara@test.com",
        "Sara@Test.Com"
    };

    HashSet<int> setA = new HashSet<int>() { 1, 2, 3, 4, 5 };
    HashSet<int> setB = new HashSet<int>() { 4, 5, 6, 7, 8 };
    HashSet<int> Union;
    HashSet<int> Intersect;
    HashSet<int> Except;

    public int Count => emails.Count;

    public EmailValidator()
    {

        Console.WriteLine("Email count is: " + Count);
        Console.WriteLine($"The count is {Count} because Hashset automatically remove all duplicates, and with OrdinalIgnoreCase");
        Console.WriteLine("the emails are not case sensitve anymore, so capital or small letters won't matter here");
        Console.WriteLine("\n\n");

        Union = new HashSet<int>(setA);
        Union.UnionWith(setB);
        Console.WriteLine("The uniions between SetA and SetB is: " + string.Join(", ", Union) );

        Intersect = new HashSet<int>(setA);
        Intersect.IntersectWith(setB);
        Console.WriteLine("The intersection between SetA and SetB is: " + string.Join(", ", Intersect));

        Except = new HashSet<int>(setA);
        Except.ExceptWith(setB);
        Console.WriteLine("The except between SetA and SetB is: " + string.Join(", ", Except));

        bool isSubset = new HashSet<int> {1, 2}.IsSubsetOf(setA);
        Console.WriteLine("Is SetA a subset of SetB? " + isSubset);
    }



}
