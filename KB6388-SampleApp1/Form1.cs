using Infragistics.Win.UltraWinToolTip;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KB6388_SampleApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void radioButton_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radio = sender as RadioButton;
            if (radio.Checked)
            {
                switch (radio.Text)
                {
                    case "BalloonTip":
                        ultraToolTipManager1.DisplayStyle = Infragistics.Win.ToolTipDisplayStyle.BalloonTip;
                        break;
                    case "Office2007":
                        ultraToolTipManager1.DisplayStyle = Infragistics.Win.ToolTipDisplayStyle.Office2007;
                        break;
                    case "Office2013":
                        ultraToolTipManager1.DisplayStyle = Infragistics.Win.ToolTipDisplayStyle.Office2013;
                        break;
                    case "Standard":
                        ultraToolTipManager1.DisplayStyle = Infragistics.Win.ToolTipDisplayStyle.Standard;
                        break;
                    case "WindowsVista":
                        ultraToolTipManager1.DisplayStyle = Infragistics.Win.ToolTipDisplayStyle.WindowsVista;
                        break;
                }
            }
        }
    }
}
