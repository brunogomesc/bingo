using System.Runtime.InteropServices;

namespace Bingo.Utils
{
    /// <summary>
    /// Controla o tema (claro/escuro) do programa e persiste a escolha entre execuções.
    /// </summary>
    public static class ThemeManager
    {
        private static readonly string FilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Bingo", "tema.txt");

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

        public static bool IsDark { get; private set; } = LoadIsDark();

        public static Color Back => IsDark ? Color.Black : Color.White;
        public static Color Fore => IsDark ? Color.WhiteSmoke : Color.Black;
        public static Color ButtonBack => IsDark ? Color.FromArgb(45, 45, 45) : SystemColors.Control;
        public static Color InputBack => IsDark ? Color.FromArgb(30, 30, 30) : Color.White;
        public static Color Link => IsDark ? Color.DeepSkyBlue : Color.Blue;

        public static void Toggle()
        {
            IsDark = !IsDark;
            Save();
        }

        /// <summary>Aplica o tema atual ao controle e a todos os seus filhos.</summary>
        public static void Apply(Control root)
        {
            ApplyTo(root);
            if (root is Form form)
            {
                if (form.IsHandleCreated) SetTitleBar(form);
                else form.HandleCreated += (_, _) => SetTitleBar(form);
            }
        }

        private static void ApplyTo(Control control)
        {
            switch (control)
            {
                case Button button:
                    button.UseVisualStyleBackColor = !IsDark;
                    button.FlatStyle = IsDark ? FlatStyle.Flat : FlatStyle.Standard;
                    button.FlatAppearance.BorderColor = Color.Gray;
                    button.BackColor = ButtonBack;
                    button.ForeColor = Fore;
                    break;
                case TextBox textBox:
                    textBox.BackColor = InputBack;
                    textBox.ForeColor = Fore;
                    break;
                case LinkLabel link:
                    link.BackColor = Back;
                    link.LinkColor = Link;
                    link.ActiveLinkColor = Link;
                    link.VisitedLinkColor = Link;
                    break;
                case PictureBox picture:
                    // Divisórias: faixa sólida na cor do texto do tema.
                    picture.Image = null;
                    picture.BackColor = Fore;
                    break;
                case Label label:
                    label.BackColor = Back;
                    // Números marcados para exclusão continuam em vermelho.
                    if (label.ForeColor != Color.Red) label.ForeColor = Fore;
                    break;
                default:
                    control.BackColor = Back;
                    control.ForeColor = Fore;
                    break;
            }

            foreach (Control child in control.Controls) ApplyTo(child);
        }

        private static void SetTitleBar(Form form)
        {
            // Atributo 20 = barra de título escura (Windows 10 20H1+ / 11). Ignora falhas.
            int value = IsDark ? 1 : 0;
            try { DwmSetWindowAttribute(form.Handle, 20, ref value, sizeof(int)); }
            catch { }
        }

        private static bool LoadIsDark()
        {
            try
            {
                return File.Exists(FilePath) && File.ReadAllText(FilePath).Trim() == "escuro";
            }
            catch
            {
                return false;
            }
        }

        private static void Save()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
                File.WriteAllText(FilePath, IsDark ? "escuro" : "claro");
            }
            catch
            {
                // Não conseguir salvar a preferência não deve quebrar o programa.
            }
        }
    }
}
