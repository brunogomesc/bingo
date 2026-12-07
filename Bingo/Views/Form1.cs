
using Bingo.Utils;
using System.Configuration;
using System.Windows;
using System.Windows.Forms;
using System.Collections.Generic;
using Bingo.Session;
using System.ComponentModel;

namespace Bingo.Views
{
    public partial class Form1 : Form
    {
        #region Componention Declaration
        private Label newComponent;
        private int[] BallsDrawn = new int[75];
        private int count = 0;
        private Control[] labels = new Control[75];
        private Control[] labelsToBeRemove = new Control[75];
        #endregion

        public Form1()
        {

            InitializeComponent();
            ThemeManager.Apply(this);
            UpdateThemeButtonText();

            this.newComponent = new();

            //Seta os valores da Session
            GetPosition.SetValuesInitialSession();
        }

        private void Btn_Insert_Click(object sender, EventArgs e)
        {

            try
            {

                int number = Convert.ToInt32(txb_NumberInserted.Text);

                if (number > 0 && number < 76)
                {

                    if (InsertDrawnNumber(number))
                    {

                        ViewInsertedNumber viewInsertedNumber = new(ConvertNumber.ConvertToView(number));

                        viewInsertedNumber.ShowDialog();

                        GenerateNewNumberComponent(number);

                        UpdateNextPositions(ConvertNumber.ConvertToView(number), number);

                        ClearBallField();
                        SaveGameState();

                    }

                }
                else
                {
                    FormatMessageBox.FormatMessage("Número fora do padrão exigido!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }

            }
            catch (FormatException)
            {

                FormatMessageBox.FormatMessage("Por favor insira algum número antes de enviar!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

            }

        }

        private void Txb_NumberInserted_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8) e.Handled = true;
        }

        private void Txb_NumberInserted_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.Enter) Btn_Insert_Click(sender, e);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (!ResizeFormInitialStateLoadComponents()) return;

            var state = GameStateStore.Load();
            if (state == null) return;

            if (FormatMessageBox.FormatMessage("Retomar partida anterior?") != DialogResult.Yes)
            {
                GameStateStore.Clear();
                return;
            }

            foreach (var label in state.Labels)
            {
                GenerateNewNumberComponent(label.Number);
                this.newComponent.Location = new Point(label.X, label.Y);
            }

            Array.Copy(state.BallsDrawn, this.BallsDrawn, state.BallsDrawn.Length);
            this.count = state.BallsDrawn.Length;
            var session = Session.Session.Instance;
            session.CurrentBall = state.CurrentBall;
            session.NextPositionBX = state.NextPositionBX;
            session.NextPositionBY = state.NextPositionBY;
            session.NextPositionIX = state.NextPositionIX;
            session.NextPositionIY = state.NextPositionIY;
            session.NextPositionNX = state.NextPositionNX;
            session.NextPositionNY = state.NextPositionNY;
            session.NextPositionGX = state.NextPositionGX;
            session.NextPositionGY = state.NextPositionGY;
            session.NextPositionOX = state.NextPositionOX;
            session.NextPositionOY = state.NextPositionOY;
        }

        private bool ResizeFormInitialStateLoadComponents()
        {
            //Ajuste letra B
            lbl_B.Location = new Point(30, 5);

            //Ajuste Letra I
            lbl_I.Location = new Point(350, 5);

            //Ajuste Letra N
            lbl_N.Location = new Point(670, 5);

            //Ajuste Letra G
            lbl_G.Location = new Point(1040, 5);

            //Ajuste Letra O
            lbl_O.Location = new Point(1400, 5);



            //Reposiciona as divisórias
            ptb_Partition1.Location = new Point(255, 150);

            ptb_Partition2.Location = new Point(565, 150);

            ptb_Partition3.Location = new Point(910, 150);

            ptb_Partition4.Location = new Point(1260, 150);


            //Aumenta o tamanho das divisórias
            ptb_Partition1.Size = new Size(10, (Screen.PrimaryScreen.Bounds.Height - 100));

            ptb_Partition2.Size = new Size(10, (Screen.PrimaryScreen.Bounds.Height - 100));

            ptb_Partition3.Size = new Size(10, (Screen.PrimaryScreen.Bounds.Height - 100));

            ptb_Partition4.Size = new Size(10, (Screen.PrimaryScreen.Bounds.Height - 100));


            //Ajusta GroupBox
            grb_Functions.Size = new Size(250, Screen.PrimaryScreen.Bounds.Height - 50);
            grb_Functions.Location = new Point(Screen.PrimaryScreen.Bounds.Width - 250, 34);
            grb_Functions.Padding = new Padding(3, 2, 3, 2);

            //Captura o nome da Igreja
            if (!ValidateAppSettings.ValidateChurchName(this))
            {
                Close();
                return false;
            }

            lbl_NameChurch.Text = ConfigurationManager.AppSettings.Get("nameChurch");
            return true;

        }

        private void ClearBallField()
        {

            this.txb_NumberInserted.Text = "";
            this.txb_NumberInserted.Focus();

        }

        private bool InsertDrawnNumber(int number)
        {

            bool validEntry = true;

            for(int i = 0; i < count; i++)
            {
                if (BallsDrawn[i] == number && validEntry)
                {
                    FormatMessageBox.FormatMessage("Por favor insira um número que não foi sorteado ainda!",MessageBoxButtons.OK);
                    validEntry = false;
                    break;
                }
            }

            if(validEntry)
            {

                Session.Session.Instance.CurrentBall = number;
                this.BallsDrawn[count] = number;
                this.count++;

            }

            return validEntry;

        }

        private void GenerateNewNumberComponent(int number)
        {

            string nameComponent = "lbl_" + number.ToString();

            this.newComponent = new Label();
            SuspendLayout();
            this.newComponent.Font = new Font("Segoe UI", 48F, FontStyle.Bold, GraphicsUnit.Point);
            this.newComponent.ForeColor = ThemeManager.Fore;
            this.newComponent.BackColor = ThemeManager.Back;
            this.newComponent.Location = new Point(GetPosition.GetPositionX(number), GetPosition.GetPositionY(number));
            this.newComponent.Name = nameComponent;
            this.newComponent.Size = new Size(140, 100);
            this.newComponent.TabIndex = 0;
            this.newComponent.Text = number.ToString();
            this.newComponent.DoubleClick += new EventHandler(SelectBallsToBeRemoved);
            this.Controls.Add(this.newComponent);
            this.ResumeLayout(false);

        } 

        private static void UpdateNextPositions(string drawnBall, int number) {

            if (Screen.PrimaryScreen.Bounds.Height < (GetPosition.GetPositionY(number) + 300)) CalculatePosition.CalculatePositionX(drawnBall);
            else CalculatePosition.CalculatePositionY(drawnBall);
        
        }

        private void Btn_Restart_Click(object sender, EventArgs e)
        {
            if (this.BallsDrawn[0] > 0)
            {
                DialogResult result = FormatMessageBox.FormatMessage("Deseja mesmo reiniciar o jogo?");
                if(result == DialogResult.Yes)
                {

                    DropComponents();
                    GetPosition.SetValuesInitialSession();
                    SetInitialValuesBalls();
                    GameStateStore.Clear();
                    this.txb_NumberInserted.Focus();

                }
            }
            else
            {
                FormatMessageBox.FormatMessage("Não é possivel reiniciar sem ter inserido nenhuma bola!",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        private void DropComponents()
        {
            int count = 0;

            foreach (Control control in this.Controls)
            {

                if (!control.Text.Contains('B') && !control.Text.Contains('I') && !control.Text.Contains('N') && !control.Text.Contains('G') && !control.Text.Contains('O') && control is Label)
                {
                    this.labels[count] = control;
                    count++;
                }

            }

            foreach(Control control in this.labels)
            {
                if(control == null) break;

                this.Controls.Remove(control);
                control.Dispose();
            }

        }

        private void SetInitialValuesBalls()
        {

            for(int i=0; i < count; i++)
            {
                this.BallsDrawn[i] = 0;
            }

            for (int i = 0; i < count; i++)
            {
                this.labels[i] = new Control();
            }

            Array.Clear(this.labelsToBeRemove, 0, this.labelsToBeRemove.Length);

            this.count = 0;

        }

        private void Btn_Theme_Click(object sender, EventArgs e)
        {
            ThemeManager.Toggle();
            ThemeManager.Apply(this);
            UpdateThemeButtonText();
            this.txb_NumberInserted.Focus();
        }

        private void UpdateThemeButtonText()
        {
            this.btn_Theme.Text = ThemeManager.IsDark ? "Tema claro" : "Tema escuro";
        }

        private void SelectBallsToBeRemoved(Object sender, EventArgs e)
        {
            Label labelSelected = ((Label)sender);
            if(labelSelected.ForeColor == Color.Red) labelSelected.ForeColor = ThemeManager.Fore;
            else labelSelected.ForeColor = Color.Red;
        }

        private void Btn_Remove_Click(object sender, EventArgs e)
        {

            ValidateSelectedBallsToBeRemoved();

            if (this.labelsToBeRemove[0] is not null)
            {
                DialogResult result = FormatMessageBox.FormatMessage("Deseja mesmo excluir os números selecionados?");
                if (result == DialogResult.Yes) RemoveBalls();
            }
            else
            {
                FormatMessageBox.FormatMessage("Não é possivel remover, pois não tem nenhum número selecionado!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void ValidateSelectedBallsToBeRemoved()
        {
            Array.Clear(this.labelsToBeRemove, 0, this.labelsToBeRemove.Length);
            int count = 0;

            foreach (Control control in this.Controls)
            {

                if (!control.Text.Contains('B') && !control.Text.Contains('I') && !control.Text.Contains('N') && !control.Text.Contains('G') && !control.Text.Contains('O') && control is Label && control.ForeColor == Color.Red)
                {
                    this.labelsToBeRemove[count] = control;
                    count++;
                }

            }
        }

        private void RemoveBalls()
        {

            foreach (Control control in this.labelsToBeRemove)
            {
                if (control == null) break;
                if (control is not Label || control.IsDisposed || !int.TryParse(control.Text, out int number)) continue;

                for (int i = 0; i < this.count; i++)
                {
                    if (this.BallsDrawn[i] != number) continue;

                    for (int j = i; j < this.count - 1; j++)
                    {
                        this.BallsDrawn[j] = this.BallsDrawn[j + 1];
                    }

                    this.count--;
                    this.BallsDrawn[this.count] = 0;
                    break;
                }

                this.Controls.Remove(control);
                control.Dispose();
            }

            Array.Clear(this.labelsToBeRemove, 0, this.labelsToBeRemove.Length);
            RepositionBalls();
            SaveGameState();

        }

        private void SaveGameState()
        {
            var session = Session.Session.Instance;
            var state = new GameState
            {
                BallsDrawn = this.BallsDrawn.Take(this.count).ToArray(),
                CurrentBall = session.CurrentBall,
                NextPositionBX = session.NextPositionBX,
                NextPositionBY = session.NextPositionBY,
                NextPositionIX = session.NextPositionIX,
                NextPositionIY = session.NextPositionIY,
                NextPositionNX = session.NextPositionNX,
                NextPositionNY = session.NextPositionNY,
                NextPositionGX = session.NextPositionGX,
                NextPositionGY = session.NextPositionGY,
                NextPositionOX = session.NextPositionOX,
                NextPositionOY = session.NextPositionOY,
            };

            foreach (Control control in this.Controls)
            {
                if (control is Label && control.Name.StartsWith("lbl_")
                    && int.TryParse(control.Name.Substring(4), out int number)
                    && number >= 1 && number <= 75)
                {
                    state.Labels.Add(new GameLabelState
                    {
                        Number = number,
                        X = control.Location.X,
                        Y = control.Location.Y
                    });
                }
            }

            GameStateStore.Save(state);
        }

        private void RepositionBalls()
        {
            int currentBall = Session.Session.Instance.CurrentBall;
            GetPosition.SetValuesInitialSession();
            Session.Session.Instance.CurrentBall = currentBall;

            for (int i = 0; i < this.count; i++)
            {
                int number = this.BallsDrawn[i];
                Control control = this.Controls["lbl_" + number.ToString()];
                control.Location = new Point(GetPosition.GetPositionX(number), GetPosition.GetPositionY(number));
                UpdateNextPositions(ConvertNumber.ConvertToView(number), number);
            }
        }
    }
}