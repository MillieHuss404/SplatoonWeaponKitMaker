namespace SplatoonWeaponKitMaker
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            KitNameLabel = new Label();
            WeaponClassBox = new ComboBox();
            SubWeaponPictureBox = new PictureBox();
            MainWeaponPictureBox = new PictureBox();
            SpecialWeaponPictureBox = new PictureBox();
            WeaponSelectBox = new ComboBox();
            SubWeaponSelectionBox = new ComboBox();
            SpecialWeaponSelectionBox = new ComboBox();
            MainWeaponStatBox = new TextBox();
            SubWeaponStatBox = new TextBox();
            SpecialWeaponStatBox = new TextBox();
            CreateButton = new Button();
            KitNameTextBox = new TextBox();
            PointsPerSpecialLabel = new Label();
            PointsPerSpecialBox = new TextBox();
            ((System.ComponentModel.ISupportInitialize)SubWeaponPictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)MainWeaponPictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)SpecialWeaponPictureBox).BeginInit();
            SuspendLayout();
            // 
            // KitNameLabel
            // 
            KitNameLabel.AutoSize = true;
            KitNameLabel.Font = new Font("Segoe UI", 15F);
            KitNameLabel.Location = new Point(12, 18);
            KitNameLabel.Name = "KitNameLabel";
            KitNameLabel.Size = new Size(180, 28);
            KitNameLabel.TabIndex = 0;
            KitNameLabel.Text = "Weapon Kit Name: ";
            // 
            // WeaponClassBox
            // 
            WeaponClassBox.FormattingEnabled = true;
            WeaponClassBox.Location = new Point(70, 222);
            WeaponClassBox.Name = "WeaponClassBox";
            WeaponClassBox.Size = new Size(178, 23);
            WeaponClassBox.TabIndex = 1;
            WeaponClassBox.SelectedIndexChanged += WeaponClassBox_SelectedIndexChanged;
            // 
            // SubWeaponPictureBox
            // 
            SubWeaponPictureBox.Location = new Point(292, 65);
            SubWeaponPictureBox.Name = "SubWeaponPictureBox";
            SubWeaponPictureBox.Size = new Size(178, 151);
            SubWeaponPictureBox.TabIndex = 3;
            SubWeaponPictureBox.TabStop = false;
            // 
            // MainWeaponPictureBox
            // 
            MainWeaponPictureBox.Location = new Point(70, 65);
            MainWeaponPictureBox.Name = "MainWeaponPictureBox";
            MainWeaponPictureBox.Size = new Size(178, 151);
            MainWeaponPictureBox.TabIndex = 4;
            MainWeaponPictureBox.TabStop = false;
            // 
            // SpecialWeaponPictureBox
            // 
            SpecialWeaponPictureBox.Location = new Point(511, 65);
            SpecialWeaponPictureBox.Name = "SpecialWeaponPictureBox";
            SpecialWeaponPictureBox.Size = new Size(178, 151);
            SpecialWeaponPictureBox.TabIndex = 5;
            SpecialWeaponPictureBox.TabStop = false;
            // 
            // WeaponSelectBox
            // 
            WeaponSelectBox.FormattingEnabled = true;
            WeaponSelectBox.Location = new Point(70, 251);
            WeaponSelectBox.Name = "WeaponSelectBox";
            WeaponSelectBox.Size = new Size(178, 23);
            WeaponSelectBox.TabIndex = 6;
            // 
            // SubWeaponSelectionBox
            // 
            SubWeaponSelectionBox.FormattingEnabled = true;
            SubWeaponSelectionBox.Location = new Point(292, 222);
            SubWeaponSelectionBox.Name = "SubWeaponSelectionBox";
            SubWeaponSelectionBox.Size = new Size(178, 23);
            SubWeaponSelectionBox.TabIndex = 7;
            // 
            // SpecialWeaponSelectionBox
            // 
            SpecialWeaponSelectionBox.FormattingEnabled = true;
            SpecialWeaponSelectionBox.Location = new Point(511, 222);
            SpecialWeaponSelectionBox.Name = "SpecialWeaponSelectionBox";
            SpecialWeaponSelectionBox.Size = new Size(178, 23);
            SpecialWeaponSelectionBox.TabIndex = 8;
            // 
            // MainWeaponStatBox
            // 
            MainWeaponStatBox.Location = new Point(56, 289);
            MainWeaponStatBox.Multiline = true;
            MainWeaponStatBox.Name = "MainWeaponStatBox";
            MainWeaponStatBox.ScrollBars = ScrollBars.Vertical;
            MainWeaponStatBox.Size = new Size(208, 132);
            MainWeaponStatBox.TabIndex = 9;
            MainWeaponStatBox.TextChanged += MainWeaponStatBox_TextChanged;
            // 
            // SubWeaponStatBox
            // 
            SubWeaponStatBox.Location = new Point(279, 289);
            SubWeaponStatBox.Multiline = true;
            SubWeaponStatBox.Name = "SubWeaponStatBox";
            SubWeaponStatBox.ScrollBars = ScrollBars.Vertical;
            SubWeaponStatBox.Size = new Size(208, 132);
            SubWeaponStatBox.TabIndex = 10;
            // 
            // SpecialWeaponStatBox
            // 
            SpecialWeaponStatBox.Location = new Point(496, 289);
            SpecialWeaponStatBox.Multiline = true;
            SpecialWeaponStatBox.Name = "SpecialWeaponStatBox";
            SpecialWeaponStatBox.ScrollBars = ScrollBars.Vertical;
            SpecialWeaponStatBox.Size = new Size(208, 132);
            SpecialWeaponStatBox.TabIndex = 11;
            // 
            // CreateButton
            // 
            CreateButton.Font = new Font("Segoe UI", 15F);
            CreateButton.Location = new Point(727, 132);
            CreateButton.Name = "CreateButton";
            CreateButton.Size = new Size(37, 200);
            CreateButton.TabIndex = 12;
            CreateButton.Text = "CREATE";
            CreateButton.UseVisualStyleBackColor = true;
            CreateButton.Click += CreateButton_Click;
            // 
            // KitNameTextBox
            // 
            KitNameTextBox.Location = new Point(188, 23);
            KitNameTextBox.Name = "KitNameTextBox";
            KitNameTextBox.Size = new Size(183, 23);
            KitNameTextBox.TabIndex = 13;
            // 
            // PointsPerSpecialLabel
            // 
            PointsPerSpecialLabel.AutoSize = true;
            PointsPerSpecialLabel.Font = new Font("Segoe UI", 15F);
            PointsPerSpecialLabel.Location = new Point(432, 18);
            PointsPerSpecialLabel.Name = "PointsPerSpecialLabel";
            PointsPerSpecialLabel.Size = new Size(173, 28);
            PointsPerSpecialLabel.TabIndex = 14;
            PointsPerSpecialLabel.Text = "Points Per Special: ";
            // 
            // PointsPerSpecialBox
            // 
            PointsPerSpecialBox.Location = new Point(602, 23);
            PointsPerSpecialBox.Name = "PointsPerSpecialBox";
            PointsPerSpecialBox.Size = new Size(120, 23);
            PointsPerSpecialBox.TabIndex = 15;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(PointsPerSpecialBox);
            Controls.Add(PointsPerSpecialLabel);
            Controls.Add(KitNameTextBox);
            Controls.Add(CreateButton);
            Controls.Add(SpecialWeaponStatBox);
            Controls.Add(SubWeaponStatBox);
            Controls.Add(MainWeaponStatBox);
            Controls.Add(SpecialWeaponSelectionBox);
            Controls.Add(SubWeaponSelectionBox);
            Controls.Add(WeaponSelectBox);
            Controls.Add(SpecialWeaponPictureBox);
            Controls.Add(MainWeaponPictureBox);
            Controls.Add(SubWeaponPictureBox);
            Controls.Add(WeaponClassBox);
            Controls.Add(KitNameLabel);
            Name = "Form1";
            Text = "Splatoon Weapon Kit Maker";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)SubWeaponPictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)MainWeaponPictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)SpecialWeaponPictureBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label KitNameLabel;
        private ComboBox WeaponClassBox;
        private PictureBox SubWeaponPictureBox;
        private PictureBox MainWeaponPictureBox;
        private PictureBox SpecialWeaponPictureBox;
        private ComboBox WeaponSelectBox;
        private ComboBox SubWeaponSelectionBox;
        private ComboBox SpecialWeaponSelectionBox;
        private TextBox MainWeaponStatBox;
        private TextBox SubWeaponStatBox;
        private TextBox SpecialWeaponStatBox;
        private Button CreateButton;
        private TextBox KitNameTextBox;
        private Label PointsPerSpecialLabel;
        private TextBox PointsPerSpecialBox;
    }
}
