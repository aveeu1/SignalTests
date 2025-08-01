using SignalDetection;
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        double[] reference = new double[] {
            -400, -500, -500, -500, -400, -200, 0, 200, 400
        };

        double[] fullSignal = GenerateTestSignal(reference);

        SignalDataHandler signalDataHandler = new SignalDataHandler();

        string filePath = "samples.txt";

        // Save reference pattern to file
        signalDataHandler.SavePattern(filePath, reference);

        // Load pattern back from file
        double[] sampledSignal = signalDataHandler.LoadPattern(filePath);

        // Detect exact matches with tolerance
        MatchResult result = ExactMatchDetect(fullSignal, sampledSignal, tolerance: 1e-2);

        if (result.MatchList.Count == 0)
            Console.WriteLine("No exact matches found.");
        else
        {
            Console.WriteLine("Matches found at indices (list):");
            foreach (int index in result.MatchList)
                Console.WriteLine($"  {index}");

            Console.WriteLine("Match array: " + string.Join(", ", result.MatchArray));
        }


        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }

    public class MatchResult
    {
        public List<int> MatchList { get; set; }
        public int[] MatchArray { get; set; }
    }

    public static MatchResult ExactMatchDetect(double[] signal, double[] pattern, double tolerance = 1e-6)
    {
        var matches = new List<int>();
        int windowSize = pattern.Length;

        for (int i = 0; i <= signal.Length - windowSize; i++)
        {
            bool isMatch = true;
            for (int j = 0; j < windowSize; j++)
            {
                if (Math.Abs(signal[i + j] - pattern[j]) > tolerance)
                {
                    isMatch = false;
                    break;
                }
            }

            if (isMatch)
                matches.Add(i);
        }

        return new MatchResult
        {
            MatchList = matches,
            MatchArray = matches.ToArray()
        };
    }

    static double[] GenerateTestSignal(double[] pattern)
    {
        Random rand = new Random();
        List<double> signal = new List<double>();

        // Noise before
        for (int i = 0; i < 100; i++)
            signal.Add(rand.NextDouble() * 0.1 - 0.05);

        for(int k=0;k<100;++k)
        {
            // Inject pattern with small noise
            foreach (double v in pattern)
                signal.Add(v + (rand.NextDouble() * 0.005 - 0.0025));
        }


        // Noise after
        for (int i = 0; i < 100; i++)
            signal.Add(rand.NextDouble() * 0.1 - 0.05);

        return signal.ToArray();
    }
}
