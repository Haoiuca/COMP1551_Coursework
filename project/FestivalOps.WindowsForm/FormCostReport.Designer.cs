namespace FestivalOps.WindowsForm
{
    partial class FormCostReport
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle headerCellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle alternatingRowStyle = new DataGridViewCellStyle();
            labelTitle = new Label();
            labelSubtitle = new Label();
            dataGridViewReport = new DataGridView();
            labelTotalPeople = new Label();
            labelTotalCost = new Label();
            buttonRefresh = new Button();
            buttonClose = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewReport).BeginInit();
            SuspendLayout();
            //
            // labelTitle
            //
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.ForeColor = SystemColors.MenuHighlight;
            labelTitle.Location = new Point(22, 18);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(202, 28);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Cost Report by Role";
            //
            // labelSubtitle
            //
            labelSubtitle.AutoSize = true;
            labelSubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            labelSubtitle.ForeColor = Color.DimGray;
            labelSubtitle.Location = new Point(22, 50);
            labelSubtitle.Name = "labelSubtitle";
            labelSubtitle.Size = new Size(446, 15);
            labelSubtitle.TabIndex = 1;
            labelSubtitle.Text = "Performer = fee; Crew = hourly rate x weekly hours; vendors are not paid.";
            //
            // dataGridViewReport
            //
            dataGridViewReport.AllowUserToAddRows = false;
            dataGridViewReport.AllowUserToDeleteRows = false;
            dataGridViewReport.AllowUserToResizeRows = false;
            alternatingRowStyle.BackColor = Color.AliceBlue;
            dataGridViewReport.AlternatingRowsDefaultCellStyle = alternatingRowStyle;
            dataGridViewReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewReport.BackgroundColor = Color.White;
            dataGridViewReport.BorderStyle = BorderStyle.Fixed3D;
            headerCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerCellStyle.BackColor = Color.LightSteelBlue;
            headerCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            headerCellStyle.ForeColor = SystemColors.WindowText;
            headerCellStyle.SelectionBackColor = SystemColors.Highlight;
            headerCellStyle.SelectionForeColor = SystemColors.HighlightText;
            headerCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridViewReport.ColumnHeadersDefaultCellStyle = headerCellStyle;
            dataGridViewReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewReport.EnableHeadersVisualStyles = false;
            dataGridViewReport.Location = new Point(22, 80);
            dataGridViewReport.MultiSelect = false;
            dataGridViewReport.Name = "dataGridViewReport";
            dataGridViewReport.ReadOnly = true;
            dataGridViewReport.RowHeadersVisible = false;
            dataGridViewReport.RowTemplate.Height = 30;
            dataGridViewReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewReport.Size = new Size(516, 195);
            dataGridViewReport.TabIndex = 2;
            //
            // labelTotalPeople
            //
            labelTotalPeople.AutoSize = true;
            labelTotalPeople.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTotalPeople.ForeColor = SystemColors.ControlText;
            labelTotalPeople.Location = new Point(22, 290);
            labelTotalPeople.Name = "labelTotalPeople";
            labelTotalPeople.Size = new Size(116, 19);
            labelTotalPeople.TabIndex = 3;
            labelTotalPeople.Text = "Total People: 0";
            //
            // labelTotalCost
            //
            labelTotalCost.AutoSize = true;
            labelTotalCost.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTotalCost.ForeColor = SystemColors.HotTrack;
            labelTotalCost.Location = new Point(240, 290);
            labelTotalCost.Name = "labelTotalCost";
            labelTotalCost.Size = new Size(203, 19);
            labelTotalCost.TabIndex = 4;
            labelTotalCost.Text = "Total Estimated Cost: 0.00";
            //
            // buttonRefresh
            //
            buttonRefresh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonRefresh.ForeColor = SystemColors.HotTrack;
            buttonRefresh.Location = new Point(342, 328);
            buttonRefresh.Name = "buttonRefresh";
            buttonRefresh.Size = new Size(94, 34);
            buttonRefresh.TabIndex = 5;
            buttonRefresh.Text = "Refresh";
            buttonRefresh.UseVisualStyleBackColor = true;
            buttonRefresh.Click += buttonRefresh_Click;
            //
            // buttonClose
            //
            buttonClose.DialogResult = DialogResult.OK;
            buttonClose.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonClose.Location = new Point(444, 328);
            buttonClose.Name = "buttonClose";
            buttonClose.Size = new Size(94, 34);
            buttonClose.TabIndex = 6;
            buttonClose.Text = "Close";
            buttonClose.UseVisualStyleBackColor = true;
            buttonClose.Click += buttonClose_Click;
            //
            // FormCostReport
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = buttonClose;
            ClientSize = new Size(560, 380);
            Controls.Add(buttonClose);
            Controls.Add(buttonRefresh);
            Controls.Add(labelTotalCost);
            Controls.Add(labelTotalPeople);
            Controls.Add(dataGridViewReport);
            Controls.Add(labelSubtitle);
            Controls.Add(labelTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormCostReport";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Festival Operations — Cost Report";
            Load += FormCostReport_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewReport).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private Label labelSubtitle;
        private DataGridView dataGridViewReport;
        private Label labelTotalPeople;
        private Label labelTotalCost;
        private Button buttonRefresh;
        private Button buttonClose;
    }
}
