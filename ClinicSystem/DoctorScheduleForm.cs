using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ClinicSystem
{
    public partial class DoctorScheduleForm : Form
    {
        Color sidebarColor = ColorTranslator.FromHtml("#1F5C4A");
        Color activeColor = ColorTranslator.FromHtml("#2E7D63");
        string connStr = @"Server=localhost\SQLEXPRESS;Database=ClinicDB;Trusted_Connection=True;";
        ComboBox cmbDoctor, cmbDay;
        DateTimePicker dtpStart, dtpEnd;
        DataGridView grid;
        Label lblCount;
        Panel wrap, holder, formCard, tableCard;
        int selectedId = 0;

        public DoctorScheduleForm()
        {
            BuildScreen();
            LoadDoctors();
            LoadSchedule();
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

        private DateTimePicker AddTime(Panel parent, string label, int x, int y, int hour)
        {
            AddLabel(parent, label, x, y);
            DateTimePicker d = new DateTimePicker();
            d.Format = DateTimePickerFormat.Custom;
            d.CustomFormat = "HH:mm";
            d.ShowUpDown = true;
            d.Size = new Size(150, 30);
            d.Location = new Point(x, y + 24);
            d.Value = DateTime.Today.AddHours(hour);
            parent.Controls.Add(d);
            return d;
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
            Text = "Doctor Schedule";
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
            title.Text = "Doctor Schedule";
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

            formCard = MakeCard(holder, "Schedule details", 0, 0, 1100, 215);

            cmbDoctor = AddCombo(formCard, "Doctor", 30, 55, 300);
            cmbDay = AddCombo(formCard, "Day", 360, 55, 200);
            cmbDay.Items.AddRange(new object[] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" });
            cmbDay.SelectedIndex = 0;
            dtpStart = AddTime(formCard, "Start time", 590, 55, 9);
            dtpEnd = AddTime(formCard, "End time", 770, 55, 15);

            Button add = MakeButton("Add", 570, 149, activeColor);
            Button update = MakeButton("Update", 690, 149, Color.FromArgb(52, 152, 219));
            Button delete = MakeButton("Delete", 810, 149, Color.FromArgb(231, 76, 60));
            Button clear = MakeButton("Clear", 930, 149, Color.Gray);
            formCard.Controls.Add(add);
            formCard.Controls.Add(update);
            formCard.Controls.Add(delete);
            formCard.Controls.Add(clear);

            tableCard = MakeCard(holder, "Schedule list", 0, 235, 1100, 365);

            lblCount = new Label();
            lblCount.Font = new Font("Segoe UI Semibold", 11);
            lblCount.ForeColor = sidebarColor;
            lblCount.AutoSize = true;
            lblCount.Location = new Point(300, 20);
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

            grid.CellClick += Grid_CellClick;
            add.Click += (s, e) => SaveSchedule(true);
            update.Click += (s, e) => SaveSchedule(false);
            delete.Click += (s, e) => DeleteSchedule();
            clear.Click += (s, e) => ClearFields();
        }

        private void LayoutHolder()
        {
            holder.Height = Math.Max(560, wrap.ClientSize.Height - 50);
            holder.Left = Math.Max(20, (wrap.ClientSize.Width - holder.Width) / 2);
            holder.Top = 25;
            tableCard.Height = holder.Height - 235;
        }

        private void LoadDoctors()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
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

        private void LoadSchedule()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    string sql = "SELECT s.ScheduleID, s.DoctorID, d.FullName AS [Doctor], s.DayOfWeek AS [Day], " +
                                 "CONVERT(VARCHAR(5), s.StartTime, 108) AS [Start], CONVERT(VARCHAR(5), s.EndTime, 108) AS [End] " +
                                 "FROM DoctorSchedule s JOIN Doctors d ON s.DoctorID = d.DoctorID " +
                                 "ORDER BY d.FullName, CASE s.DayOfWeek WHEN 'Monday' THEN 1 WHEN 'Tuesday' THEN 2 WHEN 'Wednesday' THEN 3 " +
                                 "WHEN 'Thursday' THEN 4 WHEN 'Friday' THEN 5 WHEN 'Saturday' THEN 6 ELSE 7 END";
                    SqlDataAdapter da = new SqlDataAdapter(sql, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    grid.DataSource = dt;
                    grid.Columns["ScheduleID"].Visible = false;
                    grid.Columns["DoctorID"].Visible = false;
                    lblCount.Text = "Total schedule entries: " + dt.Rows.Count;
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
            selectedId = Convert.ToInt32(r.Cells["ScheduleID"].Value);
            cmbDoctor.SelectedValue = Convert.ToInt32(r.Cells["DoctorID"].Value);
            cmbDay.Text = r.Cells["Day"].Value.ToString();
            dtpStart.Value = DateTime.Today.Add(TimeSpan.Parse(r.Cells["Start"].Value.ToString()));
            dtpEnd.Value = DateTime.Today.Add(TimeSpan.Parse(r.Cells["End"].Value.ToString()));
        }

        private void SaveSchedule(bool isNew)
        {
            if (cmbDoctor.SelectedValue == null)
            {
                MessageBox.Show("Please add a doctor first.");
                return;
            }
            if (dtpEnd.Value.TimeOfDay <= dtpStart.Value.TimeOfDay)
            {
                MessageBox.Show("End time must be after start time.");
                return;
            }
            if (!isNew && selectedId == 0)
            {
                MessageBox.Show("Please select a row from the table first.");
                return;
            }
            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();

                    SqlCommand chk = new SqlCommand("SELECT COUNT(*) FROM DoctorSchedule WHERE DoctorID = @d AND DayOfWeek = @w AND ScheduleID <> @id", con);
                    chk.Parameters.AddWithValue("@d", cmbDoctor.SelectedValue);
                    chk.Parameters.AddWithValue("@w", cmbDay.Text);
                    chk.Parameters.AddWithValue("@id", isNew ? 0 : selectedId);
                    if ((int)chk.ExecuteScalar() > 0)
                    {
                        MessageBox.Show("This doctor already has a schedule for that day. Select it and use Update.");
                        return;
                    }

                    string sql = isNew
                        ? "INSERT INTO DoctorSchedule (DoctorID, DayOfWeek, StartTime, EndTime) VALUES (@d, @w, @s, @e)"
                        : "UPDATE DoctorSchedule SET DoctorID = @d, DayOfWeek = @w, StartTime = @s, EndTime = @e WHERE ScheduleID = @id";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@d", cmbDoctor.SelectedValue);
                    cmd.Parameters.AddWithValue("@w", cmbDay.Text);
                    cmd.Parameters.AddWithValue("@s", dtpStart.Value.ToString("HH:mm"));
                    cmd.Parameters.AddWithValue("@e", dtpEnd.Value.ToString("HH:mm"));
                    cmd.Parameters.AddWithValue("@id", selectedId);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show(isNew ? "Schedule added." : "Schedule updated.");
                ClearFields();
                LoadSchedule();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void DeleteSchedule()
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Please select a row from the table first.");
                return;
            }
            if (MessageBox.Show("Delete this schedule?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
            {
                return;
            }
            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM DoctorSchedule WHERE ScheduleID = @id", con);
                    cmd.Parameters.AddWithValue("@id", selectedId);
                    cmd.ExecuteNonQuery();
                }
                ClearFields();
                LoadSchedule();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ClearFields()
        {
            selectedId = 0;
            if (cmbDoctor.Items.Count > 0)
            {
                cmbDoctor.SelectedIndex = 0;
            }
            cmbDay.SelectedIndex = 0;
            dtpStart.Value = DateTime.Today.AddHours(9);
            dtpEnd.Value = DateTime.Today.AddHours(15);
        }
    }
}