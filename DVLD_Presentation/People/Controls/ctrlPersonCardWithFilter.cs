using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.People
{
    public partial class ctrlPersonCardWithFilter : UserControl
    {
        public event Action<int> OnPersonSelected;

        private clsPerson _Person;

        public int PersonID
        {
            get { return ctrlPersonCard.PersonID; }
        }

        public clsPerson SelectedPersonInfo
        {
            get { return ctrlPersonCard.SelectedPersonInfo; }
        }

        public bool FilterEnabled
        {
            get { return gbFilter.Enabled; }
            set { gbFilter.Enabled = value; }
        }

        public bool ShowAddPerson
        {
            get { return btnAddPerson.Visible; }
            set { btnAddPerson.Visible = value; }
        }

        public ctrlPersonCardWithFilter()
        {
            InitializeComponent();
        }

        public void ResetPersonInfo()
        {
            txtSearchPerson.Text = "";
            ctrlPersonCard.ResetPersonInfo();
        }

        public void FilterFocus()
        {
            txtSearchPerson.Focus();
        }

        public void LoadPersonInfo(int PersonID)
        {
            cbFilter.SelectedIndex = 1;
            txtSearchPerson.Text = PersonID.ToString();
            _FindNow();
        }

        private void _FindNow()
        {
            string filterText = txtSearchPerson.Text.Trim();

            switch (cbFilter.Text)
            {
                case "Person ID":
                    if (int.TryParse(filterText, out int personID))
                        ctrlPersonCard.LoadPersonInfo(personID);
                    else
                    {
                        MessageBox.Show("Invalid Person ID!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        ctrlPersonCard.ResetPersonInfo();
                    }
                    break;

                case "National No.":
                    ctrlPersonCard.LoadPersonInfo(filterText);
                    break;
            }

            if (OnPersonSelected != null && FilterEnabled)
                OnPersonSelected.Invoke(ctrlPersonCard.PersonID);
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtSearchPerson.Text = "";
            txtSearchPerson.Focus();
        }

        private void btnSearchPerson_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearchPerson.Text))
            {
                MessageBox.Show("Please enter search criteria!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSearchPerson.Focus();
                return;
            }

            _FindNow();
        }

        private void _DataBackEvent(object sender, int PersonID)
        {
            cbFilter.SelectedIndex = 1;
            txtSearchPerson.Text = PersonID.ToString();
            _FindNow();
        }

        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            frmAddUpdatePerson frm = new frmAddUpdatePerson();
            frm.DataBack += _DataBackEvent;
            frm.ShowDialog();
        }

        private void txtSearchPerson_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == (char)Keys.Enter)
            {
                btnSearchPerson.PerformClick();
                e.Handled = true;
                return;
            }

            if (cbFilter.Text == "Person ID")
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                    e.Handled = true;
            }
        }

        private void ctrlPersonCardWithFilter_Load(object sender, EventArgs e)
        {
            cbFilter.SelectedIndex = 0;
            txtSearchPerson.Focus();
        }
    }
}
