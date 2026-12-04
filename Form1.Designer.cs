namespace FacilityInspectionSystem
{
    partial class Form1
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlFacility = new System.Windows.Forms.Panel();
            this.lblFacility = new System.Windows.Forms.Label();
            this.txtFacility = new System.Windows.Forms.TextBox();
            this.pnlManager = new System.Windows.Forms.Panel();
            this.lblManager = new System.Windows.Forms.Label();
            this.txtManager = new System.Windows.Forms.TextBox();
            this.pnlFacilityType = new System.Windows.Forms.Panel();
            this.lblFacilityType = new System.Windows.Forms.Label();
            this.cboFacilityType = new System.Windows.Forms.ComboBox();
            this.pnlStatus = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.pnlCheckDate = new System.Windows.Forms.Panel();
            this.lblCheckDate = new System.Windows.Forms.Label();
            this.dtpCheckDate = new System.Windows.Forms.DateTimePicker();
            this.btnInsert = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnLoad = new System.Windows.Forms.Button();
            this.pnlListArea = new System.Windows.Forms.Panel();
            this.lblListTitle = new System.Windows.Forms.Label();
            this.IvFacility = new System.Windows.Forms.ListView();
            this.colFacilityName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colManager = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colFacilityType = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colCheckDate = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.pnlFacility.SuspendLayout();
            this.pnlManager.SuspendLayout();
            this.pnlFacilityType.SuspendLayout();
            this.pnlStatus.SuspendLayout();
            this.pnlCheckDate.SuspendLayout();
            this.pnlListArea.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("맑은 고딕", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(24, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(652, 34);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "시설 점검 관리";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlFacility
            // 
            this.pnlFacility.BackColor = System.Drawing.Color.White;
            this.pnlFacility.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFacility.Controls.Add(this.txtFacility);
            this.pnlFacility.Controls.Add(this.lblFacility);
            this.pnlFacility.Location = new System.Drawing.Point(24, 60);
            this.pnlFacility.Name = "pnlFacility";
            this.pnlFacility.Size = new System.Drawing.Size(316, 72);
            this.pnlFacility.TabIndex = 1;
            // 
            // lblFacility
            // 
            this.lblFacility.AutoSize = true;
            this.lblFacility.Font = new System.Drawing.Font("맑은 고딕", 9.5F);
            this.lblFacility.ForeColor = System.Drawing.Color.DimGray;
            this.lblFacility.Location = new System.Drawing.Point(14, 10);
            this.lblFacility.Name = "lblFacility";
            this.lblFacility.Size = new System.Drawing.Size(54, 17);
            this.lblFacility.TabIndex = 0;
            this.lblFacility.Text = "시설명";
            // 
            // txtFacility
            // 
            this.txtFacility.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFacility.Font = new System.Drawing.Font("맑은 고딕", 11F);
            this.txtFacility.Location = new System.Drawing.Point(16, 35);
            this.txtFacility.Name = "txtFacility";
            this.txtFacility.Size = new System.Drawing.Size(284, 24);
            this.txtFacility.TabIndex = 1;
            // 
            // pnlManager
            // 
            this.pnlManager.BackColor = System.Drawing.Color.White;
            this.pnlManager.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlManager.Controls.Add(this.txtManager);
            this.pnlManager.Controls.Add(this.lblManager);
            this.pnlManager.Location = new System.Drawing.Point(360, 60);
            this.pnlManager.Name = "pnlManager";
            this.pnlManager.Size = new System.Drawing.Size(316, 72);
            this.pnlManager.TabIndex = 2;
            // 
            // lblManager
            // 
            this.lblManager.AutoSize = true;
            this.lblManager.Font = new System.Drawing.Font("맑은 고딕", 9.5F);
            this.lblManager.ForeColor = System.Drawing.Color.DimGray;
            this.lblManager.Location = new System.Drawing.Point(14, 10);
            this.lblManager.Name = "lblManager";
            this.lblManager.Size = new System.Drawing.Size(54, 17);
            this.lblManager.TabIndex = 0;
            this.lblManager.Text = "담당자";
            // 
            // txtManager
            // 
            this.txtManager.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtManager.Font = new System.Drawing.Font("맑은 고딕", 11F);
            this.txtManager.Location = new System.Drawing.Point(16, 35);
            this.txtManager.Name = "txtManager";
            this.txtManager.Size = new System.Drawing.Size(284, 24);
            this.txtManager.TabIndex = 1;
            // 
            // pnlFacilityType
            // 
            this.pnlFacilityType.BackColor = System.Drawing.Color.White;
            this.pnlFacilityType.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFacilityType.Controls.Add(this.cboFacilityType);
            this.pnlFacilityType.Controls.Add(this.lblFacilityType);
            this.pnlFacilityType.Location = new System.Drawing.Point(24, 142);
            this.pnlFacilityType.Name = "pnlFacilityType";
            this.pnlFacilityType.Size = new System.Drawing.Size(316, 72);
            this.pnlFacilityType.TabIndex = 3;
            // 
            // lblFacilityType
            // 
            this.lblFacilityType.AutoSize = true;
            this.lblFacilityType.Font = new System.Drawing.Font("맑은 고딕", 9.5F);
            this.lblFacilityType.ForeColor = System.Drawing.Color.DimGray;
            this.lblFacilityType.Location = new System.Drawing.Point(14, 10);
            this.lblFacilityType.Name = "lblFacilityType";
            this.lblFacilityType.Size = new System.Drawing.Size(68, 17);
            this.lblFacilityType.TabIndex = 0;
            this.lblFacilityType.Text = "시설 종류";
            // 
            // cboFacilityType
            // 
            this.cboFacilityType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFacilityType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboFacilityType.Font = new System.Drawing.Font("맑은 고딕", 10.5F);
            this.cboFacilityType.FormattingEnabled = true;
            this.cboFacilityType.Items.AddRange(new object[] {
            "강의실",
            "실습실",
            "사무실",
            "기타"});
            this.cboFacilityType.Location = new System.Drawing.Point(16, 34);
            this.cboFacilityType.Name = "cboFacilityType";
            this.cboFacilityType.Size = new System.Drawing.Size(284, 27);
            this.cboFacilityType.TabIndex = 1;
            // 
            // pnlStatus
            // 
            this.pnlStatus.BackColor = System.Drawing.Color.White;
            this.pnlStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlStatus.Controls.Add(this.cboStatus);
            this.pnlStatus.Controls.Add(this.lblStatus);
            this.pnlStatus.Location = new System.Drawing.Point(360, 142);
            this.pnlStatus.Name = "pnlStatus";
            this.pnlStatus.Size = new System.Drawing.Size(316, 72);
            this.pnlStatus.TabIndex = 4;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("맑은 고딕", 9.5F);
            this.lblStatus.ForeColor = System.Drawing.Color.DimGray;
            this.lblStatus.Location = new System.Drawing.Point(14, 10);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(68, 17);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "점검 상태";
            // 
            // cboStatus
            // 
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboStatus.Font = new System.Drawing.Font("맑은 고딕", 10.5F);
            this.cboStatus.FormattingEnabled = true;
            this.cboStatus.Items.AddRange(new object[] {
            "정상",
            "수리필요",
            "점검예정"});
            this.cboStatus.Location = new System.Drawing.Point(16, 34);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(284, 27);
            this.cboStatus.TabIndex = 1;
            // 
            // pnlCheckDate
            // 
            this.pnlCheckDate.BackColor = System.Drawing.Color.White;
            this.pnlCheckDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCheckDate.Controls.Add(this.dtpCheckDate);
            this.pnlCheckDate.Controls.Add(this.lblCheckDate);
            this.pnlCheckDate.Location = new System.Drawing.Point(24, 224);
            this.pnlCheckDate.Name = "pnlCheckDate";
            this.pnlCheckDate.Size = new System.Drawing.Size(652, 72);
            this.pnlCheckDate.TabIndex = 5;
            // 
            // lblCheckDate
            // 
            this.lblCheckDate.AutoSize = true;
            this.lblCheckDate.Font = new System.Drawing.Font("맑은 고딕", 9.5F);
            this.lblCheckDate.ForeColor = System.Drawing.Color.DimGray;
            this.lblCheckDate.Location = new System.Drawing.Point(14, 10);
            this.lblCheckDate.Name = "lblCheckDate";
            this.lblCheckDate.Size = new System.Drawing.Size(68, 17);
            this.lblCheckDate.TabIndex = 0;
            this.lblCheckDate.Text = "점검 날짜";
            // 
            // dtpCheckDate
            // 
            this.dtpCheckDate.Font = new System.Drawing.Font("맑은 고딕", 10.5F);
            this.dtpCheckDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpCheckDate.Location = new System.Drawing.Point(16, 34);
            this.dtpCheckDate.Name = "dtpCheckDate";
            this.dtpCheckDate.Size = new System.Drawing.Size(240, 27);
            this.dtpCheckDate.TabIndex = 1;
            // 
            // btnInsert
            // 
            this.btnInsert.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(242)))), ((int)(((byte)(226)))));
            this.btnInsert.FlatAppearance.BorderSize = 0;
            this.btnInsert.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInsert.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.btnInsert.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(120)))), ((int)(((byte)(64)))));
            this.btnInsert.Location = new System.Drawing.Point(180, 312);
            this.btnInsert.Name = "btnInsert";
            this.btnInsert.Size = new System.Drawing.Size(72, 38);
            this.btnInsert.TabIndex = 6;
            this.btnInsert.Text = "등록";
            this.btnInsert.UseVisualStyleBackColor = false;
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(242)))), ((int)(((byte)(226)))));
            this.btnUpdate.FlatAppearance.BorderSize = 0;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(120)))), ((int)(((byte)(64)))));
            this.btnUpdate.Location = new System.Drawing.Point(260, 312);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(72, 38);
            this.btnUpdate.TabIndex = 7;
            this.btnUpdate.Text = "수정";
            this.btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(52)))), ((int)(((byte)(52)))));
            this.btnDelete.Location = new System.Drawing.Point(340, 312);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(72, 38);
            this.btnDelete.TabIndex = 8;
            this.btnDelete.Text = "삭제";
            this.btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnLoad
            // 
            this.btnLoad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.btnLoad.FlatAppearance.BorderSize = 0;
            this.btnLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoad.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.btnLoad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnLoad.Location = new System.Drawing.Point(420, 312);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(96, 38);
            this.btnLoad.TabIndex = 9;
            this.btnLoad.Text = "전체조회";
            this.btnLoad.UseVisualStyleBackColor = false;
            // 
            // pnlListArea
            // 
            this.pnlListArea.BackColor = System.Drawing.Color.White;
            this.pnlListArea.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlListArea.Controls.Add(this.IvFacility);
            this.pnlListArea.Controls.Add(this.lblListTitle);
            this.pnlListArea.Location = new System.Drawing.Point(24, 366);
            this.pnlListArea.Name = "pnlListArea";
            this.pnlListArea.Size = new System.Drawing.Size(652, 230);
            this.pnlListArea.TabIndex = 10;
            // 
            // lblListTitle
            // 
            this.lblListTitle.AutoSize = true;
            this.lblListTitle.Font = new System.Drawing.Font("맑은 고딕", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblListTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblListTitle.Location = new System.Drawing.Point(16, 14);
            this.lblListTitle.Name = "lblListTitle";
            this.lblListTitle.Size = new System.Drawing.Size(176, 19);
            this.lblListTitle.TabIndex = 0;
            this.lblListTitle.Text = "시설 점검 목록 (ListView)";
            // 
            // IvFacility
            // 
            this.IvFacility.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.IvFacility.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colFacilityName,
            this.colManager,
            this.colFacilityType,
            this.colStatus,
            this.colCheckDate});
            this.IvFacility.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.IvFacility.FullRowSelect = true;
            this.IvFacility.GridLines = true;
            this.IvFacility.Location = new System.Drawing.Point(16, 44);
            this.IvFacility.MultiSelect = false;
            this.IvFacility.Name = "IvFacility";
            this.IvFacility.Size = new System.Drawing.Size(618, 170);
            this.IvFacility.TabIndex = 1;
            this.IvFacility.UseCompatibleStateImageBehavior = false;
            this.IvFacility.View = System.Windows.Forms.View.Details;
            // 
            // colFacilityName
            // 
            this.colFacilityName.Text = "시설명";
            this.colFacilityName.Width = 145;
            // 
            // colManager
            // 
            this.colManager.Text = "담당자";
            this.colManager.Width = 110;
            // 
            // colFacilityType
            // 
            this.colFacilityType.Text = "종류";
            this.colFacilityType.Width = 110;
            // 
            // colStatus
            // 
            this.colStatus.Text = "상태";
            this.colStatus.Width = 110;
            // 
            // colCheckDate
            // 
            this.colCheckDate.Text = "점검날짜";
            this.colCheckDate.Width = 125;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(700, 620);
            this.Controls.Add(this.pnlListArea);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnInsert);
            this.Controls.Add(this.pnlCheckDate);
            this.Controls.Add(this.pnlStatus);
            this.Controls.Add(this.pnlFacilityType);
            this.Controls.Add(this.pnlManager);
            this.Controls.Add(this.pnlFacility);
            this.Controls.Add(this.lblTitle);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "시설 점검 관리";
            this.pnlFacility.ResumeLayout(false);
            this.pnlFacility.PerformLayout();
            this.pnlManager.ResumeLayout(false);
            this.pnlManager.PerformLayout();
            this.pnlFacilityType.ResumeLayout(false);
            this.pnlFacilityType.PerformLayout();
            this.pnlStatus.ResumeLayout(false);
            this.pnlStatus.PerformLayout();
            this.pnlCheckDate.ResumeLayout(false);
            this.pnlCheckDate.PerformLayout();
            this.pnlListArea.ResumeLayout(false);
            this.pnlListArea.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlFacility;
        private System.Windows.Forms.Label lblFacility;
        private System.Windows.Forms.TextBox txtFacility;
        private System.Windows.Forms.Panel pnlManager;
        private System.Windows.Forms.Label lblManager;
        private System.Windows.Forms.TextBox txtManager;
        private System.Windows.Forms.Panel pnlFacilityType;
        private System.Windows.Forms.Label lblFacilityType;
        private System.Windows.Forms.ComboBox cboFacilityType;
        private System.Windows.Forms.Panel pnlStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.Panel pnlCheckDate;
        private System.Windows.Forms.Label lblCheckDate;
        private System.Windows.Forms.DateTimePicker dtpCheckDate;
        private System.Windows.Forms.Button btnInsert;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Panel pnlListArea;
        private System.Windows.Forms.Label lblListTitle;
        private System.Windows.Forms.ListView IvFacility;
        private System.Windows.Forms.ColumnHeader colFacilityName;
        private System.Windows.Forms.ColumnHeader colManager;
        private System.Windows.Forms.ColumnHeader colFacilityType;
        private System.Windows.Forms.ColumnHeader colStatus;
        private System.Windows.Forms.ColumnHeader colCheckDate;
    }
}