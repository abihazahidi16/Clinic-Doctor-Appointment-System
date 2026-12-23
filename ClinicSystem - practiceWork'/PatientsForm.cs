using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ClinicSystem
{
    public partial class PatientsForm : Form
    {
        Color sidebarColor = ColorTranslator.FromHtml("#1F5C4A");
        Color activeColor = ColorTranslator.FromHtml("#2E7D63");
        string connStr = @"Server=localhost\SQLEXPRESS;Database=ClinicDB;Trusted_Connection=True;";
        TextBox txtName, txtPhone, txtAddress, txtSearch;
        ComboBox cmbGender;
        DateTimePicker dtpDob;
        DataGridView grid;
        Label lblCount;
        Panel wrap, holder, formCard, tableCard;
        int selectedId = 0;

        public PatientsForm()
        {
            InitializeComponent();
            BuildScreen();
            LoadPatients("");
        }

        public PatientsForm(string search) : this()
        {
            txtSearch.Text = search;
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
            Text = "Patients";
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
            title.Text = "Patients";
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
            wrap.Controls.Add(holder);

            formCard = MakeCard(holder, "Patient details", 0, 0, 1100, 215);

            txtName = AddField(formCard, "Full name", 30, 55, 230);

            AddLabel(formCard, "Gender", 300, 55);
            cmbGender = new ComboBox();
            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGender.Items.AddRange(new object[] { "Male", "Female", "Other" });
            cmbGender.SelectedIndex = 0;
            cmbGender.Size = new Size(230, 30);
            cmbGender.Location = new Point(300, 79);
            formCard.Controls.Add(cmbGender);

            AddLabel(formCard, "Date of birth", 570, 55);
            dtpDob = new DateTimePicker();
            dtpDob.Format = DateTimePickerFormat.Short;
            dtpDob.MaxDate = DateTime.Today;
            dtpDob.Size = new Size(230, 30);
            dtpDob.Location = new Point(570, 79);
            formCard.Controls.Add(dtpDob);

            txtPhone = AddField(formCard, "Phone", 840, 55, 230);
            txtAddress = AddField(formCard, "Address", 30, 125, 500);

            Button add = MakeButton("Add", 570, 149, activeColor);
            Button update = MakeButton("Update", 690, 149, Color.FromArgb(52, 152, 219));
            Button delete = MakeButton("Delete", 810, 149, Color.FromArgb(231, 76, 60));
            Button clear = MakeButton("Clear", 930, 149, Color.Gray);
            formCard.Controls.Add(add);
            formCard.Controls.Add(update);
            formCard.Controls.Add(delete);
            formCard.Controls.Add(clear);

            tableCard = MakeCard(holder, "Patient list", 0, 235, 1100, 365);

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

            txtSearch.TextChanged += (s, e) => LoadPatients(txtSearch.Text);
            grid.CellClick += Grid_CellClick;
            add.Click += (s, e) => SavePatient(true);
            update.Click += (s, e) => SavePatient(false);
            delete.Click += (s, e) => DeletePatient();
            clear.Click += (s, e) => ClearFields();
        }

        private void LayoutHolder()
        {
            holder.Height = Math.Max(560, wrap.ClientSize.Height - 50);
            holder.Left = Math.Max(20, (wrap.ClientSize.Width - holder.Width) / 2);
            holder.Top = 25;
            tableCard.Height = holder.Height - 235;
        }

        private void LoadPatients(string search)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT PatientID, FullName, Gender, DOB, Phone, Address FROM Patients WHERE FullName LIKE @s OR Phone LIKE @s ORDER BY PatientID", con);
                    da.SelectCommand.Parameters.AddWithValue("@s", "%" + search + "%");
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    grid.DataSource = dt;
                    grid.Columns["DOB"].DefaultCellStyle.Format = "yyyy-MM-dd";
                    lblCount.Text = "Total patients: " + dt.Rows.Count;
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
            selectedId = Convert.ToInt32(r.Cells["PatientID"].Value);
            txtName.Text = r.Cells["FullName"].Value.ToString();
            cmbGender.Text = r.Cells["Gender"].Value.ToString();
            if (r.Cells["DOB"].Value != DBNull.Value)
            {
                dtpDob.Value = Convert.ToDateTime(r.Cells["DOB"].Value);
            }
            txtPhone.Text = r.Cells["Phone"].Value.ToString();
            txtAddress.Text = r.Cells["Address"].Value.ToString();
        }

        private void SavePatient(bool isNew)
        {
            if (txtName.Text.Trim() == "")
            {
                MessageBox.Show("Please enter the patient name.");
                return;
            }
            if (!isNew && selectedId == 0)
            {
                MessageBox.Show("Please select a patient from the table first.");
                return;
            }
            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();
                    string sql = isNew
                        ? "INSERT INTO Patients (FullName, Gender, DOB, Phone, Address) VALUES (@n, @g, @d, @p, @a)"
                        : "UPDATE Patients SET FullName = @n, Gender = @g, DOB = @d, Phone = @p, Address = @a WHERE PatientID = @id";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@n", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@g", cmbGender.Text);
                    cmd.Parameters.AddWithValue("@d", dtpDob.Value.Date);
                    cmd.Parameters.AddWithValue("@p", txtPhone.Text.Trim());
                    cmd.Parameters.AddWithValue("@a", txtAddress.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", selectedId);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show(isNew ? "Patient added." : "Patient updated.");
                ClearFields();
                LoadPatients("");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void DeletePatient()
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Please select a patient from the table first.");
                return;
            }
            if (MessageBox.Show("Delete this patient?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
            {
                return;
            }
            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM Patients WHERE PatientID = @id", con);
                    cmd.Parameters.AddWithValue("@id", selectedId);
                    cmd.ExecuteNonQuery();
                }
                ClearFields();
                LoadPatients("");
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    MessageBox.Show("This patient has appointments, so it cannot be deleted.");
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
            txtName.Clear();
            txtPhone.Clear();
            txtAddress.Clear();
            cmbGender.SelectedIndex = 0;
            dtpDob.Value = DateTime.Today;
        }
    }
}