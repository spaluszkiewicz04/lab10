using System.Linq;

namespace lab10
{
    public class FastaSequence
    {
        public string Header { get; set; } = string.Empty;
        public string SequenceData { get; set; } = string.Empty;

        public int Length => SequenceData.Length;
        public int CodonCount => Length / 3;

        public int CountA => SequenceData.Count(c => c == 'A');
        public int CountT => SequenceData.Count(c => c == 'T');
        public int CountG => SequenceData.Count(c => c == 'G');
        public int CountC => SequenceData.Count(c => c == 'C');

        public double GCContent => Length == 0 ? 0 : ((CountG + CountC) / (double)Length) * 100;

        public string DisplayName => $"{Header} (Długość: {Length})";
    }
}