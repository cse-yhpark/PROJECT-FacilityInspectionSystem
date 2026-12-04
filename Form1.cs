using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace FacilityInspectionSystem
{
    public partial class Form1 : Form
    {
        // 본인 MySQL 환경에 맞게 uid / pwd 를 확인하세요.
        private readonly string connStr =
            "Server=localhost;Database=FacilityDB;Uid=root;Pwd=1234;Charset=utf8mb4;";

        private int selectedId = -1;

        public Form1()
        {
            InitializeComponent();
            InitializeControlsAndEvents();
        }

        private void InitializeControlsAndEvents()
        {
            this.Load += Form1_Load;

            if (cboFacilityType.Items.Count == 0)
            {
                cboFacilityType.Items.AddRange(new object[] { "강의실", "실습실", "사무실", "기타" });
            }
            if (cboFacilityType.SelectedIndex < 0 && cboFacilityType.Items.Count > 0)
            {
                cboFacilityType.SelectedIndex = 0;
            }

            if (cboStatus.Items.Count == 0)
            {
                cboStatus.Items.AddRange(new object[] { "정상", "수리필요", "점검예정" });
            }
            if (cboStatus.SelectedIndex < 0 && cboStatus.Items.Count > 0)
            {
                cboStatus.SelectedIndex = 0;
            }

            ListView lv = GetFacilityListView();
            if (lv != null)
            {
                lv.View = View.Details;
                lv.FullRowSelect = true;
                lv.GridLines = true;
                lv.MultiSelect = false;

                if (lv.Columns.Count == 0)
                {
                    lv.Columns.Add("시설명", 145);
                    lv.Columns.Add("담당자", 110);
                    lv.Columns.Add("종류", 110);
                    lv.Columns.Add("상태", 110);
                    lv.Columns.Add("점검날짜", 125);
                }

                lv.SelectedIndexChanged -= IvFacility_SelectedIndexChanged;
                lv.SelectedIndexChanged += IvFacility_SelectedIndexChanged;
            }

            btnInsert.Click -= btnInsert_Click;
            btnInsert.Click += btnInsert_Click;

            btnUpdate.Click -= btnUpdate_Click;
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Click -= btnDelete_Click;
            btnDelete.Click += btnDelete_Click;

            btnLoad.Click -= btnLoad_Click;
            btnLoad.Click += btnLoad_Click;
        }

        private ListView GetFacilityListView()
        {
            if (this.Controls.Find("IvFacility", true).Length > 0 &&
                this.Controls.Find("IvFacility", true)[0] is ListView lv1)
            {
                return lv1;
            }
            if (this.Controls.Find("lvFacility", true).Length > 0 &&
                this.Controls.Find("lvFacility", true)[0] is ListView lv2)
            {
                return lv2;
            }
            return null;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadFacilities();
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtFacility.Text))
            {
                MessageBox.Show("시설명을 입력하세요.", "입력 확인", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFacility.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtManager.Text))
            {
                MessageBox.Show("담당자를 입력하세요.", "입력 확인", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtManager.Focus();
                return false;
            }

            return true;
        }

        private void ClearInputs()
        {
            txtFacility.Clear();
            txtManager.Clear();
            if (cboFacilityType.Items.Count > 0) cboFacilityType.SelectedIndex = 0;
            if (cboStatus.Items.Count > 0) cboStatus.SelectedIndex = 0;
            dtpCheckDate.Value = DateTime.Today;
            selectedId = -1;
            txtFacility.Focus();
        }

        // 2. 등록 (INSERT)
        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            string sql = @"INSERT INTO Facility (facility_name, manager, facility_type, status, check_date)
                           VALUES (@facility_name, @manager, @facility_type, @status, @check_date);";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@facility_name", txtFacility.Text.Trim());
                    cmd.Parameters.AddWithValue("@manager", txtManager.Text.Trim());
                    cmd.Parameters.AddWithValue("@facility_type", cboFacilityType.Text);
                    cmd.Parameters.AddWithValue("@status", cboStatus.Text);
                    cmd.Parameters.AddWithValue("@check_date", dtpCheckDate.Value.Date);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("시설 점검 정보가 등록되었습니다.", "등록 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadFacilities();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("등록 중 오류가 발생했습니다.\n" + ex.Message, "DB 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 3. 전체조회 (SELECT)
        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadFacilities();
        }

        private void LoadFacilities()
        {
            ListView lv = GetFacilityListView();
            if (lv == null) return;

            string sql = @"SELECT id, facility_name, manager, facility_type, status, check_date
                           FROM Facility
                           ORDER BY id DESC;";

            try
            {
                lv.Items.Clear();
                selectedId = -1;

                using (MySqlConnection conn = new MySqlConnection(connStr))
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    conn.Open();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int id = reader.GetInt32("id");
                            string facilityName = reader["facility_name"]?.ToString() ?? "";
                            string manager = reader["manager"]?.ToString() ?? "";
                            string facilityType = reader["facility_type"]?.ToString() ?? "";
                            string status = reader["status"]?.ToString() ?? "";
                            string checkDate = reader["check_date"] != DBNull.Value
                                ? Convert.ToDateTime(reader["check_date"]).ToString("yyyy-MM-dd")
                                : "";

                            ListViewItem item = new ListViewItem(facilityName);
                            item.SubItems.Add(manager);
                            item.SubItems.Add(facilityType);
                            item.SubItems.Add(status);
                            item.SubItems.Add(checkDate);
                            item.Tag = id;

                            lv.Items.Add(item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("조회 중 오류가 발생했습니다.\n" + ex.Message, "DB 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ListView 항목 선택 시 입력란 반영
        private void IvFacility_SelectedIndexChanged(object sender, EventArgs e)
        {
            ListView lv = GetFacilityListView();
            if (lv == null || lv.SelectedItems.Count == 0) return;

            ListViewItem item = lv.SelectedItems[0];
            if (item.Tag != null && int.TryParse(item.Tag.ToString(), out int id))
            {
                selectedId = id;
            }

            txtFacility.Text = item.SubItems[0].Text;
            txtManager.Text = item.SubItems[1].Text;
            cboFacilityType.Text = item.SubItems[2].Text;
            cboStatus.Text = item.SubItems[3].Text;

            if (item.SubItems.Count > 4 && DateTime.TryParse(item.SubItems[4].Text, out DateTime dt))
            {
                dtpCheckDate.Value = dt;
            }
        }

        // 4. 선택 항목 수정 (UPDATE)
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId <= 0)
            {
                MessageBox.Show("수정할 시설 항목을 목록에서 먼저 선택하세요.", "선택 확인", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInputs()) return;

            string sql = @"UPDATE Facility
                           SET facility_name = @facility_name,
                               manager = @manager,
                               facility_type = @facility_type,
                               status = @status,
                               check_date = @check_date
                           WHERE id = @id;";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@facility_name", txtFacility.Text.Trim());
                    cmd.Parameters.AddWithValue("@manager", txtManager.Text.Trim());
                    cmd.Parameters.AddWithValue("@facility_type", cboFacilityType.Text);
                    cmd.Parameters.AddWithValue("@status", cboStatus.Text);
                    cmd.Parameters.AddWithValue("@check_date", dtpCheckDate.Value.Date);
                    cmd.Parameters.AddWithValue("@id", selectedId);

                    conn.Open();
                    int affected = cmd.ExecuteNonQuery();

                    if (affected > 0)
                    {
                        MessageBox.Show("선택한 시설 정보가 수정되었습니다.", "수정 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadFacilities();
                        ClearInputs();
                    }
                    else
                    {
                        MessageBox.Show("수정할 대상을 찾지 못했습니다.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("수정 중 오류가 발생했습니다.\n" + ex.Message, "DB 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 5. 선택 항목 삭제 (DELETE)
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId <= 0)
            {
                MessageBox.Show("삭제할 시설 항목을 목록에서 먼저 선택하세요.", "선택 확인", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "선택한 시설 점검 정보를 삭제하시겠습니까?",
                "삭제 확인",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            string sql = "DELETE FROM Facility WHERE id = @id;";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", selectedId);

                    conn.Open();
                    int affected = cmd.ExecuteNonQuery();

                    if (affected > 0)
                    {
                        MessageBox.Show("선택한 시설 정보가 삭제되었습니다.", "삭제 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadFacilities();
                        ClearInputs();
                    }
                    else
                    {
                        MessageBox.Show("삭제할 대상을 찾지 못했습니다.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("삭제 중 오류가 발생했습니다.\n" + ex.Message, "DB 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}