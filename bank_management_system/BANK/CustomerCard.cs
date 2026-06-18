using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BANK
{
    public partial class CustomerCard : Form
    {
        string ACNpo; 
        public CustomerCard(string aCNpo)
        {
            InitializeComponent();
            ACNpo = aCNpo;
        }

        private void CustomerCard_Load(object sender, EventArgs e)
        {
            // if Ac Id as a Card then card panel will be Visible. and following data otherwise Panel will not be visible. along eith btnPrev , btnNext, only visible if customer have cards. otherwise no. 

            txtAcName.Text = ACNpo; 
            txtCardNo.Text = ACNpo; 
            txtCVV.Text = ACNpo;    
            txtDebitOrCredit.Text = null;  
            txtExpiry.Text = ACNpo; 
            txtIssueDate.Text = ACNpo;

            /*
             * 
             CREATE TABLE [dbo].[Card] (
    [CardNo]       NVARCHAR(20)   NOT NULL,
    [AccountNo]    NVARCHAR(20)   NOT NULL,
    [IssueDate]    DATE           NOT NULL,
    [ExpiryDate]   DATE           NOT NULL,
    [CVV]          NVARCHAR(3)    NOT NULL,
    PRIMARY KEY CLUSTERED ([CardNo] ASC),
    FOREIGN KEY ([AccountNo]) REFERENCES [dbo].[Accounts] ([AccountNo])
);
                         
             */
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            // show previous card ; if available 
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            // shoe nect card. if available 
        }
    }
}
