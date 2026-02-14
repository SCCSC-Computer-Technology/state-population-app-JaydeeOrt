namespace JOrtizLab3
{
    partial class DetailsForm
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label lblstate_ID;
            System.Windows.Forms.Label statesLabel;
            System.Windows.Forms.Label capitalLabel;
            System.Windows.Forms.Label largest_Three_CitiesLabel;
            System.Windows.Forms.Label birdLabel;
            System.Windows.Forms.Label flowerLabel;
            System.Windows.Forms.Label populationLabel;
            System.Windows.Forms.Label flag_DescriptionLabel;
            System.Windows.Forms.Label median_IncomeLabel;
            System.Windows.Forms.Label percent_of_Tech_JobsLabel;
            this.lab3StateDatabaseDataSet = new JOrtizLab3.Lab3StateDatabaseDataSet();
            this.statesTableBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.statesTableTableAdapter = new JOrtizLab3.Lab3StateDatabaseDataSetTableAdapters.StatesTableTableAdapter();
            this.tableAdapterManager = new JOrtizLab3.Lab3StateDatabaseDataSetTableAdapters.TableAdapterManager();
            this.rchTxtBoxInfo = new System.Windows.Forms.RichTextBox();
            this.btnExit = new System.Windows.Forms.Button();
            this.state_IDTextBox = new System.Windows.Forms.TextBox();
            this.statesTextBox = new System.Windows.Forms.TextBox();
            this.capitalTextBox = new System.Windows.Forms.TextBox();
            this.largest_Three_CitiesTextBox = new System.Windows.Forms.TextBox();
            this.birdTextBox = new System.Windows.Forms.TextBox();
            this.flowerTextBox = new System.Windows.Forms.TextBox();
            this.populationTextBox = new System.Windows.Forms.TextBox();
            this.flag_DescriptionTextBox = new System.Windows.Forms.TextBox();
            this.median_IncomeTextBox = new System.Windows.Forms.TextBox();
            this.percent_of_Tech_JobsTextBox = new System.Windows.Forms.TextBox();
            this.btnFlip = new System.Windows.Forms.Button();
            this.pnlFlip = new System.Windows.Forms.Panel();
            this.tTipDetails = new System.Windows.Forms.ToolTip(this.components);
            lblstate_ID = new System.Windows.Forms.Label();
            statesLabel = new System.Windows.Forms.Label();
            capitalLabel = new System.Windows.Forms.Label();
            largest_Three_CitiesLabel = new System.Windows.Forms.Label();
            birdLabel = new System.Windows.Forms.Label();
            flowerLabel = new System.Windows.Forms.Label();
            populationLabel = new System.Windows.Forms.Label();
            flag_DescriptionLabel = new System.Windows.Forms.Label();
            median_IncomeLabel = new System.Windows.Forms.Label();
            percent_of_Tech_JobsLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.lab3StateDatabaseDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.statesTableBindingSource)).BeginInit();
            this.pnlFlip.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblstate_ID
            // 
            lblstate_ID.AutoSize = true;
            lblstate_ID.Location = new System.Drawing.Point(11, 6);
            lblstate_ID.Name = "lblstate_ID";
            lblstate_ID.Size = new System.Drawing.Size(49, 13);
            lblstate_ID.TabIndex = 22;
            lblstate_ID.Text = "State ID:";
            // 
            // statesLabel
            // 
            statesLabel.AutoSize = true;
            statesLabel.Location = new System.Drawing.Point(11, 32);
            statesLabel.Name = "statesLabel";
            statesLabel.Size = new System.Drawing.Size(40, 13);
            statesLabel.TabIndex = 24;
            statesLabel.Text = "States:";
            // 
            // capitalLabel
            // 
            capitalLabel.AutoSize = true;
            capitalLabel.Location = new System.Drawing.Point(11, 58);
            capitalLabel.Name = "capitalLabel";
            capitalLabel.Size = new System.Drawing.Size(42, 13);
            capitalLabel.TabIndex = 26;
            capitalLabel.Text = "Capital:";
            // 
            // largest_Three_CitiesLabel
            // 
            largest_Three_CitiesLabel.AutoSize = true;
            largest_Three_CitiesLabel.Location = new System.Drawing.Point(11, 84);
            largest_Three_CitiesLabel.Name = "largest_Three_CitiesLabel";
            largest_Three_CitiesLabel.Size = new System.Drawing.Size(104, 13);
            largest_Three_CitiesLabel.TabIndex = 28;
            largest_Three_CitiesLabel.Text = "Largest Three Cities:";
            // 
            // birdLabel
            // 
            birdLabel.AutoSize = true;
            birdLabel.Location = new System.Drawing.Point(11, 110);
            birdLabel.Name = "birdLabel";
            birdLabel.Size = new System.Drawing.Size(28, 13);
            birdLabel.TabIndex = 30;
            birdLabel.Text = "Bird:";
            // 
            // flowerLabel
            // 
            flowerLabel.AutoSize = true;
            flowerLabel.Location = new System.Drawing.Point(253, 10);
            flowerLabel.Name = "flowerLabel";
            flowerLabel.Size = new System.Drawing.Size(41, 13);
            flowerLabel.TabIndex = 32;
            flowerLabel.Text = "Flower:";
            // 
            // populationLabel
            // 
            populationLabel.AutoSize = true;
            populationLabel.Location = new System.Drawing.Point(253, 36);
            populationLabel.Name = "populationLabel";
            populationLabel.Size = new System.Drawing.Size(60, 13);
            populationLabel.TabIndex = 34;
            populationLabel.Text = "Population:";
            // 
            // flag_DescriptionLabel
            // 
            flag_DescriptionLabel.AutoSize = true;
            flag_DescriptionLabel.Location = new System.Drawing.Point(253, 62);
            flag_DescriptionLabel.Name = "flag_DescriptionLabel";
            flag_DescriptionLabel.Size = new System.Drawing.Size(86, 13);
            flag_DescriptionLabel.TabIndex = 36;
            flag_DescriptionLabel.Text = "Flag Description:";
            // 
            // median_IncomeLabel
            // 
            median_IncomeLabel.AutoSize = true;
            median_IncomeLabel.Location = new System.Drawing.Point(253, 88);
            median_IncomeLabel.Name = "median_IncomeLabel";
            median_IncomeLabel.Size = new System.Drawing.Size(83, 13);
            median_IncomeLabel.TabIndex = 38;
            median_IncomeLabel.Text = "Median Income:";
            // 
            // percent_of_Tech_JobsLabel
            // 
            percent_of_Tech_JobsLabel.AutoSize = true;
            percent_of_Tech_JobsLabel.Location = new System.Drawing.Point(253, 114);
            percent_of_Tech_JobsLabel.Name = "percent_of_Tech_JobsLabel";
            percent_of_Tech_JobsLabel.Size = new System.Drawing.Size(112, 13);
            percent_of_Tech_JobsLabel.TabIndex = 40;
            percent_of_Tech_JobsLabel.Text = "Percent of Tech Jobs:";
            // 
            // lab3StateDatabaseDataSet
            // 
            this.lab3StateDatabaseDataSet.DataSetName = "Lab3StateDatabaseDataSet";
            this.lab3StateDatabaseDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // statesTableBindingSource
            // 
            this.statesTableBindingSource.DataMember = "StatesTable";
            this.statesTableBindingSource.DataSource = this.lab3StateDatabaseDataSet;
            // 
            // statesTableTableAdapter
            // 
            this.statesTableTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.StatesTableTableAdapter = this.statesTableTableAdapter;
            this.tableAdapterManager.UpdateOrder = JOrtizLab3.Lab3StateDatabaseDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // rchTxtBoxInfo
            // 
            this.rchTxtBoxInfo.Location = new System.Drawing.Point(12, 12);
            this.rchTxtBoxInfo.Name = "rchTxtBoxInfo";
            this.rchTxtBoxInfo.Size = new System.Drawing.Size(479, 145);
            this.rchTxtBoxInfo.TabIndex = 21;
            this.rchTxtBoxInfo.Text = "";
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(101, 182);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(79, 33);
            this.btnExit.TabIndex = 22;
            this.btnExit.Text = "Exit";
            this.tTipDetails.SetToolTip(this.btnExit, "Exits detailed view and returns to previous page");
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // state_IDTextBox
            // 
            this.state_IDTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.statesTableBindingSource, "State ID", true));
            this.state_IDTextBox.Location = new System.Drawing.Point(129, 3);
            this.state_IDTextBox.Name = "state_IDTextBox";
            this.state_IDTextBox.Size = new System.Drawing.Size(100, 20);
            this.state_IDTextBox.TabIndex = 23;
            // 
            // statesTextBox
            // 
            this.statesTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.statesTableBindingSource, "States", true));
            this.statesTextBox.Location = new System.Drawing.Point(129, 29);
            this.statesTextBox.Name = "statesTextBox";
            this.statesTextBox.Size = new System.Drawing.Size(100, 20);
            this.statesTextBox.TabIndex = 25;
            // 
            // capitalTextBox
            // 
            this.capitalTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.statesTableBindingSource, "Capital", true));
            this.capitalTextBox.Location = new System.Drawing.Point(129, 55);
            this.capitalTextBox.Name = "capitalTextBox";
            this.capitalTextBox.Size = new System.Drawing.Size(100, 20);
            this.capitalTextBox.TabIndex = 27;
            // 
            // largest_Three_CitiesTextBox
            // 
            this.largest_Three_CitiesTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.statesTableBindingSource, "Largest Three Cities", true));
            this.largest_Three_CitiesTextBox.Location = new System.Drawing.Point(129, 81);
            this.largest_Three_CitiesTextBox.Name = "largest_Three_CitiesTextBox";
            this.largest_Three_CitiesTextBox.Size = new System.Drawing.Size(100, 20);
            this.largest_Three_CitiesTextBox.TabIndex = 29;
            // 
            // birdTextBox
            // 
            this.birdTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.statesTableBindingSource, "Bird", true));
            this.birdTextBox.Location = new System.Drawing.Point(129, 107);
            this.birdTextBox.Name = "birdTextBox";
            this.birdTextBox.Size = new System.Drawing.Size(100, 20);
            this.birdTextBox.TabIndex = 31;
            // 
            // flowerTextBox
            // 
            this.flowerTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.statesTableBindingSource, "Flower", true));
            this.flowerTextBox.Location = new System.Drawing.Point(371, 7);
            this.flowerTextBox.Name = "flowerTextBox";
            this.flowerTextBox.Size = new System.Drawing.Size(100, 20);
            this.flowerTextBox.TabIndex = 33;
            // 
            // populationTextBox
            // 
            this.populationTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.statesTableBindingSource, "Population", true));
            this.populationTextBox.Location = new System.Drawing.Point(371, 33);
            this.populationTextBox.Name = "populationTextBox";
            this.populationTextBox.Size = new System.Drawing.Size(100, 20);
            this.populationTextBox.TabIndex = 35;
            // 
            // flag_DescriptionTextBox
            // 
            this.flag_DescriptionTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.statesTableBindingSource, "Flag Description", true));
            this.flag_DescriptionTextBox.Location = new System.Drawing.Point(371, 59);
            this.flag_DescriptionTextBox.Name = "flag_DescriptionTextBox";
            this.flag_DescriptionTextBox.Size = new System.Drawing.Size(100, 20);
            this.flag_DescriptionTextBox.TabIndex = 37;
            // 
            // median_IncomeTextBox
            // 
            this.median_IncomeTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.statesTableBindingSource, "Median Income", true));
            this.median_IncomeTextBox.Location = new System.Drawing.Point(371, 85);
            this.median_IncomeTextBox.Name = "median_IncomeTextBox";
            this.median_IncomeTextBox.Size = new System.Drawing.Size(100, 20);
            this.median_IncomeTextBox.TabIndex = 39;
            // 
            // percent_of_Tech_JobsTextBox
            // 
            this.percent_of_Tech_JobsTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.statesTableBindingSource, "Percent of Tech Jobs", true));
            this.percent_of_Tech_JobsTextBox.Location = new System.Drawing.Point(371, 111);
            this.percent_of_Tech_JobsTextBox.Name = "percent_of_Tech_JobsTextBox";
            this.percent_of_Tech_JobsTextBox.Size = new System.Drawing.Size(100, 20);
            this.percent_of_Tech_JobsTextBox.TabIndex = 41;
            // 
            // btnFlip
            // 
            this.btnFlip.Location = new System.Drawing.Point(16, 182);
            this.btnFlip.Name = "btnFlip";
            this.btnFlip.Size = new System.Drawing.Size(79, 33);
            this.btnFlip.TabIndex = 42;
            this.btnFlip.Text = "Change View";
            this.tTipDetails.SetToolTip(this.btnFlip, "Switches to alternate View of information");
            this.btnFlip.UseVisualStyleBackColor = true;
            this.btnFlip.Click += new System.EventHandler(this.btnFlip_Click);
            // 
            // pnlFlip
            // 
            this.pnlFlip.Controls.Add(lblstate_ID);
            this.pnlFlip.Controls.Add(this.percent_of_Tech_JobsTextBox);
            this.pnlFlip.Controls.Add(percent_of_Tech_JobsLabel);
            this.pnlFlip.Controls.Add(this.state_IDTextBox);
            this.pnlFlip.Controls.Add(this.median_IncomeTextBox);
            this.pnlFlip.Controls.Add(statesLabel);
            this.pnlFlip.Controls.Add(median_IncomeLabel);
            this.pnlFlip.Controls.Add(this.statesTextBox);
            this.pnlFlip.Controls.Add(this.flag_DescriptionTextBox);
            this.pnlFlip.Controls.Add(capitalLabel);
            this.pnlFlip.Controls.Add(flag_DescriptionLabel);
            this.pnlFlip.Controls.Add(this.capitalTextBox);
            this.pnlFlip.Controls.Add(this.populationTextBox);
            this.pnlFlip.Controls.Add(largest_Three_CitiesLabel);
            this.pnlFlip.Controls.Add(populationLabel);
            this.pnlFlip.Controls.Add(this.largest_Three_CitiesTextBox);
            this.pnlFlip.Controls.Add(this.flowerTextBox);
            this.pnlFlip.Controls.Add(birdLabel);
            this.pnlFlip.Controls.Add(flowerLabel);
            this.pnlFlip.Controls.Add(this.birdTextBox);
            this.pnlFlip.Location = new System.Drawing.Point(12, 12);
            this.pnlFlip.Name = "pnlFlip";
            this.pnlFlip.Size = new System.Drawing.Size(479, 146);
            this.pnlFlip.TabIndex = 43;
            this.pnlFlip.Visible = false;
            // 
            // DetailsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(505, 227);
            this.Controls.Add(this.pnlFlip);
            this.Controls.Add(this.btnFlip);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.rchTxtBoxInfo);
            this.Name = "DetailsForm";
            this.Text = "DetailsForm";
            this.Load += new System.EventHandler(this.DetailsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.lab3StateDatabaseDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.statesTableBindingSource)).EndInit();
            this.pnlFlip.ResumeLayout(false);
            this.pnlFlip.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Lab3StateDatabaseDataSet lab3StateDatabaseDataSet;
        private System.Windows.Forms.BindingSource statesTableBindingSource;
        private Lab3StateDatabaseDataSetTableAdapters.StatesTableTableAdapter statesTableTableAdapter;
        private Lab3StateDatabaseDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.RichTextBox rchTxtBoxInfo;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.TextBox state_IDTextBox;
        private System.Windows.Forms.TextBox statesTextBox;
        private System.Windows.Forms.TextBox capitalTextBox;
        private System.Windows.Forms.TextBox largest_Three_CitiesTextBox;
        private System.Windows.Forms.TextBox birdTextBox;
        private System.Windows.Forms.TextBox flowerTextBox;
        private System.Windows.Forms.TextBox populationTextBox;
        private System.Windows.Forms.TextBox flag_DescriptionTextBox;
        private System.Windows.Forms.TextBox median_IncomeTextBox;
        private System.Windows.Forms.TextBox percent_of_Tech_JobsTextBox;
        private System.Windows.Forms.Button btnFlip;
        private System.Windows.Forms.Panel pnlFlip;
        private System.Windows.Forms.ToolTip tTipDetails;
    }
}