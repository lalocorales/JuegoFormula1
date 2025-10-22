using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace JuegoFormula1
{
    public static class PromptInitials
    {
        /// <summary>
        /// Muestra un diálogo modal para introducir hasta 3 iniciales.
        /// Devuelve las iniciales normalizadas (mayúsculas, sólo letras) o null si el usuario cancela.
        /// </summary>
        public static string ShowDialog(IWin32Window owner, string title, string message, string defaultText = "")
        {
            using (var form = new Form())
            {
                form.Text = title;
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                form.StartPosition = FormStartPosition.CenterParent;
                form.ClientSize = new Size(360, 130);
                form.MinimizeBox = false;
                form.MaximizeBox = false;
                form.ShowIcon = false;
                form.ShowInTaskbar = false;

                var lbl = new Label() { Left = 12, Top = 12, Width = form.ClientSize.Width - 24, Text = message };
                var txt = new TextBox() { Left = 12, Top = 36, Width = form.ClientSize.Width - 24, Text = defaultText };
                txt.MaxLength = 3;
                var btnOk = new Button() { Text = "OK", Left = form.ClientSize.Width - 180, Width = 75, Top = 76, DialogResult = DialogResult.OK };
                var btnCancel = new Button() { Text = "Cancelar", Left = form.ClientSize.Width - 95, Width = 75, Top = 76, DialogResult = DialogResult.Cancel };

                form.AcceptButton = btnOk;
                form.CancelButton = btnCancel;

                form.Controls.Add(lbl);
                form.Controls.Add(txt);
                form.Controls.Add(btnOk);
                form.Controls.Add(btnCancel);

                if (form.ShowDialog(owner) == DialogResult.OK)
                {
                    var letters = new string((txt.Text ?? string.Empty).ToUpperInvariant().Where(char.IsLetter).ToArray());
                    if (string.IsNullOrWhiteSpace(letters))
                        return "UNK";
                    if (letters.Length > 3)
                        letters = letters.Substring(0, 3);
                    return letters;
                }

                return null;
            }
        }
    }
}