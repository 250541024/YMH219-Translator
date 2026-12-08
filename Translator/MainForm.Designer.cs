namespace Translator
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
                cancellation?.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlHeader = new System.Windows.Forms.Panel();
            lblTitle = new System.Windows.Forms.Label();
            lblSubtitle = new System.Windows.Forms.Label();
            lblStatus = new System.Windows.Forms.Label();
            lblSourceLang = new System.Windows.Forms.Label();
            cmbSource = new System.Windows.Forms.ComboBox();
            btnSwap = new System.Windows.Forms.Button();
            lblTargetLang = new System.Windows.Forms.Label();
            cmbTarget = new System.Windows.Forms.ComboBox();
            txtSource = new System.Windows.Forms.TextBox();
            lblCount = new System.Windows.Forms.Label();
            txtTarget = new System.Windows.Forms.TextBox();
            lblMatch = new System.Windows.Forms.Label();
            btnTranslate = new System.Windows.Forms.Button();
            btnClear = new System.Windows.Forms.Button();
            barBusy = new System.Windows.Forms.ProgressBar();
            btnCopy = new System.Windows.Forms.Button();
            statusStrip = new System.Windows.Forms.StatusStrip();
            tsslStatus = new System.Windows.Forms.ToolStripStatusLabel();
            toolTip = new System.Windows.Forms.ToolTip();
            pnlHeader.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            //
            // pnlHeader
            //
            pnlHeader.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            pnlHeader.Controls.Add(lblStatus);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            pnlHeader.Location = new System.Drawing.Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new System.Drawing.Size(960, 72);
            pnlHeader.TabIndex = 0;
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.White;
            lblTitle.Location = new System.Drawing.Point(14, 8);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Çok Dilli Sözlük ve Çeviri";
            //
            // lblSubtitle
            //
            lblSubtitle.AutoSize = true;
            lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            lblSubtitle.Location = new System.Drawing.Point(17, 44);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Yazdığınız metni seçtiğiniz dile çevirir.";
            //
            // lblStatus
            //
            lblStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblStatus.ForeColor = System.Drawing.Color.White;
            lblStatus.Location = new System.Drawing.Point(726, 16);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new System.Drawing.Size(220, 40);
            lblStatus.Text = "●  HAZIR";
            lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblSourceLang
            //
            lblSourceLang.AutoSize = true;
            lblSourceLang.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblSourceLang.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblSourceLang.Location = new System.Drawing.Point(14, 84);
            lblSourceLang.Name = "lblSourceLang";
            lblSourceLang.Text = "Kaynak dil";
            //
            // cmbSource
            //
            cmbSource.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbSource.Font = new System.Drawing.Font("Segoe UI", 11F);
            cmbSource.Location = new System.Drawing.Point(14, 104);
            cmbSource.MaxDropDownItems = 15;
            cmbSource.Name = "cmbSource";
            cmbSource.Size = new System.Drawing.Size(440, 28);
            cmbSource.TabIndex = 1;
            cmbSource.SelectedIndexChanged += Languages_Changed;
            //
            // btnSwap
            //
            btnSwap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSwap.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(148, 163, 184);
            btnSwap.BackColor = System.Drawing.Color.White;
            btnSwap.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            btnSwap.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnSwap.Location = new System.Drawing.Point(461, 102);
            btnSwap.Name = "btnSwap";
            btnSwap.Size = new System.Drawing.Size(38, 32);
            btnSwap.TabIndex = 2;
            btnSwap.Text = "⇄";
            btnSwap.UseVisualStyleBackColor = false;
            btnSwap.Click += BtnSwap_Click;
            //
            // lblTargetLang
            //
            lblTargetLang.AutoSize = true;
            lblTargetLang.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblTargetLang.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblTargetLang.Location = new System.Drawing.Point(506, 84);
            lblTargetLang.Name = "lblTargetLang";
            lblTargetLang.Text = "Hedef dil";
            //
            // cmbTarget
            //
            cmbTarget.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbTarget.Font = new System.Drawing.Font("Segoe UI", 11F);
            cmbTarget.Location = new System.Drawing.Point(506, 104);
            cmbTarget.MaxDropDownItems = 15;
            cmbTarget.Name = "cmbTarget";
            cmbTarget.Size = new System.Drawing.Size(440, 28);
            cmbTarget.TabIndex = 3;
            cmbTarget.SelectedIndexChanged += Languages_Changed;
            //
            // txtSource
            //
            txtSource.Font = new System.Drawing.Font("Segoe UI", 12F);
            txtSource.Location = new System.Drawing.Point(14, 142);
            txtSource.Multiline = true;
            txtSource.Name = "txtSource";
            txtSource.PlaceholderText = "Çevirmek istediğiniz metni yazın…";
            txtSource.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            txtSource.Size = new System.Drawing.Size(440, 300);
            txtSource.TabIndex = 4;
            txtSource.TextChanged += TxtSource_TextChanged;
            //
            // lblCount
            //
            lblCount.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblCount.Location = new System.Drawing.Point(254, 446);
            lblCount.Name = "lblCount";
            lblCount.Size = new System.Drawing.Size(200, 18);
            lblCount.Text = "0 / 500";
            lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtTarget
            //
            txtTarget.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            txtTarget.Font = new System.Drawing.Font("Segoe UI", 12F);
            txtTarget.Location = new System.Drawing.Point(506, 142);
            txtTarget.Multiline = true;
            txtTarget.Name = "txtTarget";
            txtTarget.PlaceholderText = "Çeviri burada görünecek.";
            txtTarget.ReadOnly = true;
            txtTarget.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            txtTarget.Size = new System.Drawing.Size(440, 300);
            txtTarget.TabIndex = 8;
            //
            // lblMatch
            //
            lblMatch.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblMatch.Location = new System.Drawing.Point(506, 446);
            lblMatch.Name = "lblMatch";
            lblMatch.Size = new System.Drawing.Size(440, 18);
            lblMatch.Text = "";
            //
            // btnTranslate
            //
            btnTranslate.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnTranslate.FlatAppearance.BorderSize = 0;
            btnTranslate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnTranslate.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnTranslate.ForeColor = System.Drawing.Color.White;
            btnTranslate.Location = new System.Drawing.Point(14, 474);
            btnTranslate.Name = "btnTranslate";
            btnTranslate.Size = new System.Drawing.Size(190, 44);
            btnTranslate.TabIndex = 5;
            btnTranslate.Text = "Çevir";
            btnTranslate.UseVisualStyleBackColor = false;
            btnTranslate.Click += BtnTranslate_Click;
            //
            // btnClear
            //
            btnClear.Font = new System.Drawing.Font("Segoe UI", 10F);
            btnClear.Location = new System.Drawing.Point(212, 474);
            btnClear.Name = "btnClear";
            btnClear.Size = new System.Drawing.Size(110, 44);
            btnClear.TabIndex = 6;
            btnClear.Text = "Temizle";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += BtnClear_Click;
            //
            // barBusy
            //
            barBusy.Location = new System.Drawing.Point(334, 488);
            barBusy.MarqueeAnimationSpeed = 25;
            barBusy.Name = "barBusy";
            barBusy.Size = new System.Drawing.Size(120, 16);
            barBusy.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            barBusy.Visible = false;
            //
            // btnCopy
            //
            btnCopy.Font = new System.Drawing.Font("Segoe UI", 10F);
            btnCopy.Location = new System.Drawing.Point(506, 474);
            btnCopy.Name = "btnCopy";
            btnCopy.Size = new System.Drawing.Size(150, 44);
            btnCopy.TabIndex = 7;
            btnCopy.Text = "Çeviriyi Kopyala";
            btnCopy.UseVisualStyleBackColor = true;
            btnCopy.Click += BtnCopy_Click;
            //
            // statusStrip
            //
            statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { tsslStatus });
            statusStrip.Location = new System.Drawing.Point(0, 538);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new System.Drawing.Size(960, 22);
            //
            // tsslStatus
            //
            tsslStatus.Name = "tsslStatus";
            tsslStatus.Spring = true;
            tsslStatus.Text = "Hazır";
            tsslStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // MainForm
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            ClientSize = new System.Drawing.Size(960, 560);
            Controls.Add(statusStrip);
            Controls.Add(btnCopy);
            Controls.Add(barBusy);
            Controls.Add(btnClear);
            Controls.Add(btnTranslate);
            Controls.Add(lblMatch);
            Controls.Add(txtTarget);
            Controls.Add(lblCount);
            Controls.Add(txtSource);
            Controls.Add(cmbTarget);
            Controls.Add(lblTargetLang);
            Controls.Add(btnSwap);
            Controls.Add(cmbSource);
            Controls.Add(lblSourceLang);
            Controls.Add(pnlHeader);
            Font = new System.Drawing.Font("Segoe UI", 9F);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Çok Dilli Sözlük ve Çeviri";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblSourceLang;
        private System.Windows.Forms.ComboBox cmbSource;
        private System.Windows.Forms.Button btnSwap;
        private System.Windows.Forms.Label lblTargetLang;
        private System.Windows.Forms.ComboBox cmbTarget;
        private System.Windows.Forms.TextBox txtSource;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.TextBox txtTarget;
        private System.Windows.Forms.Label lblMatch;
        private System.Windows.Forms.Button btnTranslate;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.ProgressBar barBusy;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel tsslStatus;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
