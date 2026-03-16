using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace antoanvabaomathttt
{
    public partial class Form1 : Form
    {
        string connectionString = @"Data Source=.;Initial Catalog=QuanLyCongTrinhHaNoi;Integrated Security=True";

        void ClearText()
        {
            txtMa.Clear();
            txtTen.Clear();
            txtLoai.Clear();
            txtDiaDiem.Clear();
            txtNam.Clear();
            txtKinhPhi.Clear();
        }

        public Form1()
        {
            InitializeComponent();
            dataGridView1.Visible = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        // LOAD DATA
        void LoadData()
        {
            SqlConnection conn = new SqlConnection(connectionString);

            string sql = "SELECT * FROM CongTrinhGiaoThong";

            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;

            if (dt.Rows.Count > 0)
                dataGridView1.Visible = true;
        }

        // CLICK DATA GRID
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                txtMa.Text = dataGridView1.CurrentRow.Cells["ma_cong_trinh"].Value.ToString();
                txtTen.Text = dataGridView1.CurrentRow.Cells["ten_cong_trinh"].Value.ToString();
                txtLoai.Text = dataGridView1.CurrentRow.Cells["loai_cong_trinh"].Value.ToString();
                txtDiaDiem.Text = dataGridView1.CurrentRow.Cells["dia_diem"].Value.ToString();
                txtNam.Text = dataGridView1.CurrentRow.Cells["nam_khoi_cong"].Value.ToString();
                txtKinhPhi.Text = dataGridView1.CurrentRow.Cells["kinh_phi"].Value.ToString();
            }
        }

        // THÊM
        private void btnThem_Click(object sender, EventArgs e)
        {
            // Kiểm tra dữ liệu nhập
            if (txtMa.Text == "" || txtTen.Text == "" || txtLoai.Text == "" ||
                txtDiaDiem.Text == "" || txtNam.Text == "" || txtKinhPhi.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin công trình!");
                return; // dừng lại không cho thêm
            }

            SqlConnection conn = new SqlConnection(connectionString);

            string sql = "INSERT INTO CongTrinhGiaoThong VALUES(@Ma,@Ten,@Loai,@DiaDiem,@Nam,@KinhPhi)";
            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@Ma", txtMa.Text);
            cmd.Parameters.AddWithValue("@Ten", txtTen.Text);
            cmd.Parameters.AddWithValue("@Loai", txtLoai.Text);
            cmd.Parameters.AddWithValue("@DiaDiem", txtDiaDiem.Text);
            cmd.Parameters.AddWithValue("@Nam", txtNam.Text);
            cmd.Parameters.AddWithValue("@KinhPhi", txtKinhPhi.Text);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Thêm công trình thành công!");

            LoadData();
        }

        // SỬA
        private void btnSua_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(connectionString);

            string sql = "UPDATE CongTrinhGiaoThong SET " +
                         "ten_cong_trinh=@Ten, " +
                         "loai_cong_trinh=@Loai, " +
                         "dia_diem=@DiaDiem, " +
                         "nam_khoi_cong=@Nam, " +
                         "kinh_phi=@KinhPhi " +
                         "WHERE ma_cong_trinh=@Ma";

            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@Ma", txtMa.Text);
            cmd.Parameters.AddWithValue("@Ten", txtTen.Text);
            cmd.Parameters.AddWithValue("@Loai", txtLoai.Text);
            cmd.Parameters.AddWithValue("@DiaDiem", txtDiaDiem.Text);
            cmd.Parameters.AddWithValue("@Nam", txtNam.Text);
            cmd.Parameters.AddWithValue("@KinhPhi", txtKinhPhi.Text);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Sửa thành công");

            LoadData();
        }

        // XÓA
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMa.Text == "")
            {
                MessageBox.Show("Vui lòng chọn công trình cần xóa");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc muốn xóa công trình này không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                SqlConnection conn = new SqlConnection(connectionString);

                string sql = "DELETE FROM CongTrinhGiaoThong WHERE ma_cong_trinh = @Ma";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Ma", txtMa.Text);

                conn.Open();
                int kq = cmd.ExecuteNonQuery();
                conn.Close();

                if (kq > 0)
                    MessageBox.Show("Xóa thành công");
                else
                    MessageBox.Show("Không tìm thấy công trình để xóa");

                LoadData();
            }
        }

        // LOAD BUTTON
        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnDongBang_Click(object sender, EventArgs e)
        {
            dataGridView1.Visible = false;
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ClearText();
            LoadData();
        }
    }
}
