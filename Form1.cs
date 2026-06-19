using CsvHelper;
using CsvHelper.Configuration;
using lab10;
using Newtonsoft.Json;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace lab10
{
    public partial class Form1 : Form
    {
        private List<FastaSequence> _sequences = new List<FastaSequence>();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Multiselect = true;
                openFileDialog.Filter = "FASTA Files (*.fasta)|*.fasta|All files (*.*)|*.*";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    _sequences.Clear();

                    foreach (string filePath in openFileDialog.FileNames)
                    {
                        ParseFastaFile(filePath);
                    }

                    UpdateListAndChart();
                }
            }
        }

        private void ParseFastaFile(string filePath)
        {
            string[] lines = File.ReadAllLines(filePath);
            FastaSequence currentSeq = null;
            StringBuilder seqBuilder = new StringBuilder();

            if (lines.Length == 0 || (!lines[0].StartsWith(">") && !string.IsNullOrWhiteSpace(lines[0])))
            {
                MessageBox.Show($"Plik {Path.GetFileName(filePath)} nie wygląda mi na plik FASTA...", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (string line in lines)
            {
                string trimmedLine = line.Trim();
                if (string.IsNullOrWhiteSpace(trimmedLine)) continue;

                if (trimmedLine.StartsWith(">"))
                {
                    if (currentSeq != null)
                    {
                        currentSeq.SequenceData = seqBuilder.ToString().ToUpper();
                        _sequences.Add(currentSeq);
                    }

                    currentSeq = new FastaSequence { Header = trimmedLine.Substring(1).Trim() };
                    seqBuilder.Clear();
                }
                else
                {
                    seqBuilder.Append(trimmedLine);
                }
            }

            if (currentSeq != null)
            {
                currentSeq.SequenceData = seqBuilder.ToString().ToUpper();
                _sequences.Add(currentSeq);
            }
        }

        private void UpdateListAndChart()
        {
            lstSequences.DataSource = null;
            lstSequences.DataSource = _sequences;
            lstSequences.DisplayMember = "DisplayName";

            DrawChart();
        }

        private void lstSequences_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstSequences.SelectedItem is FastaSequence seq)
            {
                txtDetails.Text = $"Nagłówek: {seq.Header}\r\n" +
                                  $"Długość:  {seq.Length}\r\n" +
                                  $"Kodony:   {seq.CodonCount}\r\n" +
                                  $"GC(%):   {seq.GCContent:F2}%\r\n" +
                                  $"A: {seq.CountA} | T: {seq.CountT} | G: {seq.CountG} | C: {seq.CountC}\r\n" +
                                  $"\r\nFragment sekwencji:\r\n" +
                                  (seq.SequenceData.Length > 50 ? seq.SequenceData.Substring(0, 50) + "..." : seq.SequenceData);
            }
        }

        private void DrawChart()
        {
            var plotModel = new PlotModel { Title = "Długości Sekwencji" };
            var barSeries = new BarSeries
            {
                LabelPlacement = LabelPlacement.Outside,
                LabelFormatString = "{0}"
            };

            var categoryAxis = new CategoryAxis { Position = AxisPosition.Left };

            foreach (var seq in _sequences)
            {
                barSeries.Items.Add(new BarItem { Value = seq.Length });

                string axisName = seq.Header.Length > 15 ? seq.Header.Substring(0, 15) + ".." : seq.Header;
                categoryAxis.Labels.Add(axisName);
            }

            plotModel.Series.Add(barSeries);
            plotModel.Axes.Add(categoryAxis);

            plotViewLengths.Model = plotModel;
        }

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            if (_sequences.Count == 0) return;

            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "CSV file|*.csv" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (var writer = new StreamWriter(sfd.FileName))
                    using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
                    {
                        csv.WriteRecords(_sequences);
                    }
                    MessageBox.Show("Wyeksportowano do CSV", "Sukces");
                }
            }
        }

        private void btnExportJson_Click(object sender, EventArgs e)
        {
            if (_sequences.Count == 0) return;

            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "JSON file|*.json" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    string json = JsonConvert.SerializeObject(_sequences, Formatting.Indented);
                    File.WriteAllText(sfd.FileName, json);
                    MessageBox.Show("Wyeksportowano do JSON", "Sukces");
                }
            }
        }
    }
}