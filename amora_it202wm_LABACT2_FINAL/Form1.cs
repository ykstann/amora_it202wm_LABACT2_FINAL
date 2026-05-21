using System;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using QRCoder;

namespace amora_it202wm_LABACT2_FINAL
{
    public partial class Form1 : Form
    {
        private readonly string connStr = "Server=localhost;Uid=root;Pwd=;";

        public Form1()
        {
            InitializeComponent();
            InitializeDatabase();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbStatus.Items.AddRange(new string[] { "Lost", "Found", "Claimed" });
            cmbStatus.SelectedIndex = 0;
            GenerateItemCode();
            LoadRecords();
            UpdateDashboard();
        }

        private void InitializeDatabase()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();

                    string createSchema = "CREATE DATABASE IF NOT EXISTS LostFoundDB;";
                    using (MySqlCommand cmd = new MySqlCommand(createSchema, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    conn.ChangeDatabase("LostFoundDB");

                    string createTable = @"
                        CREATE TABLE IF NOT EXISTS LostItems (
                            ItemID        INT AUTO_INCREMENT PRIMARY KEY,
                            ItemCode      VARCHAR(50) NOT NULL UNIQUE,
                            ItemName      VARCHAR(100) NOT NULL,
                            Description   TEXT,
                            LocationFound VARCHAR(100),
                            DateReported  DATE NOT NULL,
                            Status        VARCHAR(20) NOT NULL DEFAULT 'Lost',
                            QRCodeData    TEXT
                        );";

                    using (MySqlCommand cmd = new MySqlCommand(createTable, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database init error:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerateItemCode()
        {
            txtItemCode.Text = "ITEM-" + DateTime.Now.ToString("yyyyMMddHHmmss");
        }

        private void LoadRecords()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    conn.ChangeDatabase("LostFoundDB");

                    string query = "SELECT * FROM LostItems ORDER BY DateReported DESC";
                    MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load error:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    conn.ChangeDatabase("LostFoundDB");

                    string query = @"INSERT INTO LostItems
                        (ItemCode, ItemName, Description, LocationFound, DateReported, Status, QRCodeData)
                        VALUES
                        (@ItemCode, @ItemName, @Description, @LocationFound, @DateReported, @Status, @QRCodeData)";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ItemCode", txtItemCode.Text.Trim());
                    cmd.Parameters.AddWithValue("@ItemName", txtItemName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
                    cmd.Parameters.AddWithValue("@LocationFound", txtLocationFound.Text.Trim());
                    cmd.Parameters.AddWithValue("@DateReported", dtpDateReported.Value.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@Status", cmbStatus.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@QRCodeData", txtItemCode.Text.Trim());
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Record added successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                GenerateItemCode();
                LoadRecords();
                UpdateDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Add error:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtItemCode.Text))
            {
                MessageBox.Show("Select a record from the grid first.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateInputs()) return;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    conn.ChangeDatabase("LostFoundDB");

                    string query = @"UPDATE LostItems SET
                        ItemName      = @ItemName,
                        Description   = @Description,
                        LocationFound = @LocationFound,
                        DateReported  = @DateReported,
                        Status        = @Status
                        WHERE ItemCode = @ItemCode";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ItemCode", txtItemCode.Text.Trim());
                    cmd.Parameters.AddWithValue("@ItemName", txtItemName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
                    cmd.Parameters.AddWithValue("@LocationFound", txtLocationFound.Text.Trim());
                    cmd.Parameters.AddWithValue("@DateReported", dtpDateReported.Value.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@Status", cmbStatus.SelectedItem.ToString());
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Record updated successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                GenerateItemCode();
                LoadRecords();
                UpdateDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update error:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtItemCode.Text))
            {
                MessageBox.Show("Select a record from the grid first.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete this record?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    conn.ChangeDatabase("LostFoundDB");

                    string query = "DELETE FROM LostItems WHERE ItemCode = @ItemCode";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ItemCode", txtItemCode.Text.Trim());
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Record deleted.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                GenerateItemCode();
                LoadRecords();
                UpdateDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete error:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadRecords();
            UpdateDashboard();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    conn.ChangeDatabase("LostFoundDB");

                    string query = @"SELECT * FROM LostItems
                        WHERE ItemCode      LIKE @kw
                           OR ItemName      LIKE @kw
                           OR LocationFound LIKE @kw
                           OR Status        LIKE @kw
                        ORDER BY DateReported DESC";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search error:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGenerateQR_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtItemCode.Text))
            {
                MessageBox.Show("Item Code is required to generate a QR code.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string qrData = $"ItemCode:{txtItemCode.Text}|Item:{txtItemName.Text}|Status:{cmbStatus.SelectedItem}";
                QRCodeGenerator qrGenerator = new QRCodeGenerator();
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(qrData, QRCodeGenerator.ECCLevel.Q);
                QRCode qrCode = new QRCode(qrCodeData);
                Bitmap qrBitmap = qrCode.GetGraphic(10);
                picQRCode.Image = qrBitmap;
                picQRCode.SizeMode = PictureBoxSizeMode.Zoom;
            }
            catch (Exception ex)
            {
                MessageBox.Show("QR generation error:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSaveQR_Click(object sender, EventArgs e)
        {
            if (picQRCode.Image == null)
            {
                MessageBox.Show("Generate a QR code first.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PNG Image|*.png|JPEG Image|*.jpg";
                sfd.FileName = txtItemCode.Text + "_QR";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    ImageFormat fmt = sfd.FilterIndex == 1 ? ImageFormat.Png : ImageFormat.Jpeg;
                    picQRCode.Image.Save(sfd.FileName, fmt);
                    MessageBox.Show("QR Code saved successfully!", "Saved",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            txtItemCode.Text = row.Cells["ItemCode"].Value?.ToString() ?? "";
            txtItemName.Text = row.Cells["ItemName"].Value?.ToString() ?? "";
            txtDescription.Text = row.Cells["Description"].Value?.ToString() ?? "";
            txtLocationFound.Text = row.Cells["LocationFound"].Value?.ToString() ?? "";
            cmbStatus.SelectedItem = row.Cells["Status"].Value?.ToString() ?? "Lost";

            if (DateTime.TryParse(row.Cells["DateReported"].Value?.ToString(), out DateTime dt))
                dtpDateReported.Value = dt;

            btnGenerateQR_Click(sender, e);
        }

        private void UpdateDashboard()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    conn.ChangeDatabase("LostFoundDB");

                    string q = @"SELECT
                        SUM(CASE WHEN Status='Lost'    THEN 1 ELSE 0 END) AS Lost,
                        SUM(CASE WHEN Status='Found'   THEN 1 ELSE 0 END) AS Found,
                        SUM(CASE WHEN Status='Claimed' THEN 1 ELSE 0 END) AS Claimed
                        FROM LostItems";

                    MySqlCommand cmd = new MySqlCommand(q, conn);
                    using (MySqlDataReader rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            lblLostCount.Text = "Lost: " + (rdr["Lost"] == DBNull.Value ? "0" : rdr["Lost"].ToString());
                            lblFoundCount.Text = "Found: " + (rdr["Found"] == DBNull.Value ? "0" : rdr["Found"].ToString());
                            lblClaimedCount.Text = "Claimed: " + (rdr["Claimed"] == DBNull.Value ? "0" : rdr["Claimed"].ToString());
                        }
                    }
                }
            }
            catch
            {
                lblLostCount.Text = "Lost: -";
                lblFoundCount.Text = "Found: -";
                lblClaimedCount.Text = "Claimed: -";
            }
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtItemCode.Text))
            { MessageBox.Show("Item Code is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            if (string.IsNullOrWhiteSpace(txtItemName.Text))
            { MessageBox.Show("Item Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            if (cmbStatus.SelectedIndex < 0)
            { MessageBox.Show("Please select a Status.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            return true;
        }

        private void ClearFields()
        {
            txtItemCode.Text = "";
            txtItemName.Text = "";
            txtDescription.Text = "";
            txtLocationFound.Text = "";
            dtpDateReported.Value = DateTime.Now;
            cmbStatus.SelectedIndex = 0;
            picQRCode.Image = null;
        }
    }
}