using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab01
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            Lab01_Bai02 fr = new Lab01_Bai02();
            fr.Show();
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Lab01_Bai03 fr = new Lab01_Bai03();
            fr.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btn_OpenBai1(object sender, EventArgs e)
        {
            Lab01_Bai01 f1 = new Lab01_Bai01();
            f1.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Lab01_Bai03_nâng_cao fr = new Lab01_Bai03_nâng_cao();
            fr.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Lab01_Bai04 fr = new Lab01_Bai04();
            fr.Show();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Lab01_Bai05 fr = new Lab01_Bai05();
            fr.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Lab01_Bai06 fr = new Lab01_Bai06();
            fr.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Lab01_Bai07 fr = new Lab01_Bai07();
            fr.Show();
        }

        private void Bai8_Click(object sender, EventArgs e)
        {
            Lab01_Bai08 fr = new Lab01_Bai08();
            fr.Show();
        }

        private void toolTip1_Popup(object sender, PopupEventArgs e)
        {

        }
    }
}
