using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ClinicSystem
{
    public partial class PrescriptionsForm : Form
    {
        Color sidebarColor = ColorTranslator.FromHtml("#1F5C4A");
        Color activeColor = ColorTranslator.FromHtml("#2E7D63");
        string connStr = @"Server=localhost\SQLEXPRESS;Database=ClinicDB;Trusted_Connection=True;";
        ComboBox cmbAppointment, cmbMedicine;
        TextBox txtDosage, txtDuration, txtSearch;
        DataGridView grid;
        Label lblCount;
        Panel wrap, holder, formCard, tableCard;
        int selectedId = 0;

        public PrescriptionsForm()
        {
            InitializeComponent();
            BuildScreen();
            LoadCombos();
            LoadPrescriptions("");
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

        private TextBox AddField(Panel parent, string label, int x, int y, int w)
        {
            AddLabel(parent, label, x, y);
            TextBox t = new TextBox();
            t.Size = new Size(w, 30);
            t.Location = new Point(x, y + 24);
            t.BorderStyle = BorderStyle.FixedSingle;
            parent.Controls.Add(t);
            return t;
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
            Text = "Prescriptions";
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
            title.Text = "Prescriptions";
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

            formCard = MakeCard(holder, "Write prescription", 0, 0, 1100, 215);

            cmbAppointment = AddCombo(formCard, "Appointment (patient - doctor - date)", 30, 55, 400);
            cmbMedicine = AddCombo(formCard, "Medicine", 450, 55, 200);
            txtDosage = AddField(formCard, "Dosage", 670, 55, 200);
            txtDuration = AddField(formCard, "Duration", 890, 55, 180);

            Button add = MakeButton("Add", 570, 149, activeColor);
            Button update = MakeButton("Update", 690, 149, Color.FromArgb(52, 152, 219));
            Button delete = MakeButton("Delete", 810, 149, Color.FromArgb(231, 76, 60));
            Button clear = MakeButton("Clear", 930, 149, Color.Gray);
            formCard.Controls.Add(add);
            formCard.Controls.Add(update);
            formCard.Controls.Add(delete);
            formCard.Controls.Add(clear);

            tableCard = MakeCard(holder, "Prescription list", 0, 235, 1100, 365);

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

            txtSearch.TextChanged += (s, e) => LoadPrescriptions(txtSearch.Text);
            grid.CellClick += Grid_CellClick;
            add.Click += (s, e) => SavePrescription(true);
            update.Click += (s, e) => SavePrescription(false);
            delete.Click += (s, e) => DeletePrescription();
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
                    string sql = "SELECT a.AppointmentID, p.FullName + ' - ' + d.FullName + ' - ' + CONVERT(VARCHAR(10), a.AppointmentDate, 120) + ' ' + CONVERT(VARCHAR(5), a.AppointmentTime, 108) AS Info " +
                                 "FROM Appointments a " +
                                 "JOIN Patients p ON a.PatientID = p.PatientID " +
                                 "JOIN Doctors d ON a.DoctorID = d.DoctorID " +
                                 "ORDER BY a.AppointmentDate DESC, a.AppointmentTime";
                    DataTable da = new DataTable();
                    new SqlDataAdapter(sql, con).Fill(da);
                    cmbAppointment.DataSource = da;
                    cmbAppointment.DisplayMember = "Info";
                    cmbAppointment.ValueMember = "AppointmentID";

                    DataTable dm = new DataTable();
                    new SqlDataAdapter("SELECT MedicineID, MedicineName FROM Medicines ORDER BY MedicineName", con).Fill(dm);
                    cmbMedicine.DataSource = dm;
                    cmbMedicine.DisplayMember = "MedicineName";
                    cmbMedicine.ValueMember = "MedicineID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadPrescriptions(string search)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    string sql = "SELECT pr.PrescriptionID, pr.AppointmentID, pr.MedicineID, p.FullName AS [Patient], d.FullName AS [Doctor], " +
                                 "m.MedicineName AS [Medicine], pr.Dosage AS [Dosage], pr.Duration AS [Duration] " +
                                 "FROM Prescriptions pr " +
                                 "JOIN Appointments a ON pr.AppointmentID = a.AppointmentID " +
                                 "JOIN Patients p ON a.PatientID = p.PatientID " +
                                 "JOIN Doctors d ON a.DoctorID = d.DoctorID " +
                                 "JOIN Medicines m ON pr.MedicineID = m.MedicineID " +
                                 "WHERE p.FullName LIKE @s OR d.FullName LIKE @s OR m.MedicineName LIKE @s " +
                                 "ORDER BY pr.PrescriptionID DESC";
                    SqlDataAdapter da = new SqlDataAdapter(sql, con);
                    da.SelectCommand.Parameters.AddWithValue("@s", "%" + search + "%");
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    grid.DataSource = dt;
                    grid.Columns["PrescriptionID"].Visible = false;
                    grid.Columns["AppointmentID"].Visible = false;
                    grid.Columns["MedicineID"].Visible = false;
                    lblCount.Text = "Total prescriptions: " + dt.Rows.Count;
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
            selectedId = Convert.ToInt32(r.Cells["PrescriptionID"].Value);
            cmbAppointment.SelectedValue = Convert.ToInt32(r.Cells["AppointmentID"].Value);
            cmbMedicine.SelectedValue = Convert.ToInt32(r.Cells["MedicineID"].Value);
            txtDosage.Text = r.Cells["Dosage"].Value.ToString();
            txtDuration.Text = r.Cells["Duration"].Value.ToString();
        }

        private void SavePrescription(bool isNew)
        {
            if (cmbAppointment.SelectedValue == null || cmbMedicine.SelectedValue == null)
            {
                MessageBox.Show("Please choose an appointment and a medicine.");
                return;
            }
            if (txtDosage.Text.Trim() == "" || txtDuration.Text.Trim() == "")
            {
                MessageBox.Show("Please enter dosage and duration.");
                return;
            }
            if (!isNew && selectedId == 0)
            {
                MessageBox.Show("Please select a prescription from the table first.");
                return;
            }
            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();
                    string sql = isNew
                        ? "INSERT INTO Prescriptions (AppointmentID, MedicineID, Dosage, Duration) VALUES (@a, @m, @d, @u)"
                        : "UPDATE Prescriptions SET AppointmentID = @a, MedicineID = @m, Dosage = @d, Duration = @u WHERE PrescriptionID = @id";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@a", cmbAppointment.SelectedValue);
                    cmd.Parameters.AddWithValue("@m", cmbMedicine.SelectedValue);
                    cmd.Parameters.AddWithValue("@d", txtDosage.Text.Trim());
                    cmd.Parameters.AddWithValue("@u", txtDuration.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", selectedId);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show(isNew ? "Prescription added." : "Prescription updated.");
                ClearFields();
                LoadPrescriptions("");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void DeletePrescription()
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Please select a prescription from the table first.");
                return;
            }
            if (MessageBox.Show("Delete this prescription?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
            {
                return;
            }
            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM Prescriptions WHERE PrescriptionID = @id", con);
                    cmd.Parameters.AddWithValue("@id", selectedId);
                    cmd.ExecuteNonQuery();
                }
                ClearFields();
                LoadPrescriptions("");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ClearFields()
        {
            selectedId = 0;
            if (cmbAppointment.Items.Count > 0)
            {
                cmbAppointment.SelectedIndex = 0;
            }
            if (cmbMedicine.Items.Count > 0)
            {
                cmbMedicine.SelectedIndex = 0;
            }
            txtDosage.Clear();
            txtDuration.Clear();
        }
    }
}