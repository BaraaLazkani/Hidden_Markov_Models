// ================================================================
using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Form1 : Form
    {
        // ---- per-algorithm hint text shown in the right panel ----
        static readonly string[] AlgoHints = new string[]
        {
            "Computes P(O | model) using forward variables \u03b1(t, i).\n" +
            "Recursively sums all paths left-to-right through\n" +
            "the state space.  Result = P(observation sequence).\n\n" +
            "Inputs required:  \u03c0 ,  A ,  B ,  O",

            "Computes P(O | model) using backward variables \u03b2(t, i).\n" +
            "Recursively sums all paths right-to-left through\n" +
            "the state space.  Should equal the Forward result.\n\n" +
            "Inputs required:  \u03c0 ,  A ,  B ,  O",

            "Finds the most likely hidden state sequence Q*.\n" +
            "Uses dynamic programming: maximise instead of sum.\n" +
            "Returns the optimal path and its joint probability.\n\n" +
            "Inputs required:  \u03c0 ,  A ,  B ,  O"
        };

        public Form1() { InitializeComponent(); }

        // ---- populate all three grids with defaults ----
        void SetupGrids()
        {
            int N = (int)numericN.Value;
            int M = (int)numericM.Value;

            // ---- pi  (1 row × N cols) ----
            dataGridPi.Rows.Clear();
            dataGridPi.Columns.Clear();
            dataGridPi.RowHeadersVisible = false;
            for (int j = 0; j < N; j++)
            {
                var col = new DataGridViewTextBoxColumn();
                col.HeaderText = "S" + j;
                col.Width = 65;
                col.MinimumWidth = 45;
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridPi.Columns.Add(col);
            }
            dataGridPi.Rows.Add();
            for (int j = 0; j < N; j++)
                dataGridPi.Rows[0].Cells[j].Value =
                    string.Format("{0:F2}", (N == 2 && j == 0) ? 0.6 : 1.0 / N);

            // ---- A  (N × N) ----
            dataGridA.Rows.Clear();
            dataGridA.Columns.Clear();
            dataGridA.RowHeadersVisible = true;
            for (int j = 0; j < N; j++)
            {
                var col = new DataGridViewTextBoxColumn();
                col.HeaderText = "S" + j;
                col.Width = 65;
                col.MinimumWidth = 45;
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridA.Columns.Add(col);
            }
            for (int i = 0; i < N; i++)
            {
                dataGridA.Rows.Add();
                dataGridA.Rows[i].HeaderCell.Value = "S" + i;
                for (int j = 0; j < N; j++)
                    dataGridA.Rows[i].Cells[j].Value =
                        string.Format("{0:F2}", (i == j) ? 0.7 : (N > 1 ? 0.3 / (N - 1) : 0.0));
            }

            // ---- B  (N × M) ----
            dataGridB.Rows.Clear();
            dataGridB.Columns.Clear();
            dataGridB.RowHeadersVisible = true;
            for (int j = 0; j < M; j++)
            {
                var col = new DataGridViewTextBoxColumn();
                col.HeaderText = "O" + j;
                col.Width = 65;
                col.MinimumWidth = 45;
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridB.Columns.Add(col);
            }
            for (int i = 0; i < N; i++)
            {
                dataGridB.Rows.Add();
                dataGridB.Rows[i].HeaderCell.Value = "S" + i;
                for (int j = 0; j < M; j++)
                {
                    double v = (N == 2 && M == 2)
                        ? (i == 0 ? 0.5 : (j == 0 ? 0.1 : 0.9))
                        : 1.0 / M;
                    dataGridB.Rows[i].Cells[j].Value = string.Format("{0:F2}", v);
                }
            }
        }

        // ---- read helpers ----
        double[] ReadPi()
        {
            int N = dataGridPi.Columns.Count;
            double[] pi = new double[N];
            for (int j = 0; j < N; j++)
            {
                object v = dataGridPi.Rows[0].Cells[j].Value;
                pi[j] = (v == null) ? 0.0 : double.Parse(v.ToString().Trim());
            }
            return pi;
        }

        double[,] ReadMatrix(DataGridView g)
        {
            int R = g.Rows.Count, C = g.Columns.Count;
            double[,] m = new double[R, C];
            for (int i = 0; i < R; i++)
                for (int j = 0; j < C; j++)
                {
                    object v = g.Rows[i].Cells[j].Value;
                    m[i, j] = (v == null) ? 0.0 : double.Parse(v.ToString().Trim());
                }
            return m;
        }

        int[] ReadObs()
        {
            string[] parts = textBoxO.Text.Split(',');
            int[] O = new int[parts.Length];
            for (int i = 0; i < parts.Length; i++)
                O[i] = int.Parse(parts[i].Trim());
            return O;
        }

        // ---- HMM algorithms ----
        double Forward(double[] pi, double[,] A, double[,] B, int[] O, int N, int T)
        {
            double[,] a = new double[T, N];
            for (int i = 0; i < N; i++) a[0, i] = pi[i] * B[i, O[0]];
            for (int t = 1; t < T; t++)
                for (int j = 0; j < N; j++)
                {
                    double s = 0;
                    for (int i = 0; i < N; i++) s += a[t - 1, i] * A[i, j];
                    a[t, j] = s * B[j, O[t]];
                }
            double p = 0;
            for (int i = 0; i < N; i++) p += a[T - 1, i];
            return p;
        }

        double Backward(double[] pi, double[,] A, double[,] B, int[] O, int N, int T)
        {
            double[,] b = new double[T, N];
            for (int i = 0; i < N; i++) b[T - 1, i] = 1.0;
            for (int t = T - 2; t >= 0; t--)
                for (int i = 0; i < N; i++)
                {
                    double s = 0;
                    for (int j = 0; j < N; j++) s += A[i, j] * B[j, O[t + 1]] * b[t + 1, j];
                    b[t, i] = s;
                }
            double p = 0;
            for (int i = 0; i < N; i++) p += pi[i] * B[i, O[0]] * b[0, i];
            return p;
        }

        string Viterbi(double[] pi, double[,] A, double[,] B, int[] O, int N, int T, out double maxProb)
        {
            double[,] delta = new double[T, N];
            int[,] psi = new int[T, N];
            for (int i = 0; i < N; i++) { delta[0, i] = pi[i] * B[i, O[0]]; psi[0, i] = 0; }
            for (int t = 1; t < T; t++)
                for (int j = 0; j < N; j++)
                {
                    double mx = -1; int mi = 0;
                    for (int i = 0; i < N; i++)
                    { double v = delta[t - 1, i] * A[i, j]; if (v > mx) { mx = v; mi = i; } }
                    delta[t, j] = mx * B[j, O[t]]; psi[t, j] = mi;
                }
            maxProb = -1; int ls = 0;
            for (int i = 0; i < N; i++) if (delta[T - 1, i] > maxProb) { maxProb = delta[T - 1, i]; ls = i; }
            int[] path = new int[T]; path[T - 1] = ls;
            for (int t = T - 2; t >= 0; t--) path[t] = psi[t + 1, path[t + 1]];
            string[] steps = new string[T];
            for (int t = 0; t < T; t++) steps[t] = "S" + path[t];
            return string.Join(" \u2192 ", steps);
        }

        // ---- rich-text helper ----
        void AR(string text, Font font, Color color)
        {
            richTextResult.SelectionStart = richTextResult.TextLength;
            richTextResult.SelectionLength = 0;
            richTextResult.SelectionFont = font;
            richTextResult.SelectionColor = color;
            richTextResult.AppendText(text);
        }

        // ---- events ----
        private void Form1_Load(object sender, EventArgs e)
        {
            comboBoxAlgorithm.SelectedIndex = 0;
            SetupGrids();
        }

        private void buttonSetup_Click(object sender, EventArgs e)
        {
            SetupGrids();
            richTextResult.Clear();
        }

        private void comboBoxAlgorithm_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idx = comboBoxAlgorithm.SelectedIndex;
            if (idx >= 0 && idx < AlgoHints.Length)
                labelAlgoHint.Text = AlgoHints[idx];
        }

        private void buttonCompute_Click(object sender, EventArgs e)
        {
            try
            {
                double[] pi  = ReadPi();
                double[,] A  = ReadMatrix(dataGridA);
                double[,] B  = ReadMatrix(dataGridB);
                int[]     O  = ReadObs();
                int N = pi.Length, T = O.Length;
                string algo  = comboBoxAlgorithm.SelectedItem.ToString();

                richTextResult.Clear();

                Color accent = (algo == "Forward")  ? Color.FromArgb(39, 174, 96)  :
                               (algo == "Backward") ? Color.FromArgb(52, 152, 219) :
                                                      Color.FromArgb(230, 126, 34);

                Font fHead  = new Font("Consolas", 12, FontStyle.Bold);
                Font fLabel = new Font("Consolas", 10, FontStyle.Regular);
                Font fValue = new Font("Consolas", 14, FontStyle.Bold);
                Font fSmall = new Font("Consolas",  9, FontStyle.Regular);
                Color cDim  = Color.FromArgb(148, 163, 184);
                Color cTxt  = Color.FromArgb(220, 230, 240);

                AR("[ " + algo.ToUpper() + " ALGORITHM ]\n\n", fHead, accent);

                if (algo == "Forward" || algo == "Backward")
                {
                    double result = (algo == "Forward")
                        ? Forward(pi, A, B, O, N, T)
                        : Backward(pi, A, B, O, N, T);

                    AR("P( O \u2223 model )  =  ", fLabel, cTxt);
                    AR(result.ToString("E8") + "\n\n", fValue, Color.White);
                    AR("Decimal form   =  " + result.ToString("F12") + "\n", fSmall, cDim);
                    AR("Log P(O)       =  " +
                        (result > 0 ? Math.Log(result).ToString("F6") : "undefined (zero)") + "\n",
                        fSmall, cDim);
                }
                else
                {
                    double maxProb;
                    string path = Viterbi(pi, A, B, O, N, T, out maxProb);

                    AR("Optimal State Path:\n", fLabel, cTxt);
                    AR(path + "\n\n", fValue, Color.White);
                    AR("P( Q*, O \u2223 model )  =  ", fLabel, cTxt);
                    AR(maxProb.ToString("E8") + "\n\n", fValue, accent);
                    AR("Log probability    =  " +
                        (maxProb > 0 ? Math.Log(maxProb).ToString("F6") : "undefined (zero)"),
                        fSmall, cDim);
                }
            }
            catch (Exception ex)
            {
                richTextResult.Clear();
                AR("[ ERROR ]\n\n",
                    new Font("Consolas", 12, FontStyle.Bold), Color.FromArgb(231, 76, 60));
                AR(ex.Message,
                    new Font("Consolas", 10, FontStyle.Regular), Color.FromArgb(203, 213, 225));
            }
        }

        private void dataGridPi_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void richTextResult_TextChanged(object sender, EventArgs e)
        {

        }

        private void numericN_ValueChanged(object sender, EventArgs e)
        {

        }

        private void labelSubtitle_Click(object sender, EventArgs e)
        {

        }

        private void dataGridA_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridB_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void labelTitle_Click(object sender, EventArgs e)
        {

        }

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}