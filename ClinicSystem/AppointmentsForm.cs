using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ClinicSystem
{
    public partial class AppointmentsForm : Form
    {
        Color sidebarColor = ColorTranslator.FromHtml("#1F5C4A");
        Color activeColor = ColorTranslator.FromHtml("#2E7D63");
        string connStr = @"Server=localhost\SQLEXPRESS;Database=ClinicDB;Trusted_Connection=True;";
        ComboBox cmbPatient, cmbDoctor, cmbStatus;
        DateTimePicker dtpDate, dtpTime;
        TextBox txtSearch;
        DataGridView grid;
        Label lblCount;
        Panel wrap, holder, formCard, tableCard;
        int selectedId = 0;

        public AppointmentsForm()
        {
            InitializeComponent();
            BuildScreen();
            LoadCombos();
            LoadAppointments("");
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

        private ComboBox AddCombo(Panel parent, string label, int x, int y, int w)
        {
            AddLabel(parent, label, x, y);
            ComboBox c = new ComboBox();
            c.DropDownStyle = ComboBoxStyle.DropDownList;
            c.Size = new Size(w, 30);
            c.Location = new Point(x, y + 24);
            parent.Controls.Add(c);
            return c;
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
            Text = "Appointments";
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
            title.Text = "Appointments";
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

            formCard = MakeCard(holder, "Book appointment", 0, 0, 1100, 215);

            cmbPatient = AddCombo(formCard, "Patient", 30, 55, 190);
            cmbDoctor = AddCombo(formCard, "Doctor", 240, 55, 190);

            AddLabel(formCard, "Date", 450, 55);
            dtpDate = new DateTimePicker();
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Size = new Size(190, 30);
            dtpDate.Location = new Point(450, 79);
            formCard.Controls.Add(dtpDate);

            AddLabel(formCard, "Time", 660, 55);
            dtpTime = new DateTimePicker();
            dtpTime.Format = DateTimePickerFormat.Custom;
            dtpTime.CustomFormat = "HH:mm";
            dtpTime.ShowUpDown = true;
            dtpTime.Size = new Size(190, 30);
            dtpTime.Location = new Point(660, 79);
            dtpTime.Value = DateTime.Today.AddHours(9);
            formCard.Controls.Add(dtpTime);

            cmbStatus = AddCombo(formCard, "Status", 870, 55, 190);
            cmbStatus.Items.AddRange(new object[] { "Pending", "Completed", "Cancelled" });
            cmbStatus.SelectedIndex = 0;

            Button add = MakeButton("Add", 570, 149, activeColor);
            Button update = MakeButton("Update", 690, 149, Color.FromArgb(52, 152, 219));
            Button delete = MakeButton("Delete", 810, 149, Color.FromArgb(231, 76, 60));
            Button clear = MakeButton("Clear", 930, 149, Color.Gray);
            formCard.Controls.Add(add);
            formCard.Controls.Add(update);
            formCard.Controls.Add(delete);
            formCard.Controls.Add(clear);

            tableCard = MakeCard(holder, "Appointment list", 0, 235, 1100, 365);

            AddLabel(tableCard, "Search", 300, 21);
            txtSearch = new TextBox();
            txtSearch.Size = new Size(300, 30);
            txtSearch.Location = new Point(360, 17);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            tableCard.Controls.Add(txtSearch);

            lblCount = new Label();
            lblCount.Font = new Font("Segoe UI Semibold", 11);
            lblCount.ForeColor = sidebarColor;
            lblCount.AutoSize = true;
            lblCount.Location = new Point(700, 20);
            tableCard.Controls.Add(lblCount);

            grid = new DataGridView();
            grid.Location = new Point(20, 65);
            grid.Size = new Size(1060, 280);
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

            txtSearch.TextChanged += (s, e) => LoadAppointments(txtSearch.Text);
            grid.CellClick += Grid_CellClick;
            add.Click += (s, e) => SaveAppointment(true);
            update.Click += (s, e) => SaveAppointment(false);
            delete.Click += (s, e) => DeleteAppointment();
            clear.Click += (s, e) => ClearFields();
        }

        private void LayoutHolder()
        {
            holder.Height = Math.Max(560, wrap.ClientSize.Height - 50);
            holder.Left = Math.Max(20, (wrap.ClientSize.Width - holder.Width) / 2);
            holder.Top = 25;
            tableCard.Height = holder.Height - 235;
        }

        private void LoadCombos()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    DataTable dp = new DataTable();
                    new SqlDataAdapter("SELECT PatientID, FullName FROM Patients ORDER BY FullName", con).Fill(dp);
                    cmbPatient.DataSource = dp;
                    cmbPatient.DisplayMember = "FullName";
                    cmbPatient.ValueMember = "PatientID";

                    DataTable dd = new DataTable();
                    new SqlDataAdapter("SELECT DoctorID, FullName FROM Doctors ORDER BY FullName", con).Fill(dd);
                    cmbDoctor.DataSource = dd;
                    cmbDoctor.DisplayMember = "FullName";
                    cmbDoctor.ValueMember = "DoctorID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadAppointments(string search)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    string sql = "SELECT a.AppointmentID, a.PatientID, a.DoctorID, p.FullName AS [Patient], d.FullName AS [Doctor], " +
                                 "a.AppointmentDate AS [Date], CONVERT(VARCHAR(5), a.AppointmentTime, 108) AS [Time], a.Status AS [Status] " +
                                 "FROM Appointments a " +
                                 "JOIN Patients p ON a.PatientID = p.PatientID " +
                                 "JOIN Doctors d ON a.DoctorID = d.DoctorID " +
                                 "WHERE p.FullName LIKE @s OR d.FullName LIKE @s OR a.Status LIKE @s " +
                                 "ORDER BY a.AppointmentDate DESC, a.AppointmentTime";
                    SqlDataAdapter da = new SqlDataAdapter(sql, con);
                    da.SelectCommand.Parameters.AddWithValue("@s", "%" + search + "%");
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    grid.DataSource = dt;
                    grid.Columns["AppointmentID"].Visible = false;
                    grid.Columns["PatientID"].Visible = false;
                    grid.Columns["DoctorID"].Visible = false;
                    grid.Columns["Date"].DefaultCellStyle.Format = "yyyy-MM-dd";
                    lblCount.Text = "Total appointments: " + dt.Rows.Count;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            DataGridViewRow r = grid.Rows[e.RowIndex];
            selectedId = Convert.ToInt32(r.Cells["AppointmentID"].Value);
            cmbPatient.SelectedValue = Convert.ToInt32(r.Cells["PatientID"].Value);
            cmbDoctor.SelectedValue = Convert.ToInt32(r.Cells["DoctorID"].Value);
            dtpDate.Value = Convert.ToDateTime(r.Cells["Date"].Value);
            dtpTime.Value = DateTime.Today.Add(TimeSpan.Parse(r.Cells["Time"].Value.ToString()));
            cmbStatus.Text = r.Cells["Status"].Value.ToString();
        }

        private void SaveAppointment(bool isNew)
        {
            if (cmbPatient.SelectedValue == null || cmbDoctor.SelectedValue == null)
            {
                MessageBox.Show("Please choose a patient and a doctor.");
                return;
            }
            if (!isNew && selectedId == 0)
            {
                MessageBox.Show("Please select an appointment from the table first.");
                return;
            }
            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();

                    SqlCommand chk = new SqlCommand("SELECT COUNT(*) FROM Appointments WHERE DoctorID = @d AND AppointmentDate = @dt AND AppointmentTime = @t AND AppointmentID <> @id", con);
                    chk.Parameters.AddWithValue("@d", cmbDoctor.SelectedValue);
                    chk.Parameters.AddWithValue("@dt", dtpDate.Value.Date);
                    chk.Parameters.AddWithValue("@t", dtpTime.Value.ToString("HH:mm"));
                    chk.Parameters.AddWithValue("@id", isNew ? 0 : selectedId);
                    if ((int)chk.ExecuteScalar() > 0)
                    {
                        MessageBox.Show("This doctor already has an appointment at that date and time.");
                        return;
                    }

                    string sql = isNew
                        ? "INSERT INTO Appointments (PatientID, DoctorID, AppointmentDate, AppointmentTime, Status) VALUES (@p, @d, @dt, @t, @st)"
                        : "UPDATE Appointments SET PatientID = @p, DoctorID = @d, AppointmentDate = @dt, AppointmentTime = @t, Status = @st WHERE AppointmentID = @id";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@p", cmbPatient.SelectedValue);
                    cmd.Parameters.AddWithValue("@d", cmbDoctor.SelectedValue);
                    cmd.Parameters.AddWithValue("@dt", dtpDate.Value.Date);
                    cmd.Parameters.AddWithValue("@t", dtpTime.Value.ToString("HH:mm"));
                    cmd.Parameters.AddWithValue("@st", cmbStatus.Text);
                    cmd.Parameters.AddWithValue("@id", selectedId);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show(isNew ? "Appointment booked." : "Appointment updated.");
                ClearFields();
                LoadAppointments("");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void DeleteAppointment()
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Please select an appointment from the table first.");
                return;
            }
            if (MessageBox.Show("Delete this appointment?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
            {
                return;
            }
            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM Appointments WHERE AppointmentID = @id", con);
                    cmd.Parameters.AddWithValue("@id", selectedId);
                    cmd.ExecuteNonQuery();
                }
                ClearFields();
                LoadAppointments("");
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    MessageBox.Show("This appointment has a bill or prescription, so it cannot be deleted.");
                }
                else
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void ClearFields()
        {
            selectedId = 0;
            if (cmbPatient.Items.Count > 0)
            {
                cmbPatient.SelectedIndex = 0;
            }
            if (cmbDoctor.Items.Count > 0)
            {
                cmbDoctor.SelectedIndex = 0;
            }
            dtpDate.Value = DateTime.Today;
            dtpTime.Value = DateTime.Today.AddHours(9);
            cmbStatus.SelectedIndex = 0;
        }
    }
}