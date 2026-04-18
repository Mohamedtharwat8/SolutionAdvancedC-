namespace Advanced_C__Session_3;

internal class QueueSimulator
{
    /*
        Exercise 5: Print Queue Simulator
        Simulate a printer queue 
            1. Create a Queue<string> and enqueue 5 documents: "Report.pdf", "Invoice.pdf", "Letter.docx", "Resume.pdf", "Photo.jpg"
            2. Print the queue contents and Count
            3. Use Peek to see which document will print next (without removing)
            4. Process the queue: Dequeue each document and print "Printing: [name]"
            5. Try TryDequeue on the now-empty queue — what happens? 
    */

    private Queue<string> queue = new Queue<string>();

    public QueueSimulator()
    {
        queue.Enqueue("Report.pdf");
        queue.Enqueue("Invoice.pdf");
        queue.Enqueue("Letter.docx");
        queue.Enqueue("Resume.pdf");
        queue.Enqueue("Photo.jpg");

        ProcessQueue();
        bool isEmpty = queue.TryDequeue(out _);
        Console.WriteLine("TryDequeue on the now Empty queue Result: " + isEmpty);

    }


    public void ProcessQueue()
    {
        while (queue.Count > 0)
        {
            string peek = queue.Peek();
            Console.WriteLine($"The first Element will be: {peek}");

            string document = queue.Dequeue();
            Console.WriteLine($"Processing: {document}");
        }
    }

}
