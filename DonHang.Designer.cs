namespace BAITAPLON
{
    partial class DonHang
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            panelHeader = new Panel();
            label1 = new Label();
            dgvDH = new DataGridView();
            panelActions = new Panel();
            btnReset = new Button();
            btnCancel = new Button();
            btnPrint = new Button();
            btnBack = new Button();
            colMaDH = new DataGridViewTextBoxColumn();
            colMaTK = new DataGridViewTextBoxColumn();
            colNgay = new DataGridViewTextBoxColumn();
            colTongTien = new DataGridViewTextBoxColumn();
            colTrangThai = new DataGridViewTextBoxColumn();
            panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDH).BeginInit();
            panelActions.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.SteelBlue;
            panelHeader.Controls.Add(label1);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(800, 70);
            panelHeader.TabIndex = 0;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(800, 70);
            label1.TabIndex = 0;
            label1.Text = "ĐƠN HÀNG CỦA TÔI";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dgvDH
            // 
            dgvDH.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDH.BackgroundColor = Color.White;
            dgvDH.BorderStyle = BorderStyle.Fixed3D;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.LightSteelBlue;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvDH.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvDH.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDH.Columns.AddRange(new DataGridViewColumn[] { colMaDH, colMaTK, colNgay, colTongTien, colTrangThai });
            dgvDH.EnableHeadersVisualStyles = false;
            dgvDH.Location = new Point(20, 90);
            dgvDH.Name = "dgvDH";
            dgvDH.RowHeadersWidth = 51;
            dgvDH.RowTemplate.Height = 28;
            dgvDH.Size = new Size(760, 220);
            dgvDH.TabIndex = 1;
            // 
            // panelActions
            // 
            panelActions.BackColor = Color.WhiteSmoke;
            panelActions.Controls.Add(btnReset);
            panelActions.Controls.Add(btnCancel);
            panelActions.Controls.Add(btnPrint);
            panelActions.Controls.Add(btnBack);
            panelActions.Dock = DockStyle.Bottom;
            panelActions.Location = new Point(0, 380);
            panelActions.Name = "panelActions";
            panelActions.Size = new Size(800, 70);
            panelActions.TabIndex = 2;
            // 
            // btnReset
            // 
            btnReset.BackColor = Color.SteelBlue;
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.Font = new Font("Segoe UI", 10F);
            btnReset.ForeColor = Color.White;
            btnReset.Location = new Point(30, 20);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(100, 35);
            btnReset.TabIndex = 0;
            btnReset.Text = "Làm mới";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Firebrick;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(170, 20);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 35);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Hủy đơn";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnPrint
            // 
            btnPrint.BackColor = Color.SeaGreen;
            btnPrint.FlatStyle = FlatStyle.Flat;
            btnPrint.Font = new Font("Segoe UI", 10F);
            btnPrint.ForeColor = Color.White;
            btnPrint.Location = new Point(310, 20);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(130, 35);
            btnPrint.TabIndex = 2;
            btnPrint.Text = "Xuất hóa đơn";
            btnPrint.UseVisualStyleBackColor = false;
            btnPrint.Click += btnPrint_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.Gray;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 10F);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(470, 20);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(100, 35);
            btnBack.TabIndex = 3;
            btnBack.Text = "Trở về";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // colMaDH
            // 
            colMaDH.DataPropertyName = "MaDH";
            colMaDH.HeaderText = "Mã đơn";
            colMaDH.MinimumWidth = 6;
            colMaDH.Name = "colMaDH";
            // 
            // colMaTK
            // 
            colMaTK.DataPropertyName = "MaTK";
            colMaTK.HeaderText = "Mã TK";
            colMaTK.MinimumWidth = 6;
            colMaTK.Name = "colMaTK";
            // 
            // colNgay
            // 
            colNgay.DataPropertyName = "NgayLap";
            colNgay.HeaderText = "Ngày đặt";
            colNgay.MinimumWidth = 6;
            colNgay.Name = "colNgay";
            // 
            // colTongTien
            // 
            colTongTien.DataPropertyName = "TongTien";
            colTongTien.HeaderText = "Tổng tiền";
            colTongTien.MinimumWidth = 6;
            colTongTien.Name = "colTongTien";
            // 
            // colTrangThai
            // 
            colTrangThai.DataPropertyName = "TrangThai";
            colTrangThai.HeaderText = "Trạng thái";
            colTrangThai.MinimumWidth = 6;
            colTrangThai.Name = "colTrangThai";
            // 
            // DonHang
            // 
            ClientSize = new Size(800, 450);
            Controls.Add(dgvDH);
            Controls.Add(panelHeader);
            Controls.Add(panelActions);
            Name = "DonHang";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đơn Hàng";
            Load += DonHang_Load;
            panelHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDH).EndInit();
            panelActions.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Panel panelActions;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvDH;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnBack;
        private DataGridViewTextBoxColumn colMaDH;
        private DataGridViewTextBoxColumn colMaTK;
        private DataGridViewTextBoxColumn colNgay;
        private DataGridViewTextBoxColumn colTongTien;
        private DataGridViewTextBoxColumn colTrangThai;
    }
}
