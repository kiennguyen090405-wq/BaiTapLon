using System;
using System.Drawing;
using System.Windows.Forms;

namespace BAITAPLON
{
    public partial class PaymentOptionForm : Form
    {
        public string SelectedOption { get; private set; } = "";

        public PaymentOptionForm()
        {

            Text = "Chọn phương thức thanh toán";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(400, 180);
            MaximizeBox = false;
            MinimizeBox = false;

            int btnWidth = 130;
            int btnHeight = 60;
            int spacing = 30;

            // Nút Tiền mặt
            Button btnTienMat = new Button()
            {
                Text = "Tiền mặt",
                Width = btnWidth,
                Height = btnHeight,
                Left = 40,
                Top = 40,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            btnTienMat.Click += (s, e) =>
            {
                SelectedOption = "CASH";
                DialogResult = DialogResult.OK;
                Close();
            };

            // Nút QR
            Button btnQR = new Button()
            {
                Text = "QR",
                Width = btnWidth,
                Height = btnHeight,
                Left = btnTienMat.Right + spacing,
                Top = 40,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            btnQR.Click += (s, e) =>
            {
                SelectedOption = "QR";
                DialogResult = DialogResult.OK;
                Close();
            };

            Controls.Add(btnTienMat);
            Controls.Add(btnQR);
        }
    }
}
