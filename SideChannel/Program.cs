using Array;
using System.Diagnostics;

class Program
{
    // The Size of a Page in Memory
    const int PageSize = 4096;

    // The Number of Attempts to Make.
    const int NumberOfAttempts = 5000; // Other Values: 1000, 10000

    // The Number of Possible Values for a Byte is 256 so we can make that many Guesses
    const int NumberOfPossibleGuesses = 256;

    // The Number of Times to Get the Probe for Multiplying the RAM and Cache Time Difference
    const int NumberOfTimesToProbe = 100;

    static void Main()
    {
        // Get the Secure Array
        //var array = new SecureArray();

        // Get the Vulnerable Array
        var array = new VulnerableArray();

        // For each Secret...
        for (var secretIndex = 0; secretIndex < array.NumberOfSecrets; secretIndex++)
        {
            // Create an Array to Store the Guesses
            // The Index will Represent the Actual Guess and the Value will Represent the Confidence
            // guesses[42] = 100 -> Guessed Number: 42 with Confidence: 100
            var guesses = new int[NumberOfPossibleGuesses];

            // For each Number of Attempts...
            for (var attempt = 0; attempt < NumberOfAttempts; attempt++)
            {
                // Clean the Cache
                FlushCache();

                // Access the Array
                array.Access(secretIndex);

                // Set up Variables for the Time and Index of the Best Guess
                var bestGuessTime = long.MaxValue;
                // This will serve as the Value of the Guess and the Index
                var bestGuess = 0;

                // For each Possible Value...
                for (var guess = 0; guess < NumberOfPossibleGuesses; guess++)
                {
                    // Measure the Time
                    var timeOfCurrentGuess = Measure(array, guess * PageSize);

                    // If the Current Guess has a Better Time than the Best Guess
                    if (timeOfCurrentGuess < bestGuessTime)
                    {
                        // Set the Time
                        bestGuessTime = timeOfCurrentGuess;
                        bestGuess = guess;
                    }
                }

                // Increases Confidence of the Best Guess
                guesses[bestGuess] += 1;
            }

            // Create a Variable for the Index of the Best Guess
            var finalGuess = 0;
            // Compare Every Guess and find the Best One...
            for (var guess = 1; guess < NumberOfPossibleGuesses; guess++)
            {
                // If the Confidence of this Guess is Higher than the Confidence of the Best Guess...
                if (guesses[guess] > guesses[finalGuess])
                {
                    // Make this Guess the Best One
                    finalGuess = guess;
                }
            }

            // Write the Results to the Console
            Console.WriteLine($"Index {secretIndex}: guessed={finalGuess}, real={array.GetSecret(secretIndex)}, confidence={guesses[finalGuess]}");
        }
    }

    // Clean the Cache
    static void FlushCache()
    {
        // Create Empty Data for cleaning the cache
        var emptyData = new byte[16 * 1024 * 1024];
        for (var index = 0; index < emptyData.Length; index += 64)
        {
            // This forces the CPU to cache the data
            emptyData[index] += 1;
        }
    }

    // Measure Time
    static long Measure(IArray array, int index)
    {
        // Start a Timer
        var timer = Stopwatch.StartNew();

        // Make the Time Difference between RAM and Cache Memory by Getting the Same Probe many times
        for (var i = 0; i < NumberOfTimesToProbe; i++)
        {
            array.GetProbe(index);
        }

        // Stop the Timer
        timer.Stop();

        // Return the Time
        return timer.ElapsedTicks;
    }
}

/*
    Получил съм тези резултати на моят компютър с CPU Ryzen 7800X3D. Комбинирано с факта че се използва .NET,
    това прави получаването на правилните скрити стойности много трудно, въпреки това се вижда че Confidence пада когато се използва Secure Array.
 
   Guesses Using Vulnerable Array with 5000 Attempts
    Index 0: guessed=1, real=42, confidence=1433
    Index 1: guessed=1, real=7, confidence=1064
    Index 2: guessed=1, real=19, confidence=1052
    Index 3: guessed=1, real=88, confidence=1051
    Index 4: guessed=2, real=123, confidence=1137
    Index 5: guessed=1, real=200, confidence=1413

   Guesses Using Secure Array with 5000 Attempts
    Index 0: guessed=1, real=42, confidence=501
    Index 1: guessed=1, real=7, confidence=482
    Index 2: guessed=1, real=19, confidence=446
    Index 3: guessed=1, real=88, confidence=465
    Index 4: guessed=1, real=123, confidence=495
    Index 5: guessed=1, real=200, confidence=459
 */