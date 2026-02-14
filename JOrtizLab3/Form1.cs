/*
 * Jorge Ortiz
 * Lab3
 * cpt 206
 */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using JOrtizClassLibrary;
namespace JOrtizLab3
{
    public partial class Form1 : Form
    {
        State stateDetails = new State();
        public Form1()
        {
            InitializeComponent();
        }

        private void statesTableBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.statesTableBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.lab3StateDatabaseDataSet);

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'lab3StateDatabaseDataSet.StatesTable' table. You can move, or remove it, as needed.
            this.statesTableTableAdapter.Fill(this.lab3StateDatabaseDataSet.StatesTable);

            //uses the database to fill combo box on load
            cmbBoxStates.DataSource = lab3StateDatabaseDataSet.StatesTable;
            cmbBoxStates.DisplayMember="States";
            

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            //exits program
            this.Close();
        }

        private void cBoxSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            //User selects which sort it they want to use
            if (cmbBoxSort.SelectedItem == "Ascending Pop")
            {
                this.statesTableTableAdapter.OrderByPopAsc(this.lab3StateDatabaseDataSet.StatesTable);
            }
            else if (cmbBoxSort.SelectedItem == "Ascending States")
            {
                this.statesTableTableAdapter.OrderByStatesAsc(this.lab3StateDatabaseDataSet.StatesTable);
            }
            else if (cmbBoxSort.SelectedItem == "Descending Pop")
            {
                this.statesTableTableAdapter.OrderByPopDesc(this.lab3StateDatabaseDataSet.StatesTable);
            }
            else if (cmbBoxSort.SelectedItem == "Descending States")
            {
                this.statesTableTableAdapter.OrderByStatesDesc(this.lab3StateDatabaseDataSet.StatesTable);
            }

        }

        private void btnSortClear_Click(object sender, EventArgs e)
        {
            //resets the data back
            this.statesTableTableAdapter.Fill(this.lab3StateDatabaseDataSet.StatesTable);
        }
        private void btnDetails_Click(object sender, EventArgs e)
        {
            //Opens the detail form and sends the //Stateinformation to output on the new form
            DetailsForm detailsForm = new DetailsForm(stateDetails);
            detailsForm.ShowDialog();
        }

        public void cmbBoxStates_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbBoxStates.SelectedItem != null)
            {
                //Highlights user selected states row
                statesTableBindingSource.Position = cmbBoxStates.SelectedIndex;
                //takes the row from the database from what is selected into the combo box and puts it into a State Datatype object
                var row = (Lab3StateDatabaseDataSet.StatesTableRow)
                        ((DataRowView)cmbBoxStates.SelectedItem).Row;
                stateDetails.Name = row.States.ToString();
                stateDetails.Capital = row.Capital;
                stateDetails.LargestCities = row.Largest_Three_Cities;
                stateDetails.Bird = row.Bird;
                stateDetails.Flower = row.Flower;
                stateDetails.Population = row.Population;
                stateDetails.Description = row.Flag_Description;
                stateDetails.Income = row.Median_Income;
                stateDetails.TechJobs = row.Percent_of_Tech_Jobs;

            }
        }

        private void statesTableBindingNavigatorSaveItem_Click_1(object sender, EventArgs e)
        {
            this.Validate();
            this.statesTableBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.lab3StateDatabaseDataSet);

        }

        private void statesTableBindingNavigatorSaveItem_Click_2(object sender, EventArgs e)
        {
            this.Validate();
            this.statesTableBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.lab3StateDatabaseDataSet);

        }
    }
}
