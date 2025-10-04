namespace ISYS325_Assignment_2
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblMakeNModel = new System.Windows.Forms.Label();
            this.lstMakeNModel = new System.Windows.Forms.ListBox();
            this.btnPurchase = new System.Windows.Forms.Button();
            this.lblYear = new System.Windows.Forms.Label();
            this.txtYear = new System.Windows.Forms.TextBox();
            this.grpColors = new System.Windows.Forms.GroupBox();
            this.radRed = new System.Windows.Forms.RadioButton();
            this.radBlue = new System.Windows.Forms.RadioButton();
            this.radBlack = new System.Windows.Forms.RadioButton();
            this.radWhite = new System.Windows.Forms.RadioButton();
            this.grpFeatures = new System.Windows.Forms.GroupBox();
            this.chkAirCondition = new System.Windows.Forms.CheckBox();
            this.chkPowerWindows = new System.Windows.Forms.CheckBox();
            this.chkSyrius = new System.Windows.Forms.CheckBox();
            this.chkLaneAssist = new System.Windows.Forms.CheckBox();
            this.lblSummary = new System.Windows.Forms.Label();
            this.grpColors.SuspendLayout();
            this.grpFeatures.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblMakeNModel
            // 
            this.lblMakeNModel.AutoSize = true;
            this.lblMakeNModel.Location = new System.Drawing.Point(48, 68);
            this.lblMakeNModel.Name = "lblMakeNModel";
            this.lblMakeNModel.Size = new System.Drawing.Size(87, 13);
            this.lblMakeNModel.TabIndex = 0;
            this.lblMakeNModel.Text = "&Make and Model";
            // 
            // lstMakeNModel
            // 
            this.lstMakeNModel.FormattingEnabled = true;
            this.lstMakeNModel.Items.AddRange(new object[] {
            "Chevy Silverado",
            "Ford F150",
            "Toyota Yaris",
            "Honda Element"});
            this.lstMakeNModel.Location = new System.Drawing.Point(51, 93);
            this.lstMakeNModel.Name = "lstMakeNModel";
            this.lstMakeNModel.Size = new System.Drawing.Size(120, 95);
            this.lstMakeNModel.TabIndex = 1;
            this.lstMakeNModel.SelectedIndexChanged += new System.EventHandler(this.lstMakeNModel_SelectedIndexChanged);
            // 
            // btnPurchase
            // 
            this.btnPurchase.Location = new System.Drawing.Point(60, 350);
            this.btnPurchase.Name = "btnPurchase";
            this.btnPurchase.Size = new System.Drawing.Size(75, 23);
            this.btnPurchase.TabIndex = 2;
            this.btnPurchase.Text = "&Purchase";
            this.btnPurchase.UseVisualStyleBackColor = true;
            this.btnPurchase.Click += new System.EventHandler(this.btnPurchase_Click);
            // 
            // lblYear
            // 
            this.lblYear.AutoSize = true;
            this.lblYear.Location = new System.Drawing.Point(228, 68);
            this.lblYear.Name = "lblYear";
            this.lblYear.Size = new System.Drawing.Size(29, 13);
            this.lblYear.TabIndex = 3;
            this.lblYear.Text = "&Year";
            // 
            // txtYear
            // 
            this.txtYear.Location = new System.Drawing.Point(231, 93);
            this.txtYear.Name = "txtYear";
            this.txtYear.Size = new System.Drawing.Size(100, 20);
            this.txtYear.TabIndex = 4;
            this.txtYear.TextChanged += new System.EventHandler(this.txtYear_TextChanged);
            // 
            // grpColors
            // 
            this.grpColors.Controls.Add(this.radWhite);
            this.grpColors.Controls.Add(this.radBlack);
            this.grpColors.Controls.Add(this.radBlue);
            this.grpColors.Controls.Add(this.radRed);
            this.grpColors.Location = new System.Drawing.Point(400, 68);
            this.grpColors.Name = "grpColors";
            this.grpColors.Size = new System.Drawing.Size(129, 153);
            this.grpColors.TabIndex = 5;
            this.grpColors.TabStop = false;
            this.grpColors.Text = "&Colors";
            // 
            // radRed
            // 
            this.radRed.AutoSize = true;
            this.radRed.Checked = true;
            this.radRed.Location = new System.Drawing.Point(6, 25);
            this.radRed.Name = "radRed";
            this.radRed.Size = new System.Drawing.Size(45, 17);
            this.radRed.TabIndex = 0;
            this.radRed.TabStop = true;
            this.radRed.Text = "Red";
            this.radRed.UseVisualStyleBackColor = true;
            this.radRed.CheckedChanged += new System.EventHandler(this.radRed_CheckedChanged);
            // 
            // radBlue
            // 
            this.radBlue.AutoSize = true;
            this.radBlue.Location = new System.Drawing.Point(6, 48);
            this.radBlue.Name = "radBlue";
            this.radBlue.Size = new System.Drawing.Size(46, 17);
            this.radBlue.TabIndex = 1;
            this.radBlue.TabStop = true;
            this.radBlue.Text = "Blue";
            this.radBlue.UseVisualStyleBackColor = true;
            this.radBlue.CheckedChanged += new System.EventHandler(this.radBlue_CheckedChanged);
            // 
            // radBlack
            // 
            this.radBlack.AutoSize = true;
            this.radBlack.Location = new System.Drawing.Point(6, 71);
            this.radBlack.Name = "radBlack";
            this.radBlack.Size = new System.Drawing.Size(52, 17);
            this.radBlack.TabIndex = 2;
            this.radBlack.TabStop = true;
            this.radBlack.Text = "Black";
            this.radBlack.UseVisualStyleBackColor = true;
            this.radBlack.CheckedChanged += new System.EventHandler(this.radBlack_CheckedChanged);
            // 
            // radWhite
            // 
            this.radWhite.AutoSize = true;
            this.radWhite.Location = new System.Drawing.Point(6, 94);
            this.radWhite.Name = "radWhite";
            this.radWhite.Size = new System.Drawing.Size(53, 17);
            this.radWhite.TabIndex = 3;
            this.radWhite.TabStop = true;
            this.radWhite.Text = "White";
            this.radWhite.UseVisualStyleBackColor = true;
            this.radWhite.CheckedChanged += new System.EventHandler(this.radWhite_CheckedChanged);
            // 
            // grpFeatures
            // 
            this.grpFeatures.Controls.Add(this.chkLaneAssist);
            this.grpFeatures.Controls.Add(this.chkSyrius);
            this.grpFeatures.Controls.Add(this.chkPowerWindows);
            this.grpFeatures.Controls.Add(this.chkAirCondition);
            this.grpFeatures.Location = new System.Drawing.Point(587, 68);
            this.grpFeatures.Name = "grpFeatures";
            this.grpFeatures.Size = new System.Drawing.Size(200, 153);
            this.grpFeatures.TabIndex = 6;
            this.grpFeatures.TabStop = false;
            this.grpFeatures.Text = "&Features";
            // 
            // chkAirCondition
            // 
            this.chkAirCondition.AutoSize = true;
            this.chkAirCondition.Location = new System.Drawing.Point(6, 25);
            this.chkAirCondition.Name = "chkAirCondition";
            this.chkAirCondition.Size = new System.Drawing.Size(99, 17);
            this.chkAirCondition.TabIndex = 0;
            this.chkAirCondition.Text = "Air Conditioning";
            this.chkAirCondition.UseVisualStyleBackColor = true;
            this.chkAirCondition.CheckedChanged += new System.EventHandler(this.chkAirCondition_CheckedChanged);
            // 
            // chkPowerWindows
            // 
            this.chkPowerWindows.AutoSize = true;
            this.chkPowerWindows.Location = new System.Drawing.Point(6, 48);
            this.chkPowerWindows.Name = "chkPowerWindows";
            this.chkPowerWindows.Size = new System.Drawing.Size(103, 17);
            this.chkPowerWindows.TabIndex = 1;
            this.chkPowerWindows.Text = "Power Windows";
            this.chkPowerWindows.UseVisualStyleBackColor = true;
            this.chkPowerWindows.CheckedChanged += new System.EventHandler(this.chkPowerWindows_CheckedChanged);
            // 
            // chkSyrius
            // 
            this.chkSyrius.AutoSize = true;
            this.chkSyrius.Location = new System.Drawing.Point(6, 71);
            this.chkSyrius.Name = "chkSyrius";
            this.chkSyrius.Size = new System.Drawing.Size(85, 17);
            this.chkSyrius.TabIndex = 2;
            this.chkSyrius.Text = "Syrius Radio";
            this.chkSyrius.UseVisualStyleBackColor = true;
            this.chkSyrius.CheckedChanged += new System.EventHandler(this.chkSyrius_CheckedChanged);
            // 
            // chkLaneAssist
            // 
            this.chkLaneAssist.AutoSize = true;
            this.chkLaneAssist.Location = new System.Drawing.Point(6, 94);
            this.chkLaneAssist.Name = "chkLaneAssist";
            this.chkLaneAssist.Size = new System.Drawing.Size(80, 17);
            this.chkLaneAssist.TabIndex = 3;
            this.chkLaneAssist.Text = "Lane Assist";
            this.chkLaneAssist.UseVisualStyleBackColor = true;
            this.chkLaneAssist.CheckedChanged += new System.EventHandler(this.chkLaneAssist_CheckedChanged);
            // 
            // lblSummary
            // 
            this.lblSummary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblSummary.Location = new System.Drawing.Point(231, 347);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(556, 78);
            this.lblSummary.TabIndex = 7;
            this.lblSummary.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(892, 450);
            this.Controls.Add(this.lblSummary);
            this.Controls.Add(this.grpFeatures);
            this.Controls.Add(this.grpColors);
            this.Controls.Add(this.txtYear);
            this.Controls.Add(this.lblYear);
            this.Controls.Add(this.btnPurchase);
            this.Controls.Add(this.lstMakeNModel);
            this.Controls.Add(this.lblMakeNModel);
            this.Name = "MainForm";
            this.Text = "Assignment2";
            this.grpColors.ResumeLayout(false);
            this.grpColors.PerformLayout();
            this.grpFeatures.ResumeLayout(false);
            this.grpFeatures.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblMakeNModel;
        private System.Windows.Forms.ListBox lstMakeNModel;
        private System.Windows.Forms.Button btnPurchase;
        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.TextBox txtYear;
        private System.Windows.Forms.GroupBox grpColors;
        private System.Windows.Forms.RadioButton radWhite;
        private System.Windows.Forms.RadioButton radBlack;
        private System.Windows.Forms.RadioButton radBlue;
        private System.Windows.Forms.RadioButton radRed;
        private System.Windows.Forms.GroupBox grpFeatures;
        private System.Windows.Forms.CheckBox chkLaneAssist;
        private System.Windows.Forms.CheckBox chkSyrius;
        private System.Windows.Forms.CheckBox chkPowerWindows;
        private System.Windows.Forms.CheckBox chkAirCondition;
        private System.Windows.Forms.Label lblSummary;
    }
}

