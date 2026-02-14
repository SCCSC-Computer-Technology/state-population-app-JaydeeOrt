/*
 * Jorge Ortiz
 * Lab3
 * cpt 206
 */
using JOrtizClassLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JOrtizLab3
{
    public partial class DetailsForm : Form
    {
        public DetailsForm(State selectedState)
        {
            InitializeComponent();
            //Takes the selected state from the other form and inputs it into RichtextBox
            rchTxtBoxInfo.AppendText(selectedState.ToString());
        }

        private void statesTableBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.statesTableBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.lab3StateDatabaseDataSet);

        }

        private void DetailsForm_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'lab3StateDatabaseDataSet.StatesTable' table. You can move, or remove it, as needed.
            this.statesTableTableAdapter.Fill(this.lab3StateDatabaseDataSet.StatesTable);
            
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnFlip_Click(object sender, EventArgs e)
        {
            //Checks if rich text box is visible then switches it to not visible and enables the panel to show a different view
            if (rchTxtBoxInfo.Visible)
            {
                rchTxtBoxInfo.Visible = false;
                
                pnlFlip.Visible = true;
            }
            else
            {
                pnlFlip.Visible=false;

                rchTxtBoxInfo.Visible = true;
            }

        }
    }
}
