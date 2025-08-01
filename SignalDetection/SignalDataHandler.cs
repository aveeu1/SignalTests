using System.IO;
using System.Linq;

namespace SignalDetection
{
    class SignalDataHandler
    {
        public  void SavePattern(string filePath, double[] pattern)
        {
            var lines = pattern.Select(v => v.ToString("G17"));
            File.WriteAllLines(filePath, lines);
        }

        public double[] LoadPattern(string filePath)
        {
            var lines = File.ReadAllLines(filePath);
            return lines.Select(line => double.Parse(line)).ToArray();
        }

    }
}
