namespace FestivalOps.WindowsForm
{
    partial class FormPerson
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
            labelMode = new Label();
            labelName = new Label();
            textBoxName = new TextBox();
            labelTelephone = new Label();
            textBoxTelephone = new TextBox();
            labelEmail = new Label();
            textBoxEmail = new TextBox();
            labelRole = new Label();
            comboBoxRole = new ComboBox();
            groupBoxRoleDetails = new GroupBox();
            panelPerformer = new Panel();
            labelFee = new Label();
            textBoxFee = new TextBox();
            labelGenres = new Label();
            textBoxGenres = new TextBox();
            labelPerformerHint = new Label();
            panelCrew = new Panel();
            labelHourlyRate = new Label();
            textBoxHourlyRate = new TextBox();
            labelEmploymentType = new Label();
            comboBoxEmploymentType = new ComboBox();
            labelWeeklyHours = new Label();
            textBoxWeeklyHours = new TextBox();
            panelVendor = new Panel();
            labelBusinessName = new Label();
            textBoxBusinessName = new TextBox();
            labelCategories = new Label();
            textBoxCategories = new TextBox();
            labelVendorHint = new Label();
            buttonAdd = new Button();
            buttonUpdate = new Button();
            buttonDelete = new Button();
            buttonClear = new Button();
            buttonCostReport = new Button();
            buttonExportCsv = new Button();
            labelPeopleList = new Label();
            labelFilterRole = new Label();
            comboBoxFilterRole = new ComboBox();
            labelSearch = new Label();
            textBoxSearch = new TextBox();
            buttonSearch = new Button();
            buttonReset = new Button();
            dataGridViewPeople = new DataGridView();
            labelStatus = new Label();
            groupBoxRoleDetails.SuspendLayout();
            panelPerformer.SuspendLayout();
            panelCrew.SuspendLayout();
            panelVendor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPeople).BeginInit();
            SuspendLayout();
            //
            // labelTitle
            //
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.ForeColor = SystemColors.MenuHighlight;
            labelTitle.Location = new Point(24, 18);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(227, 30);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Festival Person Form";
            //
            // labelMode
            //
            labelMode.AutoSize = true;
            labelMode.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic, GraphicsUnit.Point, 0);
            labelMode.ForeColor = Color.DimGray;
            labelMode.Location = new Point(24, 52);
            labelMode.Name = "labelMode";
            labelMode.Size = new Size(165, 17);
            labelMode.TabIndex = 1;
            labelMode.Text = "Mode: Adding New Record";
            //
            // labelName
            //
            labelName.AutoSize = true;
            labelName.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelName.ForeColor = SystemColors.HotTrack;
            labelName.Location = new Point(24, 80);
            labelName.Name = "labelName";
            labelName.Size = new Size(49, 19);
            labelName.TabIndex = 2;
            labelName.Text = "Name";
            //
            // textBoxName
            //
            textBoxName.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxName.Location = new Point(24, 102);
            textBoxName.Name = "textBoxName";
            textBoxName.PlaceholderText = "e.g. Linh Nguyen";
            textBoxName.Size = new Size(350, 25);
            textBoxName.TabIndex = 3;
            //
            // labelTelephone
            //
            labelTelephone.AutoSize = true;
            labelTelephone.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTelephone.ForeColor = SystemColors.HotTrack;
            labelTelephone.Location = new Point(24, 138);
            labelTelephone.Name = "labelTelephone";
            labelTelephone.Size = new Size(79, 19);
            labelTelephone.TabIndex = 4;
            labelTelephone.Text = "Telephone";
            //
            // textBoxTelephone
            //
            textBoxTelephone.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxTelephone.Location = new Point(24, 160);
            textBoxTelephone.Name = "textBoxTelephone";
            textBoxTelephone.PlaceholderText = "e.g. 0901 234 567";
            textBoxTelephone.Size = new Size(350, 25);
            textBoxTelephone.TabIndex = 5;
            //
            // labelEmail
            //
            labelEmail.AutoSize = true;
            labelEmail.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelEmail.ForeColor = SystemColors.HotTrack;
            labelEmail.Location = new Point(24, 196);
            labelEmail.Name = "labelEmail";
            labelEmail.Size = new Size(46, 19);
            labelEmail.TabIndex = 6;
            labelEmail.Text = "Email";
            //
            // textBoxEmail
            //
            textBoxEmail.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxEmail.Location = new Point(24, 218);
            textBoxEmail.Name = "textBoxEmail";
            textBoxEmail.PlaceholderText = "e.g. linh.nguyen@example.com";
            textBoxEmail.Size = new Size(350, 25);
            textBoxEmail.TabIndex = 7;
            //
            // labelRole
            //
            labelRole.AutoSize = true;
            labelRole.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelRole.ForeColor = SystemColors.HotTrack;
            labelRole.Location = new Point(24, 254);
            labelRole.Name = "labelRole";
            labelRole.Size = new Size(40, 19);
            labelRole.TabIndex = 8;
            labelRole.Text = "Role";
            //
            // comboBoxRole
            //
            comboBoxRole.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxRole.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBoxRole.FormattingEnabled = true;
            comboBoxRole.Location = new Point(24, 276);
            comboBoxRole.Name = "comboBoxRole";
            comboBoxRole.Size = new Size(350, 25);
            comboBoxRole.TabIndex = 9;
            comboBoxRole.SelectedIndexChanged += comboBoxRole_SelectedIndexChanged;
            //
            // groupBoxRoleDetails
            //
            groupBoxRoleDetails.Controls.Add(panelPerformer);
            groupBoxRoleDetails.Controls.Add(panelCrew);
            groupBoxRoleDetails.Controls.Add(panelVendor);
            groupBoxRoleDetails.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBoxRoleDetails.ForeColor = SystemColors.HotTrack;
            groupBoxRoleDetails.Location = new Point(24, 316);
            groupBoxRoleDetails.Name = "groupBoxRoleDetails";
            groupBoxRoleDetails.Size = new Size(350, 210);
            groupBoxRoleDetails.TabIndex = 10;
            groupBoxRoleDetails.TabStop = false;
            groupBoxRoleDetails.Text = "Role-Specific Details";
            //
            // panelPerformer
            //
            panelPerformer.Controls.Add(labelFee);
            panelPerformer.Controls.Add(textBoxFee);
            panelPerformer.Controls.Add(labelGenres);
            panelPerformer.Controls.Add(textBoxGenres);
            panelPerformer.Controls.Add(labelPerformerHint);
            panelPerformer.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            panelPerformer.ForeColor = SystemColors.ControlText;
            panelPerformer.Location = new Point(10, 24);
            panelPerformer.Name = "panelPerformer";
            panelPerformer.Size = new Size(330, 176);
            panelPerformer.TabIndex = 0;
            //
            // labelFee
            //
            labelFee.AutoSize = true;
            labelFee.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelFee.ForeColor = SystemColors.HotTrack;
            labelFee.Location = new Point(6, 8);
            labelFee.Name = "labelFee";
            labelFee.Size = new Size(116, 17);
            labelFee.TabIndex = 0;
            labelFee.Text = "Performance Fee";
            //
            // textBoxFee
            //
            textBoxFee.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxFee.Location = new Point(6, 28);
            textBoxFee.Name = "textBoxFee";
            textBoxFee.PlaceholderText = "e.g. 2500.00";
            textBoxFee.Size = new Size(316, 25);
            textBoxFee.TabIndex = 1;
            //
            // labelGenres
            //
            labelGenres.AutoSize = true;
            labelGenres.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelGenres.ForeColor = SystemColors.HotTrack;
            labelGenres.Location = new Point(6, 68);
            labelGenres.Name = "labelGenres";
            labelGenres.Size = new Size(243, 17);
            labelGenres.TabIndex = 2;
            labelGenres.Text = "Genres (exactly 2, comma-separated)";
            //
            // textBoxGenres
            //
            textBoxGenres.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxGenres.Location = new Point(6, 88);
            textBoxGenres.Name = "textBoxGenres";
            textBoxGenres.PlaceholderText = "e.g. Rock, Indie";
            textBoxGenres.Size = new Size(316, 25);
            textBoxGenres.TabIndex = 3;
            //
            // labelPerformerHint
            //
            labelPerformerHint.AutoSize = true;
            labelPerformerHint.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic, GraphicsUnit.Point, 0);
            labelPerformerHint.ForeColor = Color.DimGray;
            labelPerformerHint.Location = new Point(6, 124);
            labelPerformerHint.Name = "labelPerformerHint";
            labelPerformerHint.Size = new Size(273, 15);
            labelPerformerHint.TabIndex = 4;
            labelPerformerHint.Text = "Tip: Enter 2 distinct genres separated by a comma.";
            //
            // panelCrew
            //
            panelCrew.Controls.Add(labelHourlyRate);
            panelCrew.Controls.Add(textBoxHourlyRate);
            panelCrew.Controls.Add(labelEmploymentType);
            panelCrew.Controls.Add(comboBoxEmploymentType);
            panelCrew.Controls.Add(labelWeeklyHours);
            panelCrew.Controls.Add(textBoxWeeklyHours);
            panelCrew.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            panelCrew.ForeColor = SystemColors.ControlText;
            panelCrew.Location = new Point(10, 24);
            panelCrew.Name = "panelCrew";
            panelCrew.Size = new Size(330, 176);
            panelCrew.TabIndex = 1;
            panelCrew.Visible = false;
            //
            // labelHourlyRate
            //
            labelHourlyRate.AutoSize = true;
            labelHourlyRate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelHourlyRate.ForeColor = SystemColors.HotTrack;
            labelHourlyRate.Location = new Point(6, 4);
            labelHourlyRate.Name = "labelHourlyRate";
            labelHourlyRate.Size = new Size(85, 17);
            labelHourlyRate.TabIndex = 0;
            labelHourlyRate.Text = "Hourly Rate";
            //
            // textBoxHourlyRate
            //
            textBoxHourlyRate.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxHourlyRate.Location = new Point(6, 23);
            textBoxHourlyRate.Name = "textBoxHourlyRate";
            textBoxHourlyRate.PlaceholderText = "e.g. 18.50";
            textBoxHourlyRate.Size = new Size(316, 25);
            textBoxHourlyRate.TabIndex = 1;
            //
            // labelEmploymentType
            //
            labelEmploymentType.AutoSize = true;
            labelEmploymentType.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelEmploymentType.ForeColor = SystemColors.HotTrack;
            labelEmploymentType.Location = new Point(6, 56);
            labelEmploymentType.Name = "labelEmploymentType";
            labelEmploymentType.Size = new Size(121, 17);
            labelEmploymentType.TabIndex = 2;
            labelEmploymentType.Text = "Employment Type";
            //
            // comboBoxEmploymentType
            //
            comboBoxEmploymentType.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxEmploymentType.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBoxEmploymentType.FormattingEnabled = true;
            comboBoxEmploymentType.Location = new Point(6, 75);
            comboBoxEmploymentType.Name = "comboBoxEmploymentType";
            comboBoxEmploymentType.Size = new Size(316, 25);
            comboBoxEmploymentType.TabIndex = 3;
            //
            // labelWeeklyHours
            //
            labelWeeklyHours.AutoSize = true;
            labelWeeklyHours.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelWeeklyHours.ForeColor = SystemColors.HotTrack;
            labelWeeklyHours.Location = new Point(6, 110);
            labelWeeklyHours.Name = "labelWeeklyHours";
            labelWeeklyHours.Size = new Size(292, 15);
            labelWeeklyHours.TabIndex = 4;
            labelWeeklyHours.Text = "Weekly Hours (FullTime 25-40, PartTime 1-24)";
            //
            // textBoxWeeklyHours
            //
            textBoxWeeklyHours.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxWeeklyHours.Location = new Point(6, 129);
            textBoxWeeklyHours.Name = "textBoxWeeklyHours";
            textBoxWeeklyHours.PlaceholderText = "e.g. 38";
            textBoxWeeklyHours.Size = new Size(316, 25);
            textBoxWeeklyHours.TabIndex = 5;
            //
            // panelVendor
            //
            panelVendor.Controls.Add(labelBusinessName);
            panelVendor.Controls.Add(textBoxBusinessName);
            panelVendor.Controls.Add(labelCategories);
            panelVendor.Controls.Add(textBoxCategories);
            panelVendor.Controls.Add(labelVendorHint);
            panelVendor.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            panelVendor.ForeColor = SystemColors.ControlText;
            panelVendor.Location = new Point(10, 24);
            panelVendor.Name = "panelVendor";
            panelVendor.Size = new Size(330, 176);
            panelVendor.TabIndex = 2;
            panelVendor.Visible = false;
            //
            // labelBusinessName
            //
            labelBusinessName.AutoSize = true;
            labelBusinessName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelBusinessName.ForeColor = SystemColors.HotTrack;
            labelBusinessName.Location = new Point(6, 8);
            labelBusinessName.Name = "labelBusinessName";
            labelBusinessName.Size = new Size(146, 17);
            labelBusinessName.TabIndex = 0;
            labelBusinessName.Text = "Business / Stall Name";
            //
            // textBoxBusinessName
            //
            textBoxBusinessName.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxBusinessName.Location = new Point(6, 28);
            textBoxBusinessName.Name = "textBoxBusinessName";
            textBoxBusinessName.PlaceholderText = "e.g. Pho Corner";
            textBoxBusinessName.Size = new Size(316, 25);
            textBoxBusinessName.TabIndex = 1;
            //
            // labelCategories
            //
            labelCategories.AutoSize = true;
            labelCategories.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelCategories.ForeColor = SystemColors.HotTrack;
            labelCategories.Location = new Point(6, 68);
            labelCategories.Name = "labelCategories";
            labelCategories.Size = new Size(298, 15);
            labelCategories.TabIndex = 2;
            labelCategories.Text = "Product Categories (exactly 3, comma-separated)";
            //
            // textBoxCategories
            //
            textBoxCategories.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxCategories.Location = new Point(6, 88);
            textBoxCategories.Name = "textBoxCategories";
            textBoxCategories.PlaceholderText = "e.g. Street Food, Drinks, Desserts";
            textBoxCategories.Size = new Size(316, 25);
            textBoxCategories.TabIndex = 3;
            //
            // labelVendorHint
            //
            labelVendorHint.AutoSize = true;
            labelVendorHint.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic, GraphicsUnit.Point, 0);
            labelVendorHint.ForeColor = Color.DimGray;
            labelVendorHint.Location = new Point(6, 124);
            labelVendorHint.Name = "labelVendorHint";
            labelVendorHint.Size = new Size(291, 15);
            labelVendorHint.TabIndex = 4;
            labelVendorHint.Text = "Tip: Enter 3 distinct categories separated by commas.";
            //
            // buttonAdd
            //
            buttonAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonAdd.ForeColor = SystemColors.HotTrack;
            buttonAdd.Location = new Point(24, 544);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(82, 38);
            buttonAdd.TabIndex = 11;
            buttonAdd.Text = "Add";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            //
            // buttonUpdate
            //
            buttonUpdate.Enabled = false;
            buttonUpdate.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonUpdate.ForeColor = Color.SeaGreen;
            buttonUpdate.Location = new Point(113, 544);
            buttonUpdate.Name = "buttonUpdate";
            buttonUpdate.Size = new Size(82, 38);
            buttonUpdate.TabIndex = 12;
            buttonUpdate.Text = "Update";
            buttonUpdate.UseVisualStyleBackColor = true;
            buttonUpdate.Click += buttonUpdate_Click;
            //
            // buttonDelete
            //
            buttonDelete.Enabled = false;
            buttonDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonDelete.ForeColor = Color.Firebrick;
            buttonDelete.Location = new Point(202, 544);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(82, 38);
            buttonDelete.TabIndex = 13;
            buttonDelete.Text = "Delete";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += buttonDelete_Click;
            //
            // buttonClear
            //
            buttonClear.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonClear.Location = new Point(291, 544);
            buttonClear.Name = "buttonClear";
            buttonClear.Size = new Size(83, 38);
            buttonClear.TabIndex = 14;
            buttonClear.Text = "Clear";
            buttonClear.UseVisualStyleBackColor = true;
            buttonClear.Click += buttonClear_Click;
            //
            // buttonCostReport
            //
            buttonCostReport.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonCostReport.ForeColor = SystemColors.HotTrack;
            buttonCostReport.Location = new Point(24, 602);
            buttonCostReport.Name = "buttonCostReport";
            buttonCostReport.Size = new Size(170, 38);
            buttonCostReport.TabIndex = 15;
            buttonCostReport.Text = "Cost Report...";
            buttonCostReport.UseVisualStyleBackColor = true;
            buttonCostReport.Click += buttonCostReport_Click;
            //
            // buttonExportCsv
            //
            buttonExportCsv.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonExportCsv.Location = new Point(204, 602);
            buttonExportCsv.Name = "buttonExportCsv";
            buttonExportCsv.Size = new Size(170, 38);
            buttonExportCsv.TabIndex = 16;
            buttonExportCsv.Text = "Export CSV...";
            buttonExportCsv.UseVisualStyleBackColor = true;
            buttonExportCsv.Click += buttonExportCsv_Click;
            //
            // labelPeopleList
            //
            labelPeopleList.AutoSize = true;
            labelPeopleList.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelPeopleList.ForeColor = SystemColors.MenuHighlight;
            labelPeopleList.Location = new Point(402, 18);
            labelPeopleList.Name = "labelPeopleList";
            labelPeopleList.Size = new Size(124, 30);
            labelPeopleList.TabIndex = 17;
            labelPeopleList.Text = "People List";
            //
            // labelFilterRole
            //
            labelFilterRole.AutoSize = true;
            labelFilterRole.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelFilterRole.ForeColor = SystemColors.HotTrack;
            labelFilterRole.Location = new Point(402, 66);
            labelFilterRole.Name = "labelFilterRole";
            labelFilterRole.Size = new Size(44, 17);
            labelFilterRole.TabIndex = 18;
            labelFilterRole.Text = "Filter:";
            //
            // comboBoxFilterRole
            //
            comboBoxFilterRole.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxFilterRole.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBoxFilterRole.FormattingEnabled = true;
            comboBoxFilterRole.Location = new Point(450, 62);
            comboBoxFilterRole.Name = "comboBoxFilterRole";
            comboBoxFilterRole.Size = new Size(130, 24);
            comboBoxFilterRole.TabIndex = 19;
            comboBoxFilterRole.SelectedIndexChanged += comboBoxFilterRole_SelectedIndexChanged;
            //
            // labelSearch
            //
            labelSearch.AutoSize = true;
            labelSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelSearch.ForeColor = SystemColors.HotTrack;
            labelSearch.Location = new Point(592, 66);
            labelSearch.Name = "labelSearch";
            labelSearch.Size = new Size(53, 17);
            labelSearch.TabIndex = 20;
            labelSearch.Text = "Search:";
            //
            // textBoxSearch
            //
            textBoxSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxSearch.Location = new Point(648, 62);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.PlaceholderText = "Search by name or email...";
            textBoxSearch.Size = new Size(324, 24);
            textBoxSearch.TabIndex = 21;
            textBoxSearch.KeyDown += textBoxSearch_KeyDown;
            //
            // buttonSearch
            //
            buttonSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSearch.ForeColor = SystemColors.HotTrack;
            buttonSearch.Location = new Point(982, 60);
            buttonSearch.Name = "buttonSearch";
            buttonSearch.Size = new Size(84, 29);
            buttonSearch.TabIndex = 22;
            buttonSearch.Text = "Search";
            buttonSearch.UseVisualStyleBackColor = true;
            buttonSearch.Click += buttonSearch_Click;
            //
            // buttonReset
            //
            buttonReset.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonReset.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonReset.Location = new Point(1072, 60);
            buttonReset.Name = "buttonReset";
            buttonReset.Size = new Size(84, 29);
            buttonReset.TabIndex = 23;
            buttonReset.Text = "Reset";
            buttonReset.UseVisualStyleBackColor = true;
            buttonReset.Click += buttonReset_Click;
            //
            // dataGridViewPeople
            //
            dataGridViewPeople.AllowUserToAddRows = false;
            dataGridViewPeople.AllowUserToDeleteRows = false;
            dataGridViewPeople.AllowUserToResizeRows = false;
            alternatingRowStyle.BackColor = Color.AliceBlue;
            dataGridViewPeople.AlternatingRowsDefaultCellStyle = alternatingRowStyle;
            dataGridViewPeople.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewPeople.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewPeople.BackgroundColor = Color.White;
            dataGridViewPeople.BorderStyle = BorderStyle.Fixed3D;
            headerCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerCellStyle.BackColor = Color.LightSteelBlue;
            headerCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            headerCellStyle.ForeColor = SystemColors.WindowText;
            headerCellStyle.SelectionBackColor = SystemColors.Highlight;
            headerCellStyle.SelectionForeColor = SystemColors.HighlightText;
            headerCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridViewPeople.ColumnHeadersDefaultCellStyle = headerCellStyle;
            dataGridViewPeople.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewPeople.EnableHeadersVisualStyles = false;
            dataGridViewPeople.Location = new Point(402, 102);
            dataGridViewPeople.MultiSelect = false;
            dataGridViewPeople.Name = "dataGridViewPeople";
            dataGridViewPeople.ReadOnly = true;
            dataGridViewPeople.RowHeadersVisible = false;
            dataGridViewPeople.RowTemplate.Height = 28;
            dataGridViewPeople.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewPeople.Size = new Size(754, 538);
            dataGridViewPeople.TabIndex = 24;
            dataGridViewPeople.CellClick += dataGridViewPeople_CellClick;
            //
            // labelStatus
            //
            labelStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            labelStatus.AutoSize = true;
            labelStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelStatus.ForeColor = Color.DimGray;
            labelStatus.Location = new Point(402, 656);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(45, 17);
            labelStatus.TabIndex = 25;
            labelStatus.Text = "Ready.";
            //
            // FormPerson
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1180, 700);
            Controls.Add(labelStatus);
            Controls.Add(dataGridViewPeople);
            Controls.Add(buttonReset);
            Controls.Add(buttonSearch);
            Controls.Add(textBoxSearch);
            Controls.Add(labelSearch);
            Controls.Add(comboBoxFilterRole);
            Controls.Add(labelFilterRole);
            Controls.Add(labelPeopleList);
            Controls.Add(buttonExportCsv);
            Controls.Add(buttonCostReport);
            Controls.Add(buttonClear);
            Controls.Add(buttonDelete);
            Controls.Add(buttonUpdate);
            Controls.Add(buttonAdd);
            Controls.Add(groupBoxRoleDetails);
            Controls.Add(comboBoxRole);
            Controls.Add(labelRole);
            Controls.Add(textBoxEmail);
            Controls.Add(labelEmail);
            Controls.Add(textBoxTelephone);
            Controls.Add(labelTelephone);
            Controls.Add(textBoxName);
            Controls.Add(labelName);
            Controls.Add(labelMode);
            Controls.Add(labelTitle);
            MinimumSize = new Size(1020, 640);
            Name = "FormPerson";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Festival Operations — People Management";
            Load += FormPerson_Load;
            groupBoxRoleDetails.ResumeLayout(false);
            panelPerformer.ResumeLayout(false);
            panelPerformer.PerformLayout();
            panelCrew.ResumeLayout(false);
            panelCrew.PerformLayout();
            panelVendor.ResumeLayout(false);
            panelVendor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPeople).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private Label labelMode;
        private Label labelName;
        private TextBox textBoxName;
        private Label labelTelephone;
        private TextBox textBoxTelephone;
        private Label labelEmail;
        private TextBox textBoxEmail;
        private Label labelRole;
        private ComboBox comboBoxRole;
        private GroupBox groupBoxRoleDetails;
        private Panel panelPerformer;
        private Label labelFee;
        private TextBox textBoxFee;
        private Label labelGenres;
        private TextBox textBoxGenres;
        private Label labelPerformerHint;
        private Panel panelCrew;
        private Label labelHourlyRate;
        private TextBox textBoxHourlyRate;
        private Label labelEmploymentType;
        private ComboBox comboBoxEmploymentType;
        private Label labelWeeklyHours;
        private TextBox textBoxWeeklyHours;
        private Panel panelVendor;
        private Label labelBusinessName;
        private TextBox textBoxBusinessName;
        private Label labelCategories;
        private TextBox textBoxCategories;
        private Label labelVendorHint;
        private Button buttonAdd;
        private Button buttonUpdate;
        private Button buttonDelete;
        private Button buttonClear;
        private Button buttonCostReport;
        private Button buttonExportCsv;
        private Label labelPeopleList;
        private Label labelFilterRole;
        private ComboBox comboBoxFilterRole;
        private Label labelSearch;
        private TextBox textBoxSearch;
        private Button buttonSearch;
        private Button buttonReset;
        private DataGridView dataGridViewPeople;
        private Label labelStatus;
    }
}
