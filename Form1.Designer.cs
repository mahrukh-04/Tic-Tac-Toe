namespace WinFormsApp1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lbl_xwin = new Label();
            lbl_owin = new Label();
            lbl_draw = new Label();
            groupBox1 = new GroupBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btn_new = new Button();
            btn_reset = new Button();
            btn_quit = new Button();
            btn_00 = new Button();
            btn_01 = new Button();
            btn_02 = new Button();
            btn_10 = new Button();
            btn_11 = new Button();
            btn_12 = new Button();
            btn_20 = new Button();
            btn_21 = new Button();
            btn_22 = new Button();
            game_dashboard = new GroupBox();
            txt_player1 = new Label();
            txt_player2 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            groupBox1.SuspendLayout();
            game_dashboard.SuspendLayout();
            SuspendLayout();
            // 
            // lbl_xwin
            // 
            lbl_xwin.AutoSize = true;
            lbl_xwin.Location = new Point(99, 32);
            lbl_xwin.Name = "lbl_xwin";
            lbl_xwin.Size = new Size(0, 20);
            lbl_xwin.TabIndex = 3;
            // 
            // lbl_owin
            // 
            lbl_owin.AutoSize = true;
            lbl_owin.Location = new Point(97, 64);
            lbl_owin.Name = "lbl_owin";
            lbl_owin.Size = new Size(0, 20);
            lbl_owin.TabIndex = 4;
            // 
            // lbl_draw
            // 
            lbl_draw.AutoSize = true;
            lbl_draw.Location = new Point(97, 96);
            lbl_draw.Name = "lbl_draw";
            lbl_draw.Size = new Size(0, 20);
            lbl_draw.TabIndex = 5;
            lbl_draw.Click += label6_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(lbl_xwin);
            groupBox1.Controls.Add(lbl_draw);
            groupBox1.Controls.Add(lbl_owin);
            groupBox1.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(54, 138);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(200, 125);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "SCORE BOARD";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(7, 96);
            label3.Name = "label3";
            label3.Size = new Size(48, 17);
            label3.TabIndex = 8;
            label3.Text = "DRAW";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(7, 64);
            label2.Name = "label2";
            label2.Size = new Size(50, 17);
            label2.TabIndex = 7;
            label2.Text = "O-WIN";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(7, 32);
            label1.Name = "label1";
            label1.Size = new Size(48, 17);
            label1.TabIndex = 6;
            label1.Text = "X-WIN";
            // 
            // btn_new
            // 
            btn_new.BackColor = SystemColors.GradientActiveCaption;
            btn_new.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btn_new.Location = new Point(54, 290);
            btn_new.Name = "btn_new";
            btn_new.Size = new Size(209, 34);
            btn_new.TabIndex = 7;
            btn_new.Text = "NEW GAME";
            btn_new.UseVisualStyleBackColor = false;
            btn_new.Click += btn_new_Click;
            // 
            // btn_reset
            // 
            btn_reset.BackColor = SystemColors.GradientActiveCaption;
            btn_reset.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btn_reset.Location = new Point(54, 341);
            btn_reset.Name = "btn_reset";
            btn_reset.Size = new Size(89, 34);
            btn_reset.TabIndex = 8;
            btn_reset.Text = "RESET";
            btn_reset.UseVisualStyleBackColor = false;
            btn_reset.Click += btn_reset_Click;
            // 
            // btn_quit
            // 
            btn_quit.BackColor = SystemColors.GradientActiveCaption;
            btn_quit.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btn_quit.Location = new Point(162, 341);
            btn_quit.Name = "btn_quit";
            btn_quit.Size = new Size(92, 33);
            btn_quit.TabIndex = 9;
            btn_quit.Text = "QUIT";
            btn_quit.UseVisualStyleBackColor = false;
            btn_quit.Click += btn_quit_Click;
            // 
            // btn_00
            // 
            btn_00.BackColor = SystemColors.GradientActiveCaption;
            btn_00.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_00.ForeColor = SystemColors.ControlText;
            btn_00.Location = new Point(19, 22);
            btn_00.Name = "btn_00";
            btn_00.Size = new Size(75, 73);
            btn_00.TabIndex = 10;
            btn_00.UseVisualStyleBackColor = false;
            btn_00.Click += btn_00_Click;
            // 
            // btn_01
            // 
            btn_01.BackColor = SystemColors.GradientActiveCaption;
            btn_01.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_01.Location = new Point(133, 22);
            btn_01.Name = "btn_01";
            btn_01.Size = new Size(75, 73);
            btn_01.TabIndex = 11;
            btn_01.UseVisualStyleBackColor = false;
            btn_01.Click += btn_01_Click;
            // 
            // btn_02
            // 
            btn_02.BackColor = SystemColors.GradientActiveCaption;
            btn_02.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_02.Location = new Point(245, 21);
            btn_02.Name = "btn_02";
            btn_02.Size = new Size(72, 73);
            btn_02.TabIndex = 12;
            btn_02.UseVisualStyleBackColor = false;
            btn_02.Click += btn_02_Click;
            // 
            // btn_10
            // 
            btn_10.BackColor = SystemColors.GradientActiveCaption;
            btn_10.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_10.Location = new Point(19, 125);
            btn_10.Name = "btn_10";
            btn_10.Size = new Size(75, 73);
            btn_10.TabIndex = 13;
            btn_10.UseVisualStyleBackColor = false;
            btn_10.Click += btn_10_Click;
            // 
            // btn_11
            // 
            btn_11.BackColor = SystemColors.GradientActiveCaption;
            btn_11.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_11.Location = new Point(133, 126);
            btn_11.Name = "btn_11";
            btn_11.Size = new Size(75, 73);
            btn_11.TabIndex = 14;
            btn_11.UseVisualStyleBackColor = false;
            btn_11.Click += btn_11_Click;
            // 
            // btn_12
            // 
            btn_12.BackColor = SystemColors.GradientActiveCaption;
            btn_12.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_12.Location = new Point(242, 125);
            btn_12.Name = "btn_12";
            btn_12.Size = new Size(75, 73);
            btn_12.TabIndex = 15;
            btn_12.UseVisualStyleBackColor = false;
            btn_12.Click += btn_12_Click;
            // 
            // btn_20
            // 
            btn_20.BackColor = SystemColors.GradientActiveCaption;
            btn_20.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_20.Location = new Point(19, 234);
            btn_20.Name = "btn_20";
            btn_20.Size = new Size(75, 71);
            btn_20.TabIndex = 16;
            btn_20.UseVisualStyleBackColor = false;
            btn_20.Click += btn_20_Click;
            // 
            // btn_21
            // 
            btn_21.BackColor = SystemColors.GradientActiveCaption;
            btn_21.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_21.Location = new Point(133, 234);
            btn_21.Name = "btn_21";
            btn_21.Size = new Size(75, 71);
            btn_21.TabIndex = 17;
            btn_21.UseVisualStyleBackColor = false;
            btn_21.Click += btn_21_Click;
            // 
            // btn_22
            // 
            btn_22.BackColor = SystemColors.GradientActiveCaption;
            btn_22.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_22.Location = new Point(242, 234);
            btn_22.Name = "btn_22";
            btn_22.Size = new Size(75, 71);
            btn_22.TabIndex = 18;
            btn_22.UseVisualStyleBackColor = false;
            btn_22.Click += btn_22_Click;
            // 
            // game_dashboard
            // 
            game_dashboard.Controls.Add(btn_22);
            game_dashboard.Controls.Add(btn_00);
            game_dashboard.Controls.Add(btn_01);
            game_dashboard.Controls.Add(btn_02);
            game_dashboard.Controls.Add(btn_10);
            game_dashboard.Controls.Add(btn_11);
            game_dashboard.Controls.Add(btn_12);
            game_dashboard.Controls.Add(btn_20);
            game_dashboard.Controls.Add(btn_21);
            game_dashboard.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            game_dashboard.Location = new Point(292, 64);
            game_dashboard.Name = "game_dashboard";
            game_dashboard.Size = new Size(323, 325);
            game_dashboard.TabIndex = 19;
            game_dashboard.TabStop = false;
            game_dashboard.Text = "TIC TAC TOE";
            // 
            // txt_player1
            // 
            txt_player1.AutoSize = true;
            txt_player1.Location = new Point(135, 61);
            txt_player1.Name = "txt_player1";
            txt_player1.Size = new Size(0, 15);
            txt_player1.TabIndex = 0;
            // 
            // txt_player2
            // 
            txt_player2.AutoSize = true;
            txt_player2.Location = new Point(135, 97);
            txt_player2.Name = "txt_player2";
            txt_player2.Size = new Size(0, 15);
            txt_player2.TabIndex = 1;
            txt_player2.Click += label2_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(136, 64);
            label4.Name = "label4";
            label4.Size = new Size(0, 21);
            label4.TabIndex = 19;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(136, 96);
            label5.Name = "label5";
            label5.Size = new Size(0, 21);
            label5.TabIndex = 20;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label6.Location = new Point(54, 64);
            label6.Name = "label6";
            label6.Size = new Size(76, 20);
            label6.TabIndex = 21;
            label6.Text = "PLAYER-X";
            label6.Click += label6_Click_1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label7.Location = new Point(54, 97);
            label7.Name = "label7";
            label7.Size = new Size(78, 20);
            label7.TabIndex = 22;
            label7.Text = "PLAYER-O";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Tan;
            ClientSize = new Size(671, 446);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(game_dashboard);
            Controls.Add(btn_quit);
            Controls.Add(btn_reset);
            Controls.Add(btn_new);
            Controls.Add(groupBox1);
            Controls.Add(txt_player2);
            Controls.Add(txt_player1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            game_dashboard.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lbl_xwin;
        private Label lbl_owin;
        private Label lbl_draw;
        private GroupBox groupBox1;
        private Button btn_new;
        private Button btn_reset;
        private Button btn_quit;
        private Button btn_00;
        private Button btn_01;
        private Button btn_02;
        private Button btn_10;
        private Button btn_11;
        private Button btn_12;
        private Button btn_20;
        private Button btn_21;
        private Button btn_22;
        private GroupBox game_dashboard;
        private Label label1;
        private Label label3;
        private Label label2;
        private Label txt_player1;
        private Label txt_player2;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
    }
}
