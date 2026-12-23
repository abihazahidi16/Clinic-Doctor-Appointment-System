using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ClinicSystem
{
    public partial class LoginForm : Form
    {
        Color sidebarColor = ColorTranslator.FromHtml("#1F5C4A");
        Color activeColor = ColorTranslator.FromHtml("#2E7D63");
        Panel pnlLeft, pnlRight, pnlCard, pnlHeart;
        Label lblBrand, lblTag;
        TextBox tbUser, tbPass;
        Button btnSignIn;

        public LoginForm()
        {
            InitializeComponent();
            BuildDesign();
        }

        private void BuildDesign()
        {
            foreach (Control c in Controls)
            {
                c.Visible = false;
            }
            BackgroundImage = null;
            Text = "Clinic Management System - Login";
            ClientSize = new Size(1000, 620);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = ColorTranslator.FromHtml("#F4F7F6");
            Font = new Font("Segoe UI", 10);

            pnlRight = new Panel();
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.BackColor = ColorTranslator.FromHtml("#CDE5DA");
            Controls.Add(pnlRight);

            pnlLeft = new Panel();
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Width = 420;
            pnlLeft.BackColor = sidebarColor;
            Controls.Add(pnlLeft);

            pnlHeart = new Panel();
            pnlHeart.Size = new Size(100, 96);
            pnlHeart.BackColor = sidebarColor;
            pnlHeart.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.ScaleTransform(1.5f, 1.5f);
                GraphicsPath hp = new GraphicsPath();
                hp.AddBezier(32, 56, -12, 24, 8, -4, 32, 16);
                hp.AddBezier(32, 16, 56, -4, 76, 24, 32, 56);
                hp.CloseFigure();
                e.Graphics.FillPath(Brushes.White, hp);
                using (SolidBrush cross = new SolidBrush(sidebarColor))
                {
                    e.Graphics.FillRectangle(cross, 21, 29, 22, 6);
                    e.Graphics.FillRectangle(cross, 29, 21, 6, 22);
                }
            };
            pnlLeft.Controls.Add(pnlHeart);

            lblBrand = new Label();
            lblBrand.Text = "Clinic / Doctor" + Environment.NewLine + "Appointment System";
            lblBrand.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblBrand.ForeColor = Color.White;
            lblBrand.AutoSize = false;
            lblBrand.Height = 80;
            lblBrand.TextAlign = ContentAlignment.MiddleCenter;
            pnlLeft.Controls.Add(lblBrand);

            lblTag = new Label();
            lblTag.Text = "Manage patients, doctors and appointments";
            lblTag.Font = new Font("Segoe UI", 10);
            lblTag.ForeColor = ColorTranslator.FromHtml("#CDE5DA");
            lblTag.AutoSize = false;
            lblTag.Height = 40;
            lblTag.TextAlign = ContentAlignment.MiddleCenter;
            pnlLeft.Controls.Add(lblTag);

            pnlCard = new Panel();
            pnlCard.Size = new Size(420, 420);
            pnlCard.BackColor = Color.White;
            pnlRight.Controls.Add(pnlCard);
            RoundCorners(pnlCard, 20);

            Label lblWelcome = new Label();
            lblWelcome.Text = "Welcome back";
            lblWelcome.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblWelcome.ForeColor = ColorTranslator.FromHtml("#1F2D3D");
            lblWelcome.AutoSize = true;
            lblWelcome.Location = new Point(38, 32);
            pnlCard.Controls.Add(lblWelcome);

            Label lblSub = new Label();
            lblSub.Text = "Please login to continue";
            lblSub.ForeColor = Color.Gray;
            lblSub.AutoSize = true;
            lblSub.Location = new Point(42, 80);
            pnlCard.Controls.Add(lblSub);

            Label lblU = new Label();
            lblU.Text = "Username";
            lblU.ForeColor = Color.Gray;
            lblU.AutoSize = true;
            lblU.Location = new Point(42, 125);
            pnlCard.Controls.Add(lblU);

            tbUser = new TextBox();
            tbUser.Font = new Font("Segoe UI", 12);
            tbUser.BorderStyle = BorderStyle.FixedSingle;
            tbUser.Size = new Size(340, 32);
            tbUser.Location = new Point(40, 150);
            pnlCard.Controls.Add(tbUser);

            Label lblP = new Label();
            lblP.Text = "Password";
            lblP.ForeColor = Color.Gray;
            lblP.AutoSize = true;
            lblP.Location = new Point(42, 205);
            pnlCard.Controls.Add(lblP);

            tbPass = new TextBox();
            tbPass.Font = new Font("Segoe UI", 12);
            tbPass.BorderStyle = BorderStyle.FixedSingle;
            tbPass.Size = new Size(340, 32);
            tbPass.Location = new Point(40, 230);
            tbPass.UseSystemPasswordChar = true;
            pnlCard.Controls.Add(tbPass);

            CheckBox chkShow = new CheckBox();
            chkShow.Text = "Show password";
            chkShow.ForeColor = Color.Gray;
            chkShow.AutoSize = true;
            chkShow.Location = new Point(42, 278);
            chkShow.CheckedChanged += (s, e) => tbPass.UseSystemPasswordChar = !chkShow.Checked;
            pnlCard.Controls.Add(chkShow);

            btnSignIn = new Button();
            btnSignIn.Text = "Login";
            btnSignIn.Size = new Size(340, 46);
            btnSignIn.Location = new Point(40, 325);
            btnSignIn.FlatStyle = FlatStyle.Flat;
            btnSignIn.FlatAppearance.BorderSize = 0;
            btnSignIn.BackColor = activeColor;
            btnSignIn.ForeColor = Color.White;
            btnSignIn.Font = new Font("Segoe UI Semibold", 12);
            btnSignIn.Cursor = Cursors.Hand;
            btnSignIn.MouseEnter += (s, e) => btnSignIn.BackColor = sidebarColor;
            btnSignIn.MouseLeave += (s, e) => btnSignIn.BackColor = activeColor;
            btnSignIn.Click += (s, e) => SignIn();
            pnlCard.Controls.Add(btnSignIn);
            AcceptButton = btnSignIn;

            pnlLeft.Resize += (s, e) => LayoutLeft();
            pnlRight.Resize += (s, e) => LayoutRight();
            LayoutLeft();
            LayoutRight();

            VisibleChanged += (s, e) =>
            {
                if (Visible)
                {
                    tbUser.Clear();
                    tbPass.Clear();
                    tbUser.Focus();
                }
            };
        }

        private void RoundCorners(Control c, int r)
        {
            GraphicsPath p = new GraphicsPath();
            p.AddArc(0, 0, r, r, 180, 90);
            p.AddArc(c.Width - r, 0, r, r, 270, 90);
            p.AddArc(c.Width - r, c.Height - r, r, r, 0, 90);
            p.AddArc(0, c.Height - r, r, r, 90, 90);
            p.CloseFigure();
            c.Region = new Region(p);
        }

        private void LayoutLeft()
        {
            pnlHeart.Left = (pnlLeft.Width - pnlHeart.Width) / 2;
            pnlHeart.Top = Math.Max(30, pnlLeft.Height / 2 - 150);
            lblBrand.Left = 0;
            lblBrand.Width = pnlLeft.Width;
            lblBrand.Top = pnlHeart.Bottom + 20;
            lblTag.Left = 0;
            lblTag.Width = pnlLeft.Width;
            lblTag.Top = lblBrand.Bottom + 10;
        }

        private void LayoutRight()
        {
            pnlCard.Left = (pnlRight.Width - pnlCard.Width) / 2;
            pnlCard.Top = Math.Max(20, (pnlRight.Height - pnlCard.Height) / 2);
        }

        private void SignIn()
        {
            if (tbUser.Text.Trim() == "" || tbPass.Text == "")
            {
                MessageBox.Show("Please enter username and password.");
                return;
            }
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = "SELECT COUNT(*) FROM Users WHERE Username=@u AND Password=@p";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@u", tbUser.Text.Trim());
                    cmd.Parameters.AddWithValue("@p", tbPass.Text);
                    con.Open();
                    int count = (int)cmd.ExecuteScalar();
                    if (count > 0)
                    {
                        DashboardForm m = new DashboardForm();
                        m.FormClosed += (s, e) =>
                        {
                            if (!Visible)
                            {
                                Application.Exit();
                            }
                        };
                        m.Show();
                        Hide();
                    }
                    else
                    {
                        MessageBox.Show("Invalid username or password");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            SignIn();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void lblPassword_Click(object sender, EventArgs e)
        {
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
        }
    }
}