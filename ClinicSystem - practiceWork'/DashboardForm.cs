using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Charting = System.Windows.Forms.DataVisualization.Charting;

namespace ClinicSystem
{
    public partial class DashboardForm : Form
    {
        Panel sidebar = new Panel();
        Panel topBar = new Panel();
        Panel content = new Panel();
        Color sidebarColor = ColorTranslator.FromHtml("#1F5C4A");
        Color activeColor = ColorTranslator.FromHtml("#2E7D63");
        Label lblPatientsNum, lblAppointmentsNum, lblDoctorsNum, lblPrescriptionsNum, lblDate;
        string connStr = @"Server=localhost\SQLEXPRESS;Database=ClinicDB;Trusted_Connection=True;";

        public DashboardForm()
        {
            InitializeComponent();
            BuildLayout();
            BuildContent();
        }

        private void BuildLayout()
        {
            Text = "Clinic Management System";
            Size = new Size(1280, 760);
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            BackColor = ColorTranslator.FromHtml("#F4F7F6");
            Font = new Font("Segoe UI", 10);

            content.Dock = DockStyle.Fill;
            content.AutoScroll = true;
            topBar.Dock = DockStyle.Top;
            topBar.Height = 70;
            topBar.BackColor = Color.White;
            sidebar.Dock = DockStyle.Left;
            sidebar.Width = 230;
            sidebar.BackColor = sidebarColor;

            Controls.Add(content);
            Controls.Add(topBar);
            Controls.Add(sidebar);

            Panel heart = new Panel();
            heart.Size = new Size(64, 60);
            heart.Location = new Point(83, 18);
            heart.BackColor = sidebarColor;
            heart.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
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
            sidebar.Controls.Add(heart);

            Label logo = new Label();
            logo.Text = "Clinic / Doctor" + Environment.NewLine + "Appointment System";
            logo.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            logo.ForeColor = Color.White;
            logo.AutoSize = false;
            logo.Size = new Size(230, 50);
            logo.TextAlign = ContentAlignment.MiddleCenter;
            logo.Location = new Point(0, 86);
            sidebar.Controls.Add(logo);

            string[] names = { "Dashboard", "Patients", "Doctors", "Schedule", "Appointments", "Prescriptions", "Medicines", "Payments", "Reports", "Logout" };
            for (int i = 0; i < names.Length; i++)
            {
                Button b = new Button();
                b.Name = "btn" + names[i];
                b.Text = names[i];
                b.Size = new Size(230, 46);
                b.Location = new Point(0, 155 + i * 50);
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.ForeColor = Color.White;
                b.Font = new Font("Segoe UI", 11);
                b.TextAlign = ContentAlignment.MiddleLeft;
                b.Padding = new Padding(25, 0, 0, 0);
                b.Cursor = Cursors.Hand;
                b.BackColor = names[i] == "Dashboard" ? activeColor : sidebarColor;
                b.MouseEnter += (s, e) => b.BackColor = activeColor;
                b.MouseLeave += (s, e) => b.BackColor = b.Name == "btnDashboard" ? activeColor : sidebarColor;
                b.Click += NavClick;
                sidebar.Controls.Add(b);
            }

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(320, 30);
            txtSearch.Location = new Point(25, 22);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            topBar.Controls.Add(txtSearch);

            Label hint = new Label();
            hint.Text = "Search patient, press Enter";
            hint.ForeColor = Color.Gray;
            hint.AutoSize = true;
            hint.Location = new Point(360, 27);
            topBar.Controls.Add(hint);

            txtSearch.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    string text = txtSearch.Text.Trim();
                    txtSearch.Clear();
                    OpenScreen(new PatientsForm(text));
                }
            };

            Button btnAdd = new Button();
            btnAdd.Text = "+ Add patient";
            btnAdd.Size = new Size(140, 38);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.BackColor = activeColor;
            btnAdd.ForeColor = Color.White;
            btnAdd.Font = new Font("Segoe UI Semibold", 10);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.Top = 16;
            btnAdd.Left = 800;
            btnAdd.Click += (s, e) => OpenScreen(new PatientsForm());
            topBar.Controls.Add(btnAdd);
            topBar.Resize += (s, e) => btnAdd.Left = topBar.Width - btnAdd.Width - 25;

            content.Resize += (s, e) =>
            {
                if (lblDate != null && !lblDate.IsDisposed)
                {
                    lblDate.Left = content.Width - lblDate.Width - 25;
                }
            };
        }

        private void BuildContent()
        {
            while (content.Controls.Count > 0)
            {
                content.Controls[0].Dispose();
            }

            Label lblGreeting = new Label();
            lblGreeting.Text = "Dashboard";
            lblGreeting.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblGreeting.ForeColor = ColorTranslator.FromHtml("#1F2D3D");
            lblGreeting.AutoSize = true;
            lblGreeting.Location = new Point(25, 20);
            content.Controls.Add(lblGreeting);

            Label lblSub = new Label();
            lblSub.Text = "Here is the latest update of our clinic.";
            lblSub.ForeColor = Color.Gray;
            lblSub.AutoSize = true;
            lblSub.Location = new Point(28, 62);
            content.Controls.Add(lblSub);

            lblDate = new Label();
            lblDate.Text = DateTime.Now.ToString("dddd, d MMMM yyyy");
            lblDate.Font = new Font("Segoe UI Semibold", 11);
            lblDate.ForeColor = sidebarColor;
            lblDate.AutoSize = true;
            lblDate.Top = 30;
            content.Controls.Add(lblDate);
            lblDate.Left = content.Width - lblDate.Width - 25;

            BuildCards();
            BuildChart();
            BuildToday();
            BuildBalance();
            BuildAvailability();
            BuildRecentPrescriptions();
            LoadNumbers();
        }

        private void OpenScreen(Form f)
        {
            Hide();
            f.ShowDialog();
            Show();
            BuildContent();
        }

        private void NavClick(object sender, EventArgs e)
        {
            string name = ((Button)sender).Text;
            if (name == "Logout")
            {
                bool found = false;
                foreach (Form f in Application.OpenForms)
                {
                    if (f is LoginForm)
                    {
                        f.Show();
                        found = true;
                        break;
                    }
                }
                if (!found)
                {
                    new LoginForm().Show();
                }
                Close();
            }
            else if (name == "Patients")
            {
                OpenScreen(new PatientsForm());
            }
            else if (name == "Doctors")
            {
                OpenScreen(new DoctorsForm());
            }
            else if (name == "Appointments")
            {
                OpenScreen(new AppointmentsForm());
            }
            else if (name == "Prescriptions")
            {
                OpenScreen(new PrescriptionsForm());
            }
            else if (name == "Schedule")
            {
                OpenScreen(new DoctorScheduleForm());
            }
            else if (name == "Medicines")
            {
                OpenScreen(new MedicinesForm());
            }
            else if (name == "Payments")
            {
                OpenScreen(new PaymentsForm());
            }
            else if (name == "Reports")
            {
                OpenScreen(new ReportsForm());
            }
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

        private Panel MakeBox(string titleText, int x, int y, int w, int h)
        {
            Panel box = new Panel();
            box.Size = new Size(w, h);
            box.Location = new Point(x, y);
            box.BackColor = Color.White;
            content.Controls.Add(box);
            RoundCorners(box, 20);

            Label title = new Label();
            title.Text = titleText;
            title.Font = new Font("Segoe UI Semibold", 13);
            title.ForeColor = ColorTranslator.FromHtml("#1F2D3D");
            title.AutoSize = true;
            title.Location = new Point(20, 15);
            box.Controls.Add(title);
            return box;
        }

        private DataGridView MakeGrid(Panel box, int w, int h)
        {
            DataGridView grid = new DataGridView();
            grid.Location = new Point(15, 55);
            grid.Size = new Size(w, h);
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersHeight = 32;
            grid.ColumnHeadersDefaultCellStyle.BackColor = activeColor;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = activeColor;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10);
            grid.RowTemplate.Height = 30;
            grid.GridColor = Color.Gainsboro;
            grid.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#DDEFE8");
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
            box.Controls.Add(grid);
            return grid;
        }

        private void FillGrid(DataGridView grid, string sql)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    SqlDataAdapter da = new SqlDataAdapter(sql, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    grid.DataSource = dt;
                    grid.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BuildCards()
        {
            lblPatientsNum = MakeCard("Total Patients", 25, true);
            lblAppointmentsNum = MakeCard("Total Appointments", 275, false);
            lblDoctorsNum = MakeCard("Total Doctors", 525, false);
            lblPrescriptionsNum = MakeCard("Total Prescriptions", 775, false);
        }

        private Label MakeCard(string title, int x, bool solid)
        {
            Panel card = new Panel();
            card.Size = new Size(230, 120);
            card.Location = new Point(x, 110);
            card.BackColor = solid ? activeColor : Color.White;
            content.Controls.Add(card);
            RoundCorners(card, 20);

            Label num = new Label();
            num.Text = "0";
            num.Font = new Font("Segoe UI", 28, FontStyle.Bold);
            num.ForeColor = solid ? Color.White : sidebarColor;
            num.AutoSize = true;
            num.Location = new Point(18, 15);
            card.Controls.Add(num);

            Label t = new Label();
            t.Text = title;
            t.Font = new Font("Segoe UI Semibold", 11);
            t.ForeColor = solid ? Color.White : Color.Gray;
            t.AutoSize = true;
            t.Location = new Point(20, 80);
            card.Controls.Add(t);

            return num;
        }

        private void BuildChart()
        {
            Panel box = MakeBox("Patient statistics", 25, 255, 560, 280);

            Charting.Chart chart = new Charting.Chart();
            chart.Location = new Point(15, 50);
            chart.Size = new Size(530, 215);
            chart.BackColor = Color.White;

            Charting.ChartArea area = new Charting.ChartArea();
            area.BackColor = Color.White;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.Interval = 1;
            area.AxisY.MajorGrid.LineColor = Color.Gainsboro;
            area.AxisY.LabelStyle.Format = "0";
            chart.ChartAreas.Add(area);

            Charting.Series series = new Charting.Series("Appointments");
            series.ChartType = Charting.SeriesChartType.SplineArea;
            series.Color = Color.FromArgb(90, 46, 125, 99);
            series.BorderColor = activeColor;
            series.BorderWidth = 3;

            string[] months = { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };
            int[] counts = new int[12];
            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT MONTH(AppointmentDate), COUNT(*) FROM Appointments WHERE YEAR(AppointmentDate) = YEAR(GETDATE()) GROUP BY MONTH(AppointmentDate)", con);
                    SqlDataReader rd = cmd.ExecuteReader();
                    while (rd.Read())
                    {
                        counts[rd.GetInt32(0) - 1] = rd.GetInt32(1);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            for (int i = 0; i < 12; i++)
            {
                series.Points.AddXY(months[i], counts[i]);
            }
            chart.Series.Add(series);
            box.Controls.Add(chart);
        }

        private void BuildToday()
        {
            Panel box = MakeBox("Today's appointments", 605, 255, 400, 280);
            DataGridView grid = MakeGrid(box, 370, 210);
            string sql = "SELECT CONVERT(VARCHAR(5), a.AppointmentTime, 108) AS [Time], p.FullName AS [Patient], d.FullName AS [Doctor] " +
                         "FROM Appointments a " +
                         "JOIN Patients p ON a.PatientID = p.PatientID " +
                         "JOIN Doctors d ON a.DoctorID = d.DoctorID " +
                         "WHERE a.AppointmentDate = CAST(GETDATE() AS DATE) " +
                         "ORDER BY a.AppointmentTime";
            FillGrid(grid, sql);
        }

        private void BuildBalance()
        {
            Panel box = MakeBox("Balance", 25, 555, 310, 175);

            decimal paid = 0;
            decimal unpaid = 0;
            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT ISNULL(SUM(CASE WHEN PaymentStatus = 'Paid' THEN Amount END), 0), ISNULL(SUM(CASE WHEN PaymentStatus <> 'Paid' THEN Amount END), 0) FROM Billing", con);
                    SqlDataReader rd = cmd.ExecuteReader();
                    if (rd.Read())
                    {
                        paid = rd.GetDecimal(0);
                        unpaid = rd.GetDecimal(1);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            int percent = (paid + unpaid) == 0 ? 0 : (int)Math.Round(paid * 100 / (paid + unpaid));

            Panel ring = new Panel();
            ring.Size = new Size(100, 100);
            ring.Location = new Point(20, 55);
            ring.BackColor = Color.White;
            ring.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle r = new Rectangle(8, 8, 84, 84);
                using (Pen back = new Pen(Color.Gainsboro, 10))
                using (Pen front = new Pen(activeColor, 10))
                {
                    front.StartCap = LineCap.Round;
                    front.EndCap = LineCap.Round;
                    e.Graphics.DrawEllipse(back, r);
                    if (percent > 0)
                    {
                        e.Graphics.DrawArc(front, r, -90, 360f * percent / 100f);
                    }
                }
                using (Font f = new Font("Segoe UI", 14, FontStyle.Bold))
                {
                    TextRenderer.DrawText(e.Graphics, percent + "%", f, new Rectangle(0, 0, 100, 100), sidebarColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
            };
            box.Controls.Add(ring);

            Label t1 = new Label();
            t1.Text = "Total collected";
            t1.ForeColor = Color.Gray;
            t1.AutoSize = true;
            t1.Location = new Point(140, 60);
            box.Controls.Add(t1);

            Label v1 = new Label();
            v1.Text = "Rs " + paid.ToString("N0");
            v1.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            v1.ForeColor = sidebarColor;
            v1.AutoSize = true;
            v1.Location = new Point(140, 80);
            box.Controls.Add(v1);

            Label t2 = new Label();
            t2.Text = "Unpaid";
            t2.ForeColor = Color.Gray;
            t2.AutoSize = true;
            t2.Location = new Point(140, 112);
            box.Controls.Add(t2);

            Label v2 = new Label();
            v2.Text = "Rs " + unpaid.ToString("N0");
            v2.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            v2.ForeColor = Color.FromArgb(230, 126, 34);
            v2.AutoSize = true;
            v2.Location = new Point(140, 132);
            box.Controls.Add(v2);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void BuildAvailability()
        {
            Panel box = MakeBox("Doctors available today", 360, 555, 310, 175);
            DataGridView grid = MakeGrid(box, 280, 105);
            string sql = "SELECT d.FullName AS [Doctor], CONVERT(VARCHAR(5), s.StartTime, 108) AS [From], CONVERT(VARCHAR(5), s.EndTime, 108) AS [To] " +
                         "FROM DoctorSchedule s " +
                         "JOIN Doctors d ON s.DoctorID = d.DoctorID " +
                         "WHERE s.DayOfWeek = DATENAME(WEEKDAY, GETDATE())";
            FillGrid(grid, sql);
        }

        private void BuildRecentPrescriptions()
        {
            Panel box = MakeBox("Recent prescriptions", 695, 555, 310, 175);
            DataGridView grid = MakeGrid(box, 280, 105);
            string sql = "SELECT TOP 5 p.FullName AS [Patient], m.MedicineName AS [Medicine], pr.Dosage AS [Dosage] " +
                         "FROM Prescriptions pr " +
                         "JOIN Appointments a ON pr.AppointmentID = a.AppointmentID " +
                         "JOIN Patients p ON a.PatientID = p.PatientID " +
                         "JOIN Medicines m ON pr.MedicineID = m.MedicineID " +
                         "ORDER BY pr.PrescriptionID DESC";
            FillGrid(grid, sql);
        }

        private int CountRows(string table)
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM " + table, con);
                return (int)cmd.ExecuteScalar();
            }
        }

        private void LoadNumbers()
        {
            try
            {
                lblPatientsNum.Text = CountRows("Patients").ToString();
                lblAppointmentsNum.Text = CountRows("Appointments").ToString();
                lblDoctorsNum.Text = CountRows("Doctors").ToString();
                lblPrescriptionsNum.Text = CountRows("Prescriptions").ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}