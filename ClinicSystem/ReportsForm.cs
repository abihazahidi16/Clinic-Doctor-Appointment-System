using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ClinicSystem
{
    public partial class ReportsForm : Form
    {
        Color sidebarColor = ColorTranslator.FromHtml("#1F5C4A");
        Color activeColor = ColorTranslator.FromHtml("#2E7D63");
        string connStr = @"Server=localhost\SQLEXPRESS;Database=ClinicDB;Trusted_Connection=True;";
        ComboBox cmbReport;
        DataGridView grid;
        Label lblCount;
        Panel wrap, holder, formCard, tableCard;

        public ReportsForm()
        {
            InitializeComponent();
            BuildScreen();
            cmbReport.SelectedIndex = 0;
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

        private Button MakeButton(string text, int x, int y, Color color)
        {
            Button b = new Button();
            b.Text = text;
            b.Size = new Size(110, 32);
            b.Location = new Point(x, y);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = color;
            b.ForeColor = Color.White;
            b.Font = new Font("Segoe UI Semibold", 10);
            b.Cursor = Cursors.Hand;
            return b;
        }

        private void AddLabel(Panel parent, string text, int x, int y)
        {
            Label l = new Label();
            l.Text = text;
            l.ForeColor = Color.Gray;
            l.AutoSize = true;
            l.Location = new Point(x, y);
            parent.Controls.Add(l);
        }

        private Panel MakeCard(Panel parent, string titleText, int x, int y, int w, int h)
        {
            Panel card = new Panel();
            card.Size = new Size(w, h);
            card.Location = new Point(x, y);
            card.BackColor = Color.White;
            parent.Controls.Add(card);
            RoundCorners(card, 20);
            card.Resize += (s, e) => RoundCorners(card, 20);

            Panel strip = new Panel();
            strip.Size = new Size(6, 26);
            strip.Location = new Point(0, 16);
            strip.BackColor = activeColor;
            card.Controls.Add(strip);

            Label title = new Label();
            title.Text = titleText;
            title.Font = new Font("Segoe UI Semibold", 13);
            title.ForeColor = ColorTranslator.FromHtml("#1F2D3D");
            title.AutoSize = true;
            title.Location = new Point(22, 16);
            card.Controls.Add(title);
            return card;
        }

        private void BuildScreen()
        {
            Text = "Reports";
            Size = new Size(1200, 750);
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            BackColor = ColorTranslator.FromHtml("#CDE5DA");
            Font = new Font("Segoe UI", 10);

            Panel top = new Panel();
            top.Dock = DockStyle.Top;
            top.Height = 70;
            top.BackColor = sidebarColor;

            wrap = new Panel();
            wrap.Dock = DockStyle.Fill;
            wrap.AutoScroll = true;

            Controls.Add(wrap);
            Controls.Add(top);

            Label title = new Label();
            title.Text = "Reports";
            title.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            title.ForeColor = Color.White;
            title.AutoSize = true;
            title.Location = new Point(25, 16);
            top.Controls.Add(title);

            Button back = MakeButton("Back", 900, 18, activeColor);
            back.Click += (s, e) => Close();
            top.Controls.Add(back);
            top.Resize += (s, e) => back.Left = top.Width - back.Width - 25;

            holder = new Panel();
            holder.Size = new Size(1100, 600);
            holder.BackColor = Color.Transparent;
            wrap.Controls.Add(holder);

            formCard = MakeCard(holder, "Choose a report", 0, 0, 1100, 130);

            AddLabel(formCard, "Report type", 30, 55);
            cmbReport = new ComboBox();
            cmbReport.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbReport.Size = new Size(400, 30);
            cmbReport.Location = new Point(30, 79);
            cmbReport.Items.AddRange(new object[]
            {
                "Appointments per doctor",
                "Appointments by status",
                "Monthly revenue (paid)",
                "Unpaid bills",
                "Most prescribed medicines",
                "Medicine stock",
                "Patients by gender"
            });
            formCard.Controls.Add(cmbReport);

            tableCard = MakeCard(holder, "Report result", 0, 150, 1100, 450);

            lblCount = new Label();
            lblCount.Font = new Font("Segoe UI Semibold", 11);
            lblCount.ForeColor = sidebarColor;
            lblCount.AutoSize = true;
            lblCount.Location = new Point(300, 20);
            tableCard.Controls.Add(lblCount);

            grid = new DataGridView();
            grid.Location = new Point(20, 65);
            grid.Size = new Size(1060, 365);
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersHeight = 36;
            grid.ColumnHeadersDefaultCellStyle.BackColor = activeColor;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = activeColor;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10);
            grid.RowTemplate.Height = 34;
            grid.GridColor = Color.Gainsboro;
            grid.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#DDEFE8");
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
            grid.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F6FAF8");
            tableCard.Controls.Add(grid);

            tableCard.Resize += (s, e) =>
            {
                grid.Size = new Size(tableCard.Width - 40, tableCard.Height - 85);
            };
            wrap.Resize += (s, e) => LayoutHolder();
            LayoutHolder();

            cmbReport.SelectedIndexChanged += (s, e) => ShowReport();
        }

        private void LayoutHolder()
        {
            holder.Height = Math.Max(560, wrap.ClientSize.Height - 50);
            holder.Left = Math.Max(20, (wrap.ClientSize.Width - holder.Width) / 2);
            holder.Top = 25;
            tableCard.Height = holder.Height - 150;
        }

        private void ShowReport()
        {
            string sql = "";
            switch (cmbReport.SelectedIndex)
            {
                case 0:
                    sql = "SELECT d.FullName AS [Doctor], d.Specialization AS [Specialization], COUNT(a.AppointmentID) AS [Appointments] " +
                          "FROM Doctors d LEFT JOIN Appointments a ON a.DoctorID = d.DoctorID " +
                          "GROUP BY d.FullName, d.Specialization ORDER BY COUNT(a.AppointmentID) DESC";
                    break;
                case 1:
                    sql = "SELECT Status AS [Status], COUNT(*) AS [Total] FROM Appointments GROUP BY Status ORDER BY COUNT(*) DESC";
                    break;
                case 2:
                    sql = "SELECT YEAR(PaymentDate) AS [Year], DATENAME(MONTH, PaymentDate) AS [Month], SUM(Amount) AS [Revenue (Rs)] " +
                          "FROM Billing WHERE PaymentStatus = 'Paid' AND PaymentDate IS NOT NULL " +
                          "GROUP BY YEAR(PaymentDate), MONTH(PaymentDate), DATENAME(MONTH, PaymentDate) " +
                          "ORDER BY YEAR(PaymentDate), MONTH(PaymentDate)";
                    break;
                case 3:
                    sql = "SELECT p.FullName AS [Patient], d.FullName AS [Doctor], b.Amount AS [Amount (Rs)], b.PaymentDate AS [Date] " +
                          "FROM Billing b JOIN Appointments a ON b.AppointmentID = a.AppointmentID " +
                          "JOIN Patients p ON a.PatientID = p.PatientID " +
                          "JOIN Doctors d ON a.DoctorID = d.DoctorID " +
                          "WHERE b.PaymentStatus <> 'Paid' ORDER BY b.PaymentDate DESC";
                    break;
                case 4:
                    sql = "SELECT m.MedicineName AS [Medicine], COUNT(*) AS [Times prescribed] " +
                          "FROM Prescriptions pr JOIN Medicines m ON pr.MedicineID = m.MedicineID " +
                          "GROUP BY m.MedicineName ORDER BY COUNT(*) DESC";
                    break;
                case 5:
                    sql = "SELECT MedicineName AS [Medicine], Price AS [Price (Rs)], Stock AS [Stock] FROM Medicines ORDER BY Stock";
                    break;
                case 6:
                    sql = "SELECT Gender AS [Gender], COUNT(*) AS [Patients] FROM Patients GROUP BY Gender ORDER BY COUNT(*) DESC";
                    break;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    SqlDataAdapter da = new SqlDataAdapter(sql, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    grid.DataSource = dt;
                    if (grid.Columns.Contains("Date"))
                    {
                        grid.Columns["Date"].DefaultCellStyle.Format = "yyyy-MM-dd";
                    }
                    lblCount.Text = "Rows: " + dt.Rows.Count + "   |   " + cmbReport.Text;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}