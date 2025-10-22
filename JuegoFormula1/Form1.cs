using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JuegoFormula1
{
    public partial class Form1 : Form
    {
        private ReactionController _controller;
        private readonly string _recordsFilePath;

        public Form1()
        {
            InitializeComponent();
            InitLightAppearance();
            btnRespond.Enabled = false;

            // Ruta para guardar records: %APPDATA%\JuegoFormula1\records.txt
            var appDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "JuegoFormula1");
            Directory.CreateDirectory(appDir);
            _recordsFilePath = Path.Combine(appDir, "records.txt");

            LoadAndShowLastRecords();
        }

        private void InitLightAppearance()
        {
            // Para apariencia circular:
            MakePanelCircular(pnl1);
            MakePanelCircular(pnl2);
            MakePanelCircular(pnl3);
            MakePanelCircular(pnl4);
            MakePanelCircular(pnl5);

            // Mostrar todas como "rojo apagado" inicialmente
            SetAllToDarkRed();
        }

        private void MakePanelCircular(Panel pnl)
        {
            var r = new System.Drawing.Drawing2D.GraphicsPath();
            r.AddEllipse(0, 0, pnl.Width - 1, pnl.Height - 1);
            pnl.Region = new Region(r);
        }

        private void SetAllToDarkRed()
        {
            pnl1.BackColor = Color.DarkRed;
            pnl2.BackColor = Color.DarkRed;
            pnl3.BackColor = Color.DarkRed;
            pnl4.BackColor = Color.DarkRed;
            pnl5.BackColor = Color.DarkRed;
        }

        private void SetAllToOff()
        {
            pnl1.BackColor = Color.DarkGray;
            pnl2.BackColor = Color.DarkGray;
            pnl3.BackColor = Color.DarkGray;
            pnl4.BackColor = Color.DarkGray;
            pnl5.BackColor = Color.DarkGray;
        }

        /// <summary>
        /// Actualiza la UI según el índice activo y si es GO.
        /// activeIndex: 0 = ninguna (todas apagadas), 1..5 = coloreado hasta ese índice
        /// isGo: true cuando las luces se apagan y comienza el cronómetro
        /// </summary>
        private void UpdateLights(int activeIndex, bool isGo)
        {
            if (isGo)
            {
                // GO: apagar todas (momento para que el usuario reaccione)
                SetAllToOff();
                lblStatus.Text = "¡GO! Pulsa RESPONDER o Space";
                btnRespond.Enabled = true;
                return;
            }

            // No es GO: mostrar progresión. Empezamos con todas DarkRed y "coloreamos" hasta activeIndex a rojo brillante.
            SetAllToDarkRed();

            if (activeIndex >= 1) pnl1.BackColor = Color.Red;
            if (activeIndex >= 2) pnl2.BackColor = Color.Red;
            if (activeIndex >= 3) pnl3.BackColor = Color.Red;
            if (activeIndex >= 4) pnl4.BackColor = Color.Red;
            if (activeIndex >= 5) pnl5.BackColor = Color.Red;

            lblStatus.Text = "Secuencia en curso...";
            btnRespond.Enabled = false;
        }

        private async void btnStart_Click(object sender, EventArgs e)
        {
            btnStart.Enabled = false;
            btnRespond.Enabled = false;
            lblResult.Text = "Tiempo: -- s";
            lblStatus.Text = "Secuencia en curso...";
            _controller = new ReactionController();

            var tokenSource = new System.Threading.CancellationTokenSource();

            Task run = _controller.StartSequenceAsync((activeIndex, isGo) =>
            {
                if (this.IsHandleCreated && !this.IsDisposed)
                {
                    try
                    {
                        this.BeginInvoke((Action)(() =>
                        {
                            UpdateLights(activeIndex, isGo);
                        }));
                    }
                    catch { }
                }
            }, tokenSource.Token);

            try
            {
                await run;
            }
            catch { }

            // Asegurar estado coherente al terminar
            btnStart.Enabled = true;
            btnRespond.Enabled = false;
        }

        private void btnRespond_Click(object sender, EventArgs e)
        {
            RegisterResponseAndShow();
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                RegisterResponseAndShow();
                e.Handled = true;
            }
        }

        private void RegisterResponseAndShow()
        {
            if (_controller == null)
                return;

            var result = _controller.RegisterResponse();
            if (result == null)
            {
                // Falsa salida
                lblStatus.Text = "Falsa salida. Intenta de nuevo.";
                lblResult.Text = "Falsa salida!";
            }
            else
            {
                var seconds = result.Value.TotalSeconds;
                lblStatus.Text = "Respuesta registrada.";
                lblResult.Text = $"Tiempo: {seconds:F3} s";

                // Pedir iniciales (máx 3 letras), guardar record y actualizar lista
                SaveRecordWithPrompt(seconds);
            }

            // Actualizar UI: apagar luces, habilitar inicio
            SetAllToDarkRed();
            btnStart.Enabled = true;
            btnRespond.Enabled = false;
        }

        private void SaveRecordWithPrompt(double seconds)
        {
            try
            {
                // Usamos el diálogo propio en PromptInitials en vez de Interaction.InputBox
                string initials = PromptInitials.ShowDialog(this, "Guardar record", "Introduce tus iniciales (máx 3 letras):", "");
                if (string.IsNullOrWhiteSpace(initials))
                {
                    initials = "UNK";
                }

                SaveRecord(initials, seconds);
                LoadAndShowLastRecords();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error guardando record: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveRecord(string initials, double seconds)
        {
            // Formato por línea: INITIALS|seconds (con punto decimal) | ISO timestamp
            var line = string.Format(CultureInfo.InvariantCulture, "{0}|{1:F3}|{2}", initials, seconds, DateTime.UtcNow.ToString("o"));
            File.AppendAllLines(_recordsFilePath, new[] { line });
        }

        private void LoadAndShowLastRecords()
        {
            lstRecords.Items.Clear();
            if (!File.Exists(_recordsFilePath))
                return;

            try
            {
                var lines = File.ReadAllLines(_recordsFilePath);
                // Parsear todas las entradas válidas
                var records = lines
                    .Select(ParseRecordLine)
                    .Where(r => r != null)
                    .Select(r => r.Value)
                    .ToList();

                // Ordenar por tiempo ascendente (más rápido primero) y tomar los 3 mejores
                var topThree = records
                    .OrderBy(r => r.TimeSeconds)
                    .ThenBy(r => r.When) // desempate por fecha (más reciente último)
                    .Take(3)
                    .ToList();

                // Mostrar en la lista: el más rápido arriba
                lstRecords.BeginUpdate();
                try
                {
                    lstRecords.Items.Clear();
                    int rank = 1;
                    foreach (var r in topThree)
                    {
                        lstRecords.Items.Add(string.Format(CultureInfo.InvariantCulture, "{0}. {1} - {2:F3} s", rank, r.Initials, r.TimeSeconds));
                        rank++;
                    }
                }
                finally
                {
                    lstRecords.EndUpdate();
                }
            }
            catch
            {
                // ignorar errores de lectura/parsing para no romper la UI
            }
        }

        private Record? ParseRecordLine(string line)
        {
            // Esperamos: INITIALS|seconds|timestamp
            if (string.IsNullOrWhiteSpace(line))
                return null;

            var parts = line.Split('|');
            if (parts.Length < 2)
                return null;

            var initials = parts[0];
            double seconds;
            if (!double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out seconds))
                return null;

            DateTime when = DateTime.UtcNow;
            if (parts.Length >= 3)
                DateTime.TryParse(parts[2], null, DateTimeStyles.RoundtripKind, out when);

            return new Record { Initials = initials, TimeSeconds = seconds, When = when };
        }

        private struct Record
        {
            public string Initials;
            public double TimeSeconds;
            public DateTime When;
        }
    }
}
