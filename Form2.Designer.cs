namespace WinFormsApp1
{
    partial class Form2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            txt_box2 = new TextBox();
            txt_box1 = new TextBox();
            txt_player2 = new Label();
            txt_player1 = new Label();
            button1 = new Button();
            label1 = new Label();
            button2 = new Button();
            SuspendLayout();
            // 
            // txt_box2
            // 
            txt_box2.BackColor = SystemColors.GradientActiveCaption;
            txt_box2.Location = new Point(263, 220);
            txt_box2.Multiline = true;
            txt_box2.Name = "txt_box2";
            txt_box2.Size = new Size(203, 23);
            txt_box2.TabIndex = 25;
            txt_box2.TextChanged += txt_box2_TextChanged;
            // 
            // txt_box1
            // 
            txt_box1.BackColor = SystemColors.GradientActiveCaption;
            txt_box1.Location = new Point(263, 176);
            txt_box1.Multiline = true;
            txt_box1.Name = "txt_box1";
            txt_box1.Size = new Size(203, 23);
            txt_box1.TabIndex = 24;
            txt_box1.TextChanged += txt_box1_TextChanged;
            // 
            // txt_player2
            // 
            txt_player2.AutoSize = true;
            txt_player2.BackColor = SystemColors.ActiveCaption;
            txt_player2.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            txt_player2.Location = new Point(174, 219);
            txt_player2.Name = "txt_player2";
            txt_player2.Size = new Size(78, 20);
            txt_player2.TabIndex = 23;
            txt_player2.Text = "PLAYER-O";
            // 
            // txt_player1
            // 
            txt_player1.AutoSize = true;
            txt_player1.BackColor = SystemColors.ActiveCaption;
            txt_player1.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            txt_player1.Location = new Point(174, 179);
            txt_player1.Name = "txt_player1";
            txt_player1.Size = new Size(76, 20);
            txt_player1.TabIndex = 22;
            txt_player1.Text = "PLAYER-X";
            // 
            // button1
            // 
            button1.BackColor = SystemColors.GradientActiveCaption;
            button1.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            button1.Location = new Point(263, 312);
            button1.Name = "button1";
            button1.Size = new Size(147, 53);
            button1.TabIndex = 26;
            button1.Text = "PLAY";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.GradientActiveCaption;
            label1.Font = new Font("Segoe UI Semibold", 36F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(174, 45);
            label1.Name = "label1";
            label1.Size = new Size(304, 65);
            label1.TabIndex = 27;
            label1.Text = "TIC TAC TOE";
            // 
            // button2
            // 
            button2.BackColor = SystemColors.GradientActiveCaption;
            button2.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(612, 12);
            button2.Name = "button2";
            button2.Size = new Size(48, 42);
            button2.TabIndex = 28;
            button2.Text = "X";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientActiveCaption;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(672, 450);
            Controls.Add(button2);
            Controls.Add(label1);
            Controls.Add(button1);
            Controls.Add(txt_box2);
            Controls.Add(txt_box1);
            Controls.Add(txt_player2);
            Controls.Add(txt_player1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form2";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form2";
            Load += Form2_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txt_box2;
        private TextBox txt_box1;
        private Label txt_player2;
        private Label txt_player1;
        private Button button1;
        private Label label1;
        private Button button2;
    }
}