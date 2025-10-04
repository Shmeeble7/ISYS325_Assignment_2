using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ISYS325_Assignment_2
{
    public partial class MainForm : Form
    {
        String model = "";
        String E1 = "Please choose a make and model";
        String E2 = "Please choose a valid year";
        int year = -1;
        Boolean AC = false, power = false, syrius = false , lane = false;
        Colors C;
        public MainForm()
        {
            InitializeComponent();
        }

        enum Colors
        {
            Red,
            Blue,
            Black,
            White,
        }


        private void btnPurchase_Click(object sender, EventArgs e)
        {
            if(lstMakeNModel.SelectedIndex == -1)
            {
                lblSummary.ForeColor = Color.Red;
                lblSummary.Text = E1;
            }
            else
            {
                if (int.TryParse(txtYear.Text, out year))
                {
                    lblSummary.ForeColor = Color.Black;
                    string message = $"You have purchased a {C} {year} {model} with the following features:{(AC?$"Air Conditioning, ":"")}{(power ? $"Power Windows, " : "")}{(syrius ? $"Syrius Radio, " : "")}{(lane ? $"Lane Assist, " : "")}";
                    message = message.Substring(0, message.Length - 2);
                    lblSummary.Text = message;
                }
                else
                {
                    lblSummary.ForeColor = Color.Red;
                    lblSummary.Text = E2;
                }

            }


        }

        private void lstMakeNModel_SelectedIndexChanged(object sender, EventArgs e)
        {
            model = (String)lstMakeNModel.SelectedItem;
        }

        private void txtYear_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void radRed_CheckedChanged(object sender, EventArgs e)
        {
            C = Colors.Red;
        }

        private void radBlue_CheckedChanged(object sender, EventArgs e)
        {
            C = Colors.Blue;    
        }

        private void radBlack_CheckedChanged(object sender, EventArgs e)
        {
            C = Colors.Black;
        }

        private void radWhite_CheckedChanged(object sender, EventArgs e)
        {
            C = Colors.White;
        }

        private void chkAirCondition_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAirCondition.CheckState == CheckState.Checked)
                AC = true;
            else 
                AC = false;
        }

        private void chkPowerWindows_CheckedChanged(object sender, EventArgs e)
        {
            if (chkPowerWindows.CheckState == CheckState.Checked)
                power = true;
            else
                power = false;
        }

        private void chkSyrius_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSyrius.CheckState == CheckState.Checked)
                syrius = true;
            else
                syrius = false;
        }

        private void chkLaneAssist_CheckedChanged(object sender, EventArgs e)
        {
            if (chkLaneAssist.CheckState == CheckState.Checked)
                lane = true;
            else
                lane = false;
        }
    }
}
