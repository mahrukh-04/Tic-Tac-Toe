namespace WinFormsApp1
{
    public partial class Form1 : Form
    {

        int xwin, owin, draw, turn;


        public void newgame()
        {
            turn = 0;
            foreach (Button btn in game_dashboard.Controls)
            {
                btn.Text = " ";
                btn.Enabled = true;
            }
        }
        public void putxo(Button btn)
        {
            turn = turn + 1;
            if (turn % 2 == 0)
            {
                btn.Text = "X";
            }
            else
                btn.Text = "O";
            btn.Enabled = false;
            if (turn < 9)
                checkwin(btn);
            else
            {
                MessageBox.Show("GAME DRAW", " TIC TAC TOE ");
                draw++;
                lbl_draw.Text = draw.ToString();
            }

        }
        public void checkwin(Button btn)
        {
            bool flag = false;
            if (btn_00.Text == btn_01.Text && btn_01.Text == btn_02.Text && btn_00.Text != " ")
                flag = true;

            else if (btn_10.Text == btn_11.Text && btn_11.Text == btn_12.Text && btn_10.Text != " ")
                flag = true;

            else if (btn_20.Text == btn_21.Text && btn_21.Text == btn_22.Text && btn_20.Text != " ")
                flag = true;

            else if (btn_00.Text == btn_10.Text && btn_10.Text == btn_20.Text && btn_00.Text != " ")
                flag = true;

            else if (btn_01.Text == btn_11.Text && btn_11.Text == btn_21.Text && btn_01.Text != " ")
                flag = true;

            else if (btn_02.Text == btn_12.Text && btn_12.Text == btn_22.Text && btn_02.Text != " ")
                flag = true;

            else if (btn_00.Text == btn_11.Text && btn_11.Text == btn_22.Text && btn_00.Text != " ")
                flag = true;

            else if (btn_02.Text == btn_11.Text && btn_11.Text == btn_20.Text && btn_02.Text != " ")
                flag = true;

            if (flag == true)
            {
                if (btn.Text == "X")
                {
                    MessageBox.Show(txt_player1.Text + ", " + "X-WIN", " TIC TAC TOE ");
                    xwin++;
                }
                else
                {
                    MessageBox.Show(txt_player2.Text + ", " + "O-WIN", " TIC TAC TOE ");
                    owin++;
                }
                lbl_xwin.Text = xwin.ToString();
                lbl_owin.Text = owin.ToString();
                foreach (Button b in game_dashboard.Controls)
                {
                    b.Enabled = false;

                }
            }
        }


        public Form1()
        {
            InitializeComponent();
            xwin = 0;
            owin = 0;
            draw = 0;
            turn = 0;

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txt_player1.Text = Form2.Text1;
            txt_player2.Text = Form2.Text2;
            newgame();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btn_new_Click(object sender, EventArgs e)
        {
            newgame();
        }

        private void btn_00_Click(object sender, EventArgs e)
        {
            putxo(btn_00);
        }

        private void btn_01_Click(object sender, EventArgs e)
        {
            putxo(btn_01);
        }

        private void btn_02_Click(object sender, EventArgs e)
        {
            putxo(btn_02);
        }

        private void btn_10_Click(object sender, EventArgs e)
        {
            putxo(btn_10);
        }

        private void btn_11_Click(object sender, EventArgs e)
        {
            putxo(btn_11);
        }

        private void btn_12_Click(object sender, EventArgs e)
        {
            putxo(btn_12);
        }

        private void btn_20_Click(object sender, EventArgs e)
        {
            putxo(btn_20);
        }

        private void btn_21_Click(object sender, EventArgs e)
        {
            putxo(btn_21);
        }

        private void btn_22_Click(object sender, EventArgs e)
        {
            putxo(btn_22);
        }

        private void btn_reset_Click(object sender, EventArgs e)
        {
            xwin = 0;
            owin = 0;
            draw = 0;
            lbl_xwin.Text = "0";
            lbl_owin.Text = "0";
            lbl_draw.Text = "0";
            label4.Text = "";
            label5.Text = "";
            newgame();
        }

        private void btn_quit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure to Quit ?", "TIC TAC TOE", MessageBoxButtons.OKCancel) == DialogResult.OK)
                this.Close();
        }

        private void label6_Click_1(object sender, EventArgs e)
        {

        }

        /*private void tb2_TextChanged(object sender, EventArgs e)
        {
        }*/
    }
}
