using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace DNARiskAnalyzerPro
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void btnAnalyze_Click(object sender, EventArgs e)
        {
            string dna = txtDNA.Text.ToUpper().Replace("\n", "").Replace("\r", "");

            if (!IsValidDNA(dna))
            {
                MessageBox.Show("Invalid DNA sequence!");
                return;
            }

            txtResult.Text = AnalyzeDNA(dna);
        }
        private void btnLoadFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "FASTA files (*.fasta)|*.fasta|Text files (*.txt)|*.txt";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string content = File.ReadAllText(ofd.FileName);
                string dna = string.Join("", content
                    .Split('\n')
                    .Where(line => !line.StartsWith(">")))
                    .Replace("\r", "")
                    .ToUpper();

                txtDNA.Text = dna;
            }
        }
        private string AnalyzeDNA(string dna)
        {
            int countA = dna.Count(c => c == 'A');
            int countT = dna.Count(c => c == 'T');
            int countC = dna.Count(c => c == 'C');
            int countG = dna.Count(c => c == 'G');
            double gcContent = ((double)(countG + countC) / dna.Length) * 100;
            StringBuilder result = new StringBuilder();
            result.AppendLine("DNA Analysis Report\n");
            result.AppendLine($"Length: {dna.Length}");
            result.AppendLine($"A: {countA}");
            result.AppendLine($"T: {countT}");
            result.AppendLine($"C: {countC}");
            result.AppendLine($"G: {countG}");
            result.AppendLine($"GC Content: {gcContent:F2}%\n");
            result.AppendLine(" AI-style Interpretation:");
            if (gcContent > 60)
                result.AppendLine(" High GC → Possible mutation-prone or stable region.");
            else if (gcContent < 40)
                result.AppendLine("Low GC → Less stable region.");
            else
                result.AppendLine("Normal GC range.");

            if (dna.Contains("AAA") || dna.Contains("TTT"))
                result.AppendLine(" Repetitive sequence → Mutation hotspot.");

            if (dna.Contains("CGCG"))
                result.AppendLine("CpG island → Potential gene regulation region.");
            int score = 0;
            if (gcContent > 60) score += 2;
            if (dna.Contains("AAA")) score += 1;
            if (dna.Contains("CGCG")) score += 2;

            result.AppendLine($"\n🤖 Risk Score: {score}/5");

            return result.ToString();
        }
        private bool IsValidDNA(string dna)
        {
            return dna.All(c => c == 'A' || c == 'T' || c == 'C' || c == 'G');
        }
    }
}