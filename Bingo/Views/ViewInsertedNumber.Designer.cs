namespace Bingo.Views
{
    partial class ViewInsertedNumber
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lbl_Number = new Label();
            SuspendLayout();
            // 
            // lbl_Number
            // 
            lbl_Number.AutoSize = false;
            lbl_Number.Dock = DockStyle.Fill;
            lbl_Number.Font = new Font("Segoe UI", 250F, FontStyle.Bold, GraphicsUnit.Point);
            lbl_Number.Location = new Point(0, 0);
            lbl_Number.Name = "lbl_Number";
            lbl_Number.Size = new Size(1100, 800);
            lbl_Number.TabIndex = 0;
            lbl_Number.Text = "1";
            lbl_Number.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ViewInsertedNumber
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 800);
            Controls.Add(lbl_Number);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ViewInsertedNumber";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Numero Sorteado";
            KeyDown += ViewInsertedNumber_KeyDown;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private Label lbl_Number;
    }
}