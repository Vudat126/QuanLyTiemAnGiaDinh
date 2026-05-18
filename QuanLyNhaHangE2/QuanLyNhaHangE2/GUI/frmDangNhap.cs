using Guna.UI2.Licensing.LightJson.Serialization;
using QuanLyNhaHangE2.LogicTier;
using QuanLyNhaHangE2.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyNhaHangE2.PresentationTier
{
    public partial class frmDangNhap : Form
    {
        private NhanVienBUS nhanVienBUS;
        public frmDangNhap()
        {
            InitializeComponent();
            nhanVienBUS = new NhanVienBUS();

            // Áp dụng phối màu Premium Slate & Cream cho giao diện Đăng Nhập
            this.BackColor = Color.FromArgb(241, 245, 249); // Nền xám kem sữa sang trọng

            // Tựa đề ĐĂNG NHẬP
            label3.BackColor = Color.Transparent;
            label3.ForeColor = Color.FromArgb(15, 23, 42); // Xám Slate tối cực nét
            label3.Font = new Font("Segoe UI", 20F, FontStyle.Bold); // Làm tiêu đề to và hiện đại hơn!

            // Các nhãn Tài khoản / Mật khẩu
            lblTaiKhoan.BackColor = Color.Transparent;
            lblTaiKhoan.ForeColor = Color.FromArgb(71, 85, 105); // Xám Slate vừa
            lblTaiKhoan.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            lblMatKhau.BackColor = Color.Transparent;
            lblMatKhau.ForeColor = Color.FromArgb(71, 85, 105);
            lblMatKhau.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            // Nút Lưu mật khẩu và picture box nền trái
            rbtnLuuMatKhau.ForeColor = Color.FromArgb(71, 85, 105);
            pictureBox2.BackColor = Color.FromArgb(30, 41, 59);

            // Cấu hình nút Đăng Nhập và Thoát
            btnDangNhap.FillColor = Color.FromArgb(30, 41, 59); // Nút màu Slate tối
            btnDangNhap.ForeColor = Color.White;
            btnDangNhap.HoverState.FillColor = Color.FromArgb(47, 57, 72);

            guna2Button1.FillColor = Color.FromArgb(220, 38, 38); // Nút Thoát màu đỏ
            guna2Button1.ForeColor = Color.White;
            guna2Button1.HoverState.FillColor = Color.FromArgb(185, 28, 28);

            // Tùy chỉnh TextBox viền xám mềm mại và đổi sang Slate khi focus
            txtTenDangNhap.BorderColor = Color.FromArgb(203, 213, 225);
            txtTenDangNhap.FocusedState.BorderColor = Color.FromArgb(30, 41, 59);
            
            txtMatKhau.BorderColor = Color.FromArgb(203, 213, 225);
            txtMatKhau.FocusedState.BorderColor = Color.FromArgb(30, 41, 59);

            // Nút hiển thị ẩn/hiện mật khẩu
            btnAnMK.FillColor = Color.White;
            btnAnMK.BorderColor = Color.FromArgb(203, 213, 225);
            btnAnMK.BorderThickness = 1;
            btnAnMK.BorderRadius = 8;
        }
        private void frmDangNhap_Load(object sender, EventArgs e)
        {
            rbtnLuuMatKhau.Checked = true;
            btnDangNhap.Enabled = false;
            btnAnMK.Image = Image.FromFile("../../Resources/AnMK.png");
            if (Properties.Settings.Default.TenDangNhap != String.Empty)
            {
                txtTenDangNhap.Text = Properties.Settings.Default.TenDangNhap;
                txtMatKhau.Text = Properties.Settings.Default.MatKhau;
                rbtnLuuMatKhau.Checked = true;
            }
        }
        private void btnAnHien_Click(object sender, EventArgs e)
        {
            if (txtMatKhau.PasswordChar == '•')
            {
                txtMatKhau.PasswordChar = '\0';
                btnAnMK.Image = Image.FromFile("../../Resources/HienMK.png");
            }    
                
            else
            {
                txtMatKhau.PasswordChar = '•';
                btnAnMK.Image = Image.FromFile("../../Resources/AnMK.png");
            }    
                
        }
        private void txtThongTin_TextChanged(object sender, EventArgs e)
        {

            btnDangNhap.Enabled =
                !string.IsNullOrWhiteSpace(txtTenDangNhap.Text) &&
                !string.IsNullOrWhiteSpace(txtMatKhau.Text);

        }
        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            if (rbtnLuuMatKhau.Checked)
            {
                Properties.Settings.Default.TenDangNhap = txtTenDangNhap.Text;
                Properties.Settings.Default.MatKhau = txtMatKhau.Text;
            }
            else
            {
                Properties.Settings.Default.TenDangNhap = "";
                Properties.Settings.Default.MatKhau = "";
            }
            Properties.Settings.Default.Save();
            NhanVienViewModel nv;
            if (nhanVienBUS.KiemTraNhanVien(txtTenDangNhap.Text, txtMatKhau.Text, out nv))
            {
                frmGiaoDien frm = new frmGiaoDien(nv);
                frm.Show();
                frm.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
                this.Hide();
                frm.FormClosed += btnThoat_Click;
            }
            else
            {
                MessageBox.Show("Đăng nhập không thành công", "Thông Báo");
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblTaiKhoan_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
