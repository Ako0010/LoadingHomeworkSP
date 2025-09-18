var cts = new CancellationTokenSource();
var token = cts.Token;

int progress = 0;
int totalSteps = 50;

ThreadPool.QueueUserWorkItem(state =>
{
    while (progress <= totalSteps && !token.IsCancellationRequested)
    {
        if (progress < totalSteps)
        {
            progress++; 
        }
        Thread.Sleep(100);
    }
}
    );

do
{
    Console.Clear();
    if (token.IsCancellationRequested)
    {
        Console.WriteLine("Process cancelled.");
        break;
    }

    if (progress >= totalSteps)
    {
        Console.WriteLine("Process completed.");
        Console.WriteLine("Press enter to finish program");
        break;
    }

    Console.WriteLine("Press ESC to Cancel");
    Console.WriteLine();
    Console.WriteLine("Process Running...");

    if (totalSteps > 0)
    {
         string bar = $"{new string('#', progress)}{new string('-', totalSteps - progress)}";

         int percent = (int)((double)progress / totalSteps * 100);

         Console.Write($"\rLoading: {percent}% [{bar}]");

    }

    if (Console.KeyAvailable)
    {
        var key = Console.ReadKey(true);
        if (key.Key == ConsoleKey.Escape)
        {
            cts.Cancel();
            Console.WriteLine();
            Console.WriteLine("Press enter to finish program ");
            break;
        }
        Thread.Sleep(50);
    }
} while (true);