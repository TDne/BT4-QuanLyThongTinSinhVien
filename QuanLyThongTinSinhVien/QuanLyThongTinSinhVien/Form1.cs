using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyThongTinSinhVien
{
    public partial class Form1 : Form
    {
        // Danh sách lưu trữ dữ liệu sinh viên
        private List<SinhVien> danhSachSinhVien = new List<SinhVien>();

        public Form1()
        {
            InitializeComponent();
            InitializeForm();
        }

        /// <summary>
        /// Khởi tạo form - gắn event handlers
        /// </summary>
        private void InitializeForm()
        {
            // Gắn event handlers cho các button
            button1.Click += Button1_Click;
            button2.Click += Button2_Click;
            
            // Gắn event handler cho DataGridView
            dataGridView1.CellClick += DataGridView1_CellClick;
            dataGridView1.CellDoubleClick += DataGridView1_CellDoubleClick;

            // Gắn event handler cho RadioButton
            radioButton1.CheckedChanged += RadioButton_CheckedChanged;
            radioButton2.CheckedChanged += RadioButton_CheckedChanged;

            // Gắn event handler cho ComboBox
            comboBox1.SelectedIndexChanged += ComboBox1_SelectedIndexChanged;

            // Gắn event handler cho TextBox để kiểm tra điểm
            textBox3.TextChanged += TextBox3_TextChanged;

            // Load dữ liệu ban đầu
            LoadData();
        }

        /// <summary>
        /// Xử lý sự kiện click label tiêu đề
        /// </summary>
        private void label1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Ứng dụng quản lý thông tin sinh viên v1.0", 
                "Thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Xử lý sự kiện click button "Thêm/Xóa"
        /// </summary>
        private void Button1_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                try
                {
                    // Lấy thông tin từ các control
                    string maSV = textBox1.Text.Trim();
                    string hoTen = textBox2.Text.Trim();
                    string gioiTinh = radioButton1.Checked ? "Nam" : "Nữ";
                    double diemTB = double.Parse(textBox3.Text);
                    string khoa = comboBox1.SelectedItem.ToString();

                    // Kiểm tra xem mã sinh viên đã tồn tại chưa
                    var sinhVienTonTai = danhSachSinhVien.FirstOrDefault(sv => sv.MaSV == maSV);

                    if (sinhVienTonTai != null)
                    {
                        // Cập nhật thông tin nếu đã tồn tại
                        sinhVienTonTai.HoTen = hoTen;
                        sinhVienTonTai.GioiTinh = gioiTinh;
                        sinhVienTonTai.DiemTB = diemTB;
                        sinhVienTonTai.Khoa = khoa;

                        MessageBox.Show("Cập nhật thông tin sinh viên thành công!", 
                            "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        // Thêm sinh viên mới
                        SinhVien sinhVien = new SinhVien
                        {
                            MaSV = maSV,
                            HoTen = hoTen,
                            GioiTinh = gioiTinh,
                            DiemTB = diemTB,
                            Khoa = khoa
                        };

                        danhSachSinhVien.Add(sinhVien);
                        MessageBox.Show("Thêm sinh viên thành công!", 
                            "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    // Làm mới dữ liệu
                    LoadData();
                    ClearInput();
                    UpdateStatistics();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// Xử lý sự kiện click button "Xóa"
        /// </summary>
        private void Button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    int rowIndex = dataGridView1.SelectedRows[0].Index;
                    string maSV = dataGridView1.Rows[rowIndex].Cells[0].Value.ToString();

                    DialogResult result = MessageBox.Show(
                        $"Bạn có chắc chắn muốn xóa sinh viên {maSV} không?",
                        "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        var sinhVien = danhSachSinhVien.FirstOrDefault(sv => sv.MaSV == maSV);
                        if (sinhVien != null)
                        {
                            danhSachSinhVien.Remove(sinhVien);
                            LoadData();
                            ClearInput();
                            UpdateStatistics();
                            MessageBox.Show("Xóa sinh viên thành công!", 
                                "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn sinh viên cần xóa!", 
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Xử lý sự kiện click cell trong DataGridView
        /// </summary>
        private void DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Lấy dữ liệu từ hàng được chọn
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                textBox1.Text = row.Cells[0].Value?.ToString() ?? "";
                textBox2.Text = row.Cells[1].Value?.ToString() ?? "";
                
                string gioiTinh = row.Cells[2].Value?.ToString() ?? "";
                radioButton1.Checked = (gioiTinh == "Nam");
                radioButton2.Checked = (gioiTinh == "Nữ");

                textBox3.Text = row.Cells[3].Value?.ToString() ?? "";
                comboBox1.SelectedItem = row.Cells[4].Value?.ToString() ?? "";
            }
        }

        /// <summary>
        /// Xử lý sự kiện double click cell trong DataGridView
        /// </summary>
        private void DataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                MessageBox.Show("Nhấp nút 'Thêm/Xóa' để cập nhật thông tin hoặc 'Xóa' để xóa dữ liệu", 
                    "Hướng dẫn", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        /// <summary>
        /// Xử lý sự kiện thay đổi RadioButton giới tính
        /// </summary>
        private void RadioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                radioButton2.Checked = false;
            }
            else if (radioButton2.Checked)
            {
                radioButton1.Checked = false;
            }
        }

        /// <summary>
        /// Xử lý sự kiện thay đổi ComboBox chuyên ngành
        /// </summary>
        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem != null)
            {
                string selectedKhoa = comboBox1.SelectedItem.ToString();
                // Có thể thêm xử lý khi chuyên ngành thay đổi
            }
        }

        /// <summary>
        /// Xử lý sự kiện thay đổi textBox điểm (kiểm tra định dạng)
        /// </summary>
        private void TextBox3_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textBox3.Text))
            {
                if (!double.TryParse(textBox3.Text, out double diem) || diem < 0 || diem > 10)
                {
                    textBox3.BackColor = Color.LightCoral;
                }
                else
                {
                    textBox3.BackColor = Color.White;
                }
            }
            else
            {
                textBox3.BackColor = Color.White;
            }
        }

        /// <summary>
        /// Kiểm tra tính hợp lệ của dữ liệu nhập
        /// </summary>
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã Sinh Viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Vui lòng nhập Họ Tên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return false;
            }

            if (!radioButton1.Checked && !radioButton2.Checked)
            {
                MessageBox.Show("Vui lòng chọn Giới tính!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Vui lòng nhập Điểm Trung Bình!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox3.Focus();
                return false;
            }

            if (!double.TryParse(textBox3.Text, out double diem) || diem < 0 || diem > 10)
            {
                MessageBox.Show("Điểm phải là số từ 0 đến 10!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox3.Focus();
                return false;
            }

            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn Chuyên ngành!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox1.Focus();
                return false;
            }

            return true;
        }

        /// <summary>
        /// Làm mới danh sách dữ liệu trong DataGridView
        /// </summary>
        private void LoadData()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = danhSachSinhVien;
        }

        /// <summary>
        /// Xóa sạch dữ liệu nhập liệu
        /// </summary>
        private void ClearInput()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            radioButton1.Checked = true;
            radioButton2.Checked = false;
            comboBox1.SelectedIndex = 0;
            textBox1.Focus();
        }

        /// <summary>
        /// Cập nhật thống kê số lượng sinh viên Nam/Nữ
        /// </summary>
        private void UpdateStatistics()
        {
            int soLuongNam = danhSachSinhVien.Count(sv => sv.GioiTinh == "Nam");
            int soLuongNu = danhSachSinhVien.Count(sv => sv.GioiTinh == "Nữ");

            textBox4.Text = soLuongNam.ToString();
            textBox5.Text = soLuongNu.ToString();
        }
    }

    /// <summary>
    /// Class lưu trữ thông tin sinh viên
    /// </summary>
    public class SinhVien
    {
        public string MaSV { get; set; }
        public string HoTen { get; set; }
        public string GioiTinh { get; set; }
        public double DiemTB { get; set; }
        public string Khoa { get; set; }
    }
}
