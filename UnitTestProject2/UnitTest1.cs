using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTestProject2
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void TestMethod1()
        {


        }
        namespace QuanLyNhaHangE2.Tests
    {
        [TestClass]
        public class frmDangNhapTests
        {
            private Mock<NhanVienBUS> _mockNhanVienBUS;
            private frmDangNhap _form;

            [TestInitialize]
            public void Setup()
            {
                _mockNhanVienBUS = new Mock<NhanVienBUS>();
                _form = new frmDangNhap();
                _form.nhanVienBUS = _mockNhanVienBUS.Object;
            }

            [TestMethod]
            public void frmDangNhap_Load_ShouldPopulateCredentials_WhenSavedCredentialsExist()
            {
                // Arrange
                Properties.Settings.Default.TenDangNhap = "testUser";
                Properties.Settings.Default.MatKhau = "testPassword";
                Properties.Settings.Default.Save();

                // Act
                _form.frmDangNhap_Load(null, EventArgs.Empty);

                // Assert
                Assert.AreEqual("testUser", _form.txtTenDangNhap.Text);
                Assert.AreEqual("testPassword", _form.txtMatKhau.Text);
                Assert.IsTrue(_form.rbtnLuuMatKhau.Checked);
            }

            [TestMethod]
            public void btnAnHien_Click_ShouldTogglePasswordVisibility()
            {
                // Arrange
                _form.txtMatKhau.PasswordChar = '•';

                // Act
                _form.btnAnHien_Click(null, EventArgs.Empty);

                // Assert
                Assert.AreEqual('\0', _form.txtMatKhau.PasswordChar); // Password should be visible

                // Act again to hide password
                _form.btnAnHien_Click(null, EventArgs.Empty);

                // Assert
                Assert.AreEqual('•', _form.txtMatKhau.PasswordChar); // Password should be hidden
            }

            [TestMethod]
            public void txtThongTin_TextChanged_ShouldEnableLoginButton_WhenBothFieldsAreFilled()
            {
                // Arrange
                _form.txtTenDangNhap.Text = "testUser";
                _form.txtMatKhau.Text = "testPassword";

                // Act
                _form.txtThongTin_TextChanged(null, EventArgs.Empty);

                // Assert
                Assert.IsTrue(_form.btnDangNhap.Enabled);
            }

            [TestMethod]
            public void btnDangNhap_Click_ShouldShowErrorMessage_WhenLoginFails()
            {
                // Arrange
                _mockNhanVienBUS.Setup(m => m.KiemTraNhanVien(It.IsAny<string>(), It.IsAny<string>(), out It.Ref<NhanVienViewModel>.IsAny))
                                .Returns(false);
                _form.txtTenDangNhap.Text = "wrongUser";
                _form.txtMatKhau.Text = "wrongPassword";

                // Act
                using (var messageBox = new MessageBoxSpy())
                {
                    _form.btnDangNhap_Click(null, EventArgs.Empty);

                    // Assert
                    Assert.IsTrue(messageBox.IsMessageBoxShown);
                    Assert.AreEqual("Đăng nhập không thành công", messageBox.Message);
                }
            }

            [TestMethod]
            public void btnDangNhap_Click_ShouldOpenNewForm_WhenLoginIsSuccessful()
            {
                // Arrange
                var mockNhanVienViewModel = new NhanVienViewModel { TenNhanVien = "testUser" };
                _mockNhanVienBUS.Setup(m => m.KiemTraNhanVien(It.IsAny<string>(), It.IsAny<string>(), out It.Ref<NhanVienViewModel>.IsAny))
                                .Returns(true)
                                .Callback((string username, string password, out NhanVienViewModel nv) =>
                                {
                                    nv = mockNhanVienViewModel;
                                });

                _form.txtTenDangNhap.Text = "testUser";
                _form.txtMatKhau.Text = "testPassword";

                // Act
                _form.btnDangNhap_Click(null, EventArgs.Empty);

                // Assert
                // Check if the form was successfully opened (assuming FormGiaoDien is opened on successful login)
                Assert.IsTrue(_form.Visible == false);
            }
        }

        // Helper class to spy on MessageBox calls
        public class MessageBoxSpy : IDisposable
        {
            public string Message { get; private set; }
            public bool IsMessageBoxShown { get; private set; }

            public MessageBoxSpy()
            {
                IsMessageBoxShown = false;
                MessageBox.SetMessageBoxCallback(Callback);
            }

            private void Callback(string message, string caption)
            {
                IsMessageBoxShown = true;
                Message = message;
            }

            public void Dispose()
            {
                MessageBox.SetMessageBoxCallback(null);
            }
        }
    }
}
}
