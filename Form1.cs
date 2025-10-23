namespace OddGet
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblCourse_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            //spcName.Text = cmbCourse.SelectedItem.ToString();
        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label1_Click_2(object sender, EventArgs e)
        {

        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            int marks;
            bool success = int.TryParse(txtMarks.Text, out marks);

            if (!success)
            {
                MessageBox.Show("Please enter valid numeric marks.");
                return;
            }


            if (marks == 100)
            {
                spGrade.Text = "A+";
                spRemark.Text = "Excellent";
                elibility.Text = "Eligible for Full Scholarship";
            }
            else if (marks >= 90)
            {
                spGrade.Text = "A+";
                spRemark.Text = "Excellent";
                elibility.Text = " Eligible for scholership with 80% Discount";
            }
            else if (marks >= 75)
            {
                spGrade.Text = "A";
                spRemark.Text = "Very Good";
                elibility.Text = " Eligible for scholership with 50% Discount";
            }
            else if (marks >= 60)
            {
                spGrade.Text = "B";
                spRemark.Text = "Good";
                elibility.Text = " Eligible for scholership with 30% Discount";
            }
            else if (marks >= 50)
            {
                spGrade.Text = "c";
                spRemark.Text = "Average";
                elibility.Text = " Eligible for scholership with 5% Discount";
            }
            else if (marks >= 35)
            {
                spGrade.Text = "S";
                spRemark.Text = "Much TO Improve";
                elibility.Text = " Not Eligible for a ascholership";
            }
            else
            {
                spGrade.Text = "F";
                spRemark.Text = "Fail";
                elibility.Text = " Not Eligible for a ascholership";
            }

            spcName.Text = cmbCourse.SelectedItem.ToString();
        }

        private void txtMarks_TextChanged(object sender, EventArgs e)
        {
        //    int marks;
        //    bool success = int.TryParse(txtMarks.Text, out marks);

        //    if (!success)
        //    {
        //        MessageBox.Show("Please enter valid numeric marks.");
        //        return;
        //    }


        //    if (marks == 100)
        //    {
        //        elibility.Text = "Eligible for Full Scholarship";
        //    }
        //    else if (marks >= 90)
        //    {
        //        spGrade.Text = "A+";
        //        spRemark.Text = "Excellent";
        //        elibility.Text = " Eligible for scholership with 80% Discount";
        //    }
        //    else if (marks >= 75)
        //    {
        //        spGrade.Text = "A";
        //        spRemark.Text = "Very Good";
        //        elibility.Text = " Eligible for scholership with 50% Discount";
        //    }
        //    else if (marks >= 60)
        //    {
        //        spGrade.Text = "B";
        //        spRemark.Text = "Good";
        //        elibility.Text = " Eligible for scholership with 30% Discount";
        //    }
        //    else if (marks >= 50)
        //    {
        //        spGrade.Text = "c";
        //        spRemark.Text = "Average";
        //        elibility.Text = " Eligible for scholership with 5% Discount";
        //    }
        //    else if (marks >= 35)
        //    {
        //        spGrade.Text = "S";
        //        spRemark.Text = "Much TO Improve";
        //        elibility.Text = " Not Eligible for a ascholership";
        //    }
        //    else
        //    {
        //        spGrade.Text = "F";
        //        spRemark.Text = "Fail";
        //        elibility.Text = " Not Eligible for a ascholership";
        //    }
        }

        private void reset_Click(object sender, EventArgs e)
        {
            txtName.Text = "";
            txtMarks.Text = "";
            spcName.Text = "";
            spGrade.Text = "";
            spRemark.Text = "";
            elibility.Text = "";
            cmbCourse.SelectedIndex = -1;
        }
    }
}
