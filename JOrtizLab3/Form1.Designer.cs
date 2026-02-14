namespace JOrtizLab3
{
    partial class Form1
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
            System.Windows.Forms.Label state_IDLabel;
            System.Windows.Forms.Label statesLabel;
            System.Windows.Forms.Label capitalLabel;
            System.Windows.Forms.Label largest_Three_CitiesLabel;
            System.Windows.Forms.Label birdLabel;
            System.Windows.Forms.Label flowerLabel;
            System.Windows.Forms.Label populationLabel;
            System.Windows.Forms.Label flag_DescriptionLabel;
            System.Windows.Forms.Label median_IncomeLabel;
            System.Windows.Forms.Label percent_of_Tech_JobsLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.btnExit = new System.Windows.Forms.Button();
            this.cmbBoxSort = new System.Windows.Forms.ComboBox();
            this.btnSortClear = new System.Windows.Forms.Button();
            this.cmbBoxStates = new System.Windows.Forms.ComboBox();
            this.btnDetails = new System.Windows.Forms.Button();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lab3StateDatabaseDataSet = new JOrtizLab3.Lab3StateDatabaseDataSet();
            this.statesTableBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.statesTableTableAdapter = new JOrtizLab3.Lab3StateDatabaseDataSetTableAdapters.StatesTableTableAdapter();
            this.tableAdapterManager = new JOrtizLab3.Lab3StateDatabaseDataSetTableAdapters.TableAdapterManager();
            this.statesTableBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.bindingNavigatorAddNewItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorDeleteItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.statesTableBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.statesTableDataGridView = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn12 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn13 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn14 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn15 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn16 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn17 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn18 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn19 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn20 = new System.Windows.Forms.DataGridViewTextBoxColumn();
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
            this.tTipLab3 = new System.Windows.Forms.ToolTip(this.components);
            state_IDLabel = new System.Windows.Forms.Label();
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
            ((System.ComponentModel.ISupportInitialize)(this.statesTableBindingNavigator)).BeginInit();
            this.statesTableBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.statesTableDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // state_IDLabel
            // 
            state_IDLabel.AutoSize = true;
            state_IDLabel.Location = new System.Drawing.Point(1084, 135);
            state_IDLabel.Name = "state_IDLabel";
            state_IDLabel.Size = new System.Drawing.Size(49, 13);
            state_IDLabel.TabIndex = 31;
            state_IDLabel.Text = "State ID:";
            // 
            // statesLabel
            // 
            statesLabel.AutoSize = true;
            statesLabel.Location = new System.Drawing.Point(1084, 161);
            statesLabel.Name = "statesLabel";
            statesLabel.Size = new System.Drawing.Size(40, 13);
            statesLabel.TabIndex = 33;
            statesLabel.Text = "States:";
            // 
            // capitalLabel
            // 
            capitalLabel.AutoSize = true;
            capitalLabel.Location = new System.Drawing.Point(1084, 187);
            capitalLabel.Name = "capitalLabel";
            capitalLabel.Size = new System.Drawing.Size(42, 13);
            capitalLabel.TabIndex = 35;
            capitalLabel.Text = "Capital:";
            // 
            // largest_Three_CitiesLabel
            // 
            largest_Three_CitiesLabel.AutoSize = true;
            largest_Three_CitiesLabel.Location = new System.Drawing.Point(1084, 213);
            largest_Three_CitiesLabel.Name = "largest_Three_CitiesLabel";
            largest_Three_CitiesLabel.Size = new System.Drawing.Size(104, 13);
            largest_Three_CitiesLabel.TabIndex = 37;
            largest_Three_CitiesLabel.Text = "Largest Three Cities:";
            // 
            // birdLabel
            // 
            birdLabel.AutoSize = true;
            birdLabel.Location = new System.Drawing.Point(1084, 239);
            birdLabel.Name = "birdLabel";
            birdLabel.Size = new System.Drawing.Size(28, 13);
            birdLabel.TabIndex = 39;
            birdLabel.Text = "Bird:";
            // 
            // flowerLabel
            // 
            flowerLabel.AutoSize = true;
            flowerLabel.Location = new System.Drawing.Point(1084, 265);
            flowerLabel.Name = "flowerLabel";
            flowerLabel.Size = new System.Drawing.Size(41, 13);
            flowerLabel.TabIndex = 41;
            flowerLabel.Text = "Flower:";
            // 
            // populationLabel
            // 
            populationLabel.AutoSize = true;
            populationLabel.Location = new System.Drawing.Point(1084, 291);
            populationLabel.Name = "populationLabel";
            populationLabel.Size = new System.Drawing.Size(60, 13);
            populationLabel.TabIndex = 43;
            populationLabel.Text = "Population:";
            // 
            // flag_DescriptionLabel
            // 
            flag_DescriptionLabel.AutoSize = true;
            flag_DescriptionLabel.Location = new System.Drawing.Point(1084, 317);
            flag_DescriptionLabel.Name = "flag_DescriptionLabel";
            flag_DescriptionLabel.Size = new System.Drawing.Size(86, 13);
            flag_DescriptionLabel.TabIndex = 45;
            flag_DescriptionLabel.Text = "Flag Description:";
            // 
            // median_IncomeLabel
            // 
            median_IncomeLabel.AutoSize = true;
            median_IncomeLabel.Location = new System.Drawing.Point(1084, 343);
            median_IncomeLabel.Name = "median_IncomeLabel";
            median_IncomeLabel.Size = new System.Drawing.Size(83, 13);
            median_IncomeLabel.TabIndex = 47;
            median_IncomeLabel.Text = "Median Income:";
            // 
            // percent_of_Tech_JobsLabel
            // 
            percent_of_Tech_JobsLabel.AutoSize = true;
            percent_of_Tech_JobsLabel.Location = new System.Drawing.Point(1084, 369);
            percent_of_Tech_JobsLabel.Name = "percent_of_Tech_JobsLabel";
            percent_of_Tech_JobsLabel.Size = new System.Drawing.Size(112, 13);
            percent_of_Tech_JobsLabel.TabIndex = 49;
            percent_of_Tech_JobsLabel.Text = "Percent of Tech Jobs:";
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(1162, 442);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(75, 38);
            this.btnExit.TabIndex = 2;
            this.btnExit.Text = "E&xit";
            this.tTipLab3.SetToolTip(this.btnExit, "Exits Program");
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // cmbBoxSort
            // 
            this.cmbBoxSort.FormattingEnabled = true;
            this.cmbBoxSort.Items.AddRange(new object[] {
            "Ascending Pop",
            "Ascending States",
            "Descending Pop",
            "Descending States"});
            this.cmbBoxSort.Location = new System.Drawing.Point(1084, 45);
            this.cmbBoxSort.Name = "cmbBoxSort";
            this.cmbBoxSort.Size = new System.Drawing.Size(136, 21);
            this.cmbBoxSort.TabIndex = 3;
            this.cmbBoxSort.SelectedIndexChanged += new System.EventHandler(this.cBoxSort_SelectedIndexChanged);
            // 
            // btnSortClear
            // 
            this.btnSortClear.Location = new System.Drawing.Point(1228, 41);
            this.btnSortClear.Name = "btnSortClear";
            this.btnSortClear.Size = new System.Drawing.Size(75, 25);
            this.btnSortClear.TabIndex = 28;
            this.btnSortClear.Text = "Clear Sort";
            this.tTipLab3.SetToolTip(this.btnSortClear, "Resets the sort to default");
            this.btnSortClear.UseVisualStyleBackColor = true;
            this.btnSortClear.Click += new System.EventHandler(this.btnSortClear_Click);
            // 
            // cmbBoxStates
            // 
            this.cmbBoxStates.FormattingEnabled = true;
            this.cmbBoxStates.Location = new System.Drawing.Point(1084, 72);
            this.cmbBoxStates.Name = "cmbBoxStates";
            this.cmbBoxStates.Size = new System.Drawing.Size(136, 21);
            this.cmbBoxStates.TabIndex = 29;
            this.cmbBoxStates.SelectedIndexChanged += new System.EventHandler(this.cmbBoxStates_SelectedIndexChanged);
            // 
            // btnDetails
            // 
            this.btnDetails.Location = new System.Drawing.Point(1228, 72);
            this.btnDetails.Name = "btnDetails";
            this.btnDetails.Size = new System.Drawing.Size(75, 23);
            this.btnDetails.TabIndex = 30;
            this.btnDetails.Text = "Show More";
            this.tTipLab3.SetToolTip(this.btnDetails, "Opens detailed view on selected state");
            this.btnDetails.UseVisualStyleBackColor = true;
            this.btnDetails.Click += new System.EventHandler(this.btnDetails_Click);
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "State ID";
            this.dataGridViewTextBoxColumn1.HeaderText = "State ID";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "States";
            this.dataGridViewTextBoxColumn2.HeaderText = "States";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "Capital";
            this.dataGridViewTextBoxColumn3.HeaderText = "Capital";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "Largest Three Cities";
            this.dataGridViewTextBoxColumn4.HeaderText = "Largest Three Cities";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "Bird";
            this.dataGridViewTextBoxColumn5.HeaderText = "Bird";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.DataPropertyName = "Flower";
            this.dataGridViewTextBoxColumn6.HeaderText = "Flower";
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.DataPropertyName = "Population";
            this.dataGridViewTextBoxColumn7.HeaderText = "Population";
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            // 
            // dataGridViewTextBoxColumn8
            // 
            this.dataGridViewTextBoxColumn8.DataPropertyName = "Flag Description";
            this.dataGridViewTextBoxColumn8.HeaderText = "Flag Description";
            this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            // 
            // dataGridViewTextBoxColumn9
            // 
            this.dataGridViewTextBoxColumn9.DataPropertyName = "Median Income";
            this.dataGridViewTextBoxColumn9.HeaderText = "Median Income";
            this.dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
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
            // statesTableBindingNavigator
            // 
            this.statesTableBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.statesTableBindingNavigator.BindingSource = this.statesTableBindingSource;
            this.statesTableBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.statesTableBindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.statesTableBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bindingNavigatorMoveFirstItem,
            this.bindingNavigatorMovePreviousItem,
            this.bindingNavigatorSeparator,
            this.bindingNavigatorPositionItem,
            this.bindingNavigatorCountItem,
            this.bindingNavigatorSeparator1,
            this.bindingNavigatorMoveNextItem,
            this.bindingNavigatorMoveLastItem,
            this.bindingNavigatorSeparator2,
            this.bindingNavigatorAddNewItem,
            this.bindingNavigatorDeleteItem,
            this.statesTableBindingNavigatorSaveItem});
            this.statesTableBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.statesTableBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.statesTableBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.statesTableBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.statesTableBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.statesTableBindingNavigator.Name = "statesTableBindingNavigator";
            this.statesTableBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.statesTableBindingNavigator.Size = new System.Drawing.Size(1318, 25);
            this.statesTableBindingNavigator.TabIndex = 31;
            this.statesTableBindingNavigator.Text = "bindingNavigator1";
            // 
            // bindingNavigatorAddNewItem
            // 
            this.bindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorAddNewItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorAddNewItem.Image")));
            this.bindingNavigatorAddNewItem.Name = "bindingNavigatorAddNewItem";
            this.bindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorAddNewItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorAddNewItem.Text = "Add new";
            // 
            // bindingNavigatorCountItem
            // 
            this.bindingNavigatorCountItem.Name = "bindingNavigatorCountItem";
            this.bindingNavigatorCountItem.Size = new System.Drawing.Size(35, 22);
            this.bindingNavigatorCountItem.Text = "of {0}";
            this.bindingNavigatorCountItem.ToolTipText = "Total number of items";
            // 
            // bindingNavigatorDeleteItem
            // 
            this.bindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorDeleteItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorDeleteItem.Image")));
            this.bindingNavigatorDeleteItem.Name = "bindingNavigatorDeleteItem";
            this.bindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorDeleteItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorDeleteItem.Text = "Delete";
            // 
            // bindingNavigatorMoveFirstItem
            // 
            this.bindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveFirstItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveFirstItem.Image")));
            this.bindingNavigatorMoveFirstItem.Name = "bindingNavigatorMoveFirstItem";
            this.bindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveFirstItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveFirstItem.Text = "Move first";
            // 
            // bindingNavigatorMovePreviousItem
            // 
            this.bindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMovePreviousItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMovePreviousItem.Image")));
            this.bindingNavigatorMovePreviousItem.Name = "bindingNavigatorMovePreviousItem";
            this.bindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMovePreviousItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMovePreviousItem.Text = "Move previous";
            // 
            // bindingNavigatorSeparator
            // 
            this.bindingNavigatorSeparator.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorPositionItem
            // 
            this.bindingNavigatorPositionItem.AccessibleName = "Position";
            this.bindingNavigatorPositionItem.AutoSize = false;
            this.bindingNavigatorPositionItem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.bindingNavigatorPositionItem.Name = "bindingNavigatorPositionItem";
            this.bindingNavigatorPositionItem.Size = new System.Drawing.Size(50, 23);
            this.bindingNavigatorPositionItem.Text = "0";
            this.bindingNavigatorPositionItem.ToolTipText = "Current position";
            // 
            // bindingNavigatorSeparator1
            // 
            this.bindingNavigatorSeparator1.Name = "bindingNavigatorSeparator1";
            this.bindingNavigatorSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorMoveNextItem
            // 
            this.bindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveNextItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveNextItem.Image")));
            this.bindingNavigatorMoveNextItem.Name = "bindingNavigatorMoveNextItem";
            this.bindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveNextItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveNextItem.Text = "Move next";
            // 
            // bindingNavigatorMoveLastItem
            // 
            this.bindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveLastItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveLastItem.Image")));
            this.bindingNavigatorMoveLastItem.Name = "bindingNavigatorMoveLastItem";
            this.bindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveLastItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveLastItem.Text = "Move last";
            // 
            // bindingNavigatorSeparator2
            // 
            this.bindingNavigatorSeparator2.Name = "bindingNavigatorSeparator2";
            this.bindingNavigatorSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // statesTableBindingNavigatorSaveItem
            // 
            this.statesTableBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.statesTableBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("statesTableBindingNavigatorSaveItem.Image")));
            this.statesTableBindingNavigatorSaveItem.Name = "statesTableBindingNavigatorSaveItem";
            this.statesTableBindingNavigatorSaveItem.Size = new System.Drawing.Size(23, 22);
            this.statesTableBindingNavigatorSaveItem.Text = "Save Data";
            this.statesTableBindingNavigatorSaveItem.Click += new System.EventHandler(this.statesTableBindingNavigatorSaveItem_Click_2);
            // 
            // statesTableDataGridView
            // 
            this.statesTableDataGridView.AutoGenerateColumns = false;
            this.statesTableDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.statesTableDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn11,
            this.dataGridViewTextBoxColumn12,
            this.dataGridViewTextBoxColumn13,
            this.dataGridViewTextBoxColumn14,
            this.dataGridViewTextBoxColumn15,
            this.dataGridViewTextBoxColumn16,
            this.dataGridViewTextBoxColumn17,
            this.dataGridViewTextBoxColumn18,
            this.dataGridViewTextBoxColumn19,
            this.dataGridViewTextBoxColumn20});
            this.statesTableDataGridView.DataSource = this.statesTableBindingSource;
            this.statesTableDataGridView.Location = new System.Drawing.Point(0, 28);
            this.statesTableDataGridView.Name = "statesTableDataGridView";
            this.statesTableDataGridView.Size = new System.Drawing.Size(1066, 460);
            this.statesTableDataGridView.TabIndex = 31;
            // 
            // dataGridViewTextBoxColumn11
            // 
            this.dataGridViewTextBoxColumn11.DataPropertyName = "State ID";
            this.dataGridViewTextBoxColumn11.HeaderText = "State ID";
            this.dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
            // 
            // dataGridViewTextBoxColumn12
            // 
            this.dataGridViewTextBoxColumn12.DataPropertyName = "States";
            this.dataGridViewTextBoxColumn12.HeaderText = "States";
            this.dataGridViewTextBoxColumn12.Name = "dataGridViewTextBoxColumn12";
            // 
            // dataGridViewTextBoxColumn13
            // 
            this.dataGridViewTextBoxColumn13.DataPropertyName = "Capital";
            this.dataGridViewTextBoxColumn13.HeaderText = "Capital";
            this.dataGridViewTextBoxColumn13.Name = "dataGridViewTextBoxColumn13";
            // 
            // dataGridViewTextBoxColumn14
            // 
            this.dataGridViewTextBoxColumn14.DataPropertyName = "Largest Three Cities";
            this.dataGridViewTextBoxColumn14.HeaderText = "Largest Three Cities";
            this.dataGridViewTextBoxColumn14.Name = "dataGridViewTextBoxColumn14";
            // 
            // dataGridViewTextBoxColumn15
            // 
            this.dataGridViewTextBoxColumn15.DataPropertyName = "Bird";
            this.dataGridViewTextBoxColumn15.HeaderText = "Bird";
            this.dataGridViewTextBoxColumn15.Name = "dataGridViewTextBoxColumn15";
            // 
            // dataGridViewTextBoxColumn16
            // 
            this.dataGridViewTextBoxColumn16.DataPropertyName = "Flower";
            this.dataGridViewTextBoxColumn16.HeaderText = "Flower";
            this.dataGridViewTextBoxColumn16.Name = "dataGridViewTextBoxColumn16";
            // 
            // dataGridViewTextBoxColumn17
            // 
            this.dataGridViewTextBoxColumn17.DataPropertyName = "Population";
            this.dataGridViewTextBoxColumn17.HeaderText = "Population";
            this.dataGridViewTextBoxColumn17.Name = "dataGridViewTextBoxColumn17";
            // 
            // dataGridViewTextBoxColumn18
            // 
            this.dataGridViewTextBoxColumn18.DataPropertyName = "Flag Description";
            this.dataGridViewTextBoxColumn18.HeaderText = "Flag Description";
            this.dataGridViewTextBoxColumn18.Name = "dataGridViewTextBoxColumn18";
            // 
            // dataGridViewTextBoxColumn19
            // 
            this.dataGridViewTextBoxColumn19.DataPropertyName = "Median Income";
            this.dataGridViewTextBoxColumn19.HeaderText = "Median Income";
            this.dataGridViewTextBoxColumn19.Name = "dataGridViewTextBoxColumn19";
            // 
            // dataGridViewTextBoxColumn20
            // 
            this.dataGridViewTextBoxColumn20.DataPropertyName = "Percent of Tech Jobs";
            this.dataGridViewTextBoxColumn20.HeaderText = "Percent of Tech Jobs";
            this.dataGridViewTextBoxColumn20.Name = "dataGridViewTextBoxColumn20";
            // 
            // state_IDTextBox
            // 
            this.state_IDTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.statesTableBindingSource, "State ID", true));
            this.state_IDTextBox.Location = new System.Drawing.Point(1202, 132);
            this.state_IDTextBox.Name = "state_IDTextBox";
            this.state_IDTextBox.Size = new System.Drawing.Size(100, 20);
            this.state_IDTextBox.TabIndex = 32;
            // 
            // statesTextBox
            // 
            this.statesTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.statesTableBindingSource, "States", true));
            this.statesTextBox.Location = new System.Drawing.Point(1202, 158);
            this.statesTextBox.Name = "statesTextBox";
            this.statesTextBox.Size = new System.Drawing.Size(100, 20);
            this.statesTextBox.TabIndex = 34;
            // 
            // capitalTextBox
            // 
            this.capitalTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.statesTableBindingSource, "Capital", true));
            this.capitalTextBox.Location = new System.Drawing.Point(1202, 184);
            this.capitalTextBox.Name = "capitalTextBox";
            this.capitalTextBox.Size = new System.Drawing.Size(100, 20);
            this.capitalTextBox.TabIndex = 36;
            // 
            // largest_Three_CitiesTextBox
            // 
            this.largest_Three_CitiesTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.statesTableBindingSource, "Largest Three Cities", true));
            this.largest_Three_CitiesTextBox.Location = new System.Drawing.Point(1202, 210);
            this.largest_Three_CitiesTextBox.Name = "largest_Three_CitiesTextBox";
            this.largest_Three_CitiesTextBox.Size = new System.Drawing.Size(100, 20);
            this.largest_Three_CitiesTextBox.TabIndex = 38;
            // 
            // birdTextBox
            // 
            this.birdTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.statesTableBindingSource, "Bird", true));
            this.birdTextBox.Location = new System.Drawing.Point(1202, 236);
            this.birdTextBox.Name = "birdTextBox";
            this.birdTextBox.Size = new System.Drawing.Size(100, 20);
            this.birdTextBox.TabIndex = 40;
            // 
            // flowerTextBox
            // 
            this.flowerTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.statesTableBindingSource, "Flower", true));
            this.flowerTextBox.Location = new System.Drawing.Point(1202, 262);
            this.flowerTextBox.Name = "flowerTextBox";
            this.flowerTextBox.Size = new System.Drawing.Size(100, 20);
            this.flowerTextBox.TabIndex = 42;
            // 
            // populationTextBox
            // 
            this.populationTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.statesTableBindingSource, "Population", true));
            this.populationTextBox.Location = new System.Drawing.Point(1202, 288);
            this.populationTextBox.Name = "populationTextBox";
            this.populationTextBox.Size = new System.Drawing.Size(100, 20);
            this.populationTextBox.TabIndex = 44;
            // 
            // flag_DescriptionTextBox
            // 
            this.flag_DescriptionTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.statesTableBindingSource, "Flag Description", true));
            this.flag_DescriptionTextBox.Location = new System.Drawing.Point(1202, 314);
            this.flag_DescriptionTextBox.Name = "flag_DescriptionTextBox";
            this.flag_DescriptionTextBox.Size = new System.Drawing.Size(100, 20);
            this.flag_DescriptionTextBox.TabIndex = 46;
            // 
            // median_IncomeTextBox
            // 
            this.median_IncomeTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.statesTableBindingSource, "Median Income", true));
            this.median_IncomeTextBox.Location = new System.Drawing.Point(1202, 340);
            this.median_IncomeTextBox.Name = "median_IncomeTextBox";
            this.median_IncomeTextBox.Size = new System.Drawing.Size(100, 20);
            this.median_IncomeTextBox.TabIndex = 48;
            // 
            // percent_of_Tech_JobsTextBox
            // 
            this.percent_of_Tech_JobsTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.statesTableBindingSource, "Percent of Tech Jobs", true));
            this.percent_of_Tech_JobsTextBox.Location = new System.Drawing.Point(1202, 366);
            this.percent_of_Tech_JobsTextBox.Name = "percent_of_Tech_JobsTextBox";
            this.percent_of_Tech_JobsTextBox.Size = new System.Drawing.Size(100, 20);
            this.percent_of_Tech_JobsTextBox.TabIndex = 50;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(1318, 500);
            this.Controls.Add(state_IDLabel);
            this.Controls.Add(this.state_IDTextBox);
            this.Controls.Add(statesLabel);
            this.Controls.Add(this.statesTextBox);
            this.Controls.Add(capitalLabel);
            this.Controls.Add(this.capitalTextBox);
            this.Controls.Add(largest_Three_CitiesLabel);
            this.Controls.Add(this.largest_Three_CitiesTextBox);
            this.Controls.Add(birdLabel);
            this.Controls.Add(this.birdTextBox);
            this.Controls.Add(flowerLabel);
            this.Controls.Add(this.flowerTextBox);
            this.Controls.Add(populationLabel);
            this.Controls.Add(this.populationTextBox);
            this.Controls.Add(flag_DescriptionLabel);
            this.Controls.Add(this.flag_DescriptionTextBox);
            this.Controls.Add(median_IncomeLabel);
            this.Controls.Add(this.median_IncomeTextBox);
            this.Controls.Add(percent_of_Tech_JobsLabel);
            this.Controls.Add(this.percent_of_Tech_JobsTextBox);
            this.Controls.Add(this.statesTableDataGridView);
            this.Controls.Add(this.statesTableBindingNavigator);
            this.Controls.Add(this.btnDetails);
            this.Controls.Add(this.cmbBoxStates);
            this.Controls.Add(this.btnSortClear);
            this.Controls.Add(this.cmbBoxSort);
            this.Controls.Add(this.btnExit);
            this.Name = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.lab3StateDatabaseDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.statesTableBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.statesTableBindingNavigator)).EndInit();
            this.statesTableBindingNavigator.ResumeLayout(false);
            this.statesTableBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.statesTableDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.ComboBox cmbBoxSort;
        private System.Windows.Forms.Button btnSortClear;
        private System.Windows.Forms.ComboBox cmbBoxStates;
        private System.Windows.Forms.Button btnDetails;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private Lab3StateDatabaseDataSet lab3StateDatabaseDataSet;
        private System.Windows.Forms.BindingSource statesTableBindingSource;
        private Lab3StateDatabaseDataSetTableAdapters.StatesTableTableAdapter statesTableTableAdapter;
        private Lab3StateDatabaseDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator statesTableBindingNavigator;
        private System.Windows.Forms.ToolStripButton bindingNavigatorAddNewItem;
        private System.Windows.Forms.ToolStripLabel bindingNavigatorCountItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorDeleteItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveFirstItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMovePreviousItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator;
        private System.Windows.Forms.ToolStripTextBox bindingNavigatorPositionItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator1;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveNextItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveLastItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator2;
        private System.Windows.Forms.ToolStripButton statesTableBindingNavigatorSaveItem;
        private System.Windows.Forms.DataGridView statesTableDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn12;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn13;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn14;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn15;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn16;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn17;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn18;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn19;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn20;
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
        private System.Windows.Forms.ToolTip tTipLab3;
    }
}

