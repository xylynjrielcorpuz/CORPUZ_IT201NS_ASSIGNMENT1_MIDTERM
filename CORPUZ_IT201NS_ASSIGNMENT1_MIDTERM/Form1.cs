using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CORPUZ_IT201NS_ASSIGNMENT1_MIDTERM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Disable_textboxes();


        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void tstPR2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void txtPClassPerfAve_TextChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }



        private void btnCompute_Click(object sender, EventArgs e)
        {
            Prelim_Computation();
            

            double prelim, midterm, final;

            if (double.TryParse(txtPrelimGrade.Text, out prelim) &&
                double.TryParse(txtMidtermGrade.Text, out midterm) &&
                double.TryParse(txtFinalGrade.Text, out final))
            {
                double finalGrade = (prelim * 0.33) + (midterm * 0.33) + (final * 0.33);
                txtGWA.Text = finalGrade.ToString("F2");
            }
            else
            {
                MessageBox.Show("Error in computing final grade.");
            }

        }

        private void Prelim_Computation()
        {

            double PClassPerfAve = 0;
            double PLExerAve = 0;
            double PQuizAve = 0;
            double PLExamAve = 0;
            double PExamAve = 0;

            //==Class Performance==
            try
            {
                double[] scores = {
                double.Parse(txtPA1.Text),
                double.Parse(txtPA2.Text),
                double.Parse(txtPS1.Text),
                double.Parse(txtPS2.Text),
                double.Parse(txtPR1.Text),
                double.Parse(txtPR2.Text)
            };

                double[] totals = {
                double.Parse(txtPA1Tot.Text),
                double.Parse(txtPA2Tot.Text),
                double.Parse(txtPS1Tot.Text),
                double.Parse(txtPS2Tot.Text),
                double.Parse(txtPR1Tot.Text),
                double.Parse(txtPR2Tot.Text)
            };

                for (int i = 0; i < scores.Length; i++)
                {
                    if (scores[i] > totals[i])
                    {
                        MessageBox.Show("Score cannot be greater than total.");
                        return;
                    }
                    if (scores[i] < 0 || totals[i] <= 0)
                    {
                        MessageBox.Show("Invalid values detected.");
                        return;
                    }

                    scores[i] = (scores[i] / totals[i]) * 60 + 40;
                }

                double sum = 0;
                for (int i = 0; i < scores.Length; i++)
                {
                    sum += scores[i];
                }

                PClassPerfAve = sum / scores.Length;
                txtPClassPerfAve.Text = PClassPerfAve.ToString("F2");

                //==Lab Exer==
                double[] exerScores = {
                    double.Parse(txtPLExer1.Text),
                    double.Parse(txtPLExer2.Text),
                    double.Parse(txtPLExer3.Text),
                    double.Parse(txtPLExer4.Text)
                };

                double[] exerTotals = {
                    double.Parse(txtPLExer1Tot.Text),
                    double.Parse(txtPLExer2Tot.Text),
                    double.Parse(txtPLExer3Tot.Text),
                    double.Parse(txtPLExer4Tot.Text)
                };

                double exerSum = 0;

                for (int i = 0; i < exerScores.Length; i++)
                {
                    if (exerScores[i] > exerTotals[i])
                    {
                        MessageBox.Show("Score cannot be greater than total.");
                        return;
                    }
                    if (exerScores[i] < 0 || exerTotals[i] <= 0)
                    {
                        MessageBox.Show("Invalid values detected.");
                        return;
                    }

                    exerScores[i] = (exerScores[i] / exerTotals[i]) * 60 + 40;
                    exerSum += exerScores[i];
                }

                PLExerAve = exerSum / exerScores.Length;
                txtPLabExerAve.Text = PLExerAve.ToString("F2");


                //==Quiz==
                double[] quizScores = {
                    double.Parse(txtPQ1.Text),
                    double.Parse(txtPQ2.Text),
                    double.Parse(txtPQ3.Text)
                };

                double[] quizTotals = {
                    double.Parse(txtPQ1Tot.Text),
                    double.Parse(txtPQ2Tot.Text),
                    double.Parse(txtPQ3Tot.Text)
                };

                double quizSum = 0;

                for (int i = 0; i < quizScores.Length; i++)
                {
                    if (quizScores[i] > quizTotals[i])
                    {
                        MessageBox.Show("Score cannot be greater than total.");
                        return;
                    }
                    if (quizScores[i] < 0 || quizTotals[i] <= 0)
                    {
                        MessageBox.Show("Invalid values detected.");
                        return;
                    }

                    quizScores[i] = (quizScores[i] / quizTotals[i]) * 60 + 40;
                    quizSum += quizScores[i];
                }

                PQuizAve = quizSum / quizScores.Length;
                txtPQuizAve.Text = PQuizAve.ToString("F2");

                //==Lab Exam==
                double[] examScores = {
                    double.Parse(txtPLExam1.Text),
                    double.Parse(txtPLExam2.Text)
                };

                double[] examTotals = {
                    double.Parse(txtPLExam1Tot.Text),
                    double.Parse(txtPLExam2Tot.Text)
                };

                double examSum = 0;

                for (int i = 0; i < examScores.Length; i++)
                {
                    if (examScores[i] > examTotals[i])
                    {
                        MessageBox.Show("Score cannot be greater than total.");
                        return;
                    }
                    if (examScores[i] < 0 || examTotals[i] <= 0)
                    {
                        MessageBox.Show("Invalid values detected.");
                        return;
                    }

                    examScores[i] = (examScores[i] / examTotals[i]) * 60 + 40;
                    examSum += examScores[i];
                }

                PLExamAve = examSum / examScores.Length;
                txtPLabExamAve.Text = PLExamAve.ToString("F2");


                //==Witten Exam==
                double exam = double.Parse(txtPExam.Text);
                double examTotal = double.Parse(txtPExamTot.Text);

                if (exam > examTotal)
                {
                    MessageBox.Show("Score cannot be greater than total.");
                    return;
                }
                if (exam < 0 || examTotal <= 0)
                {
                    MessageBox.Show("Invalid values detected.");
                    return;
                }

                PExamAve = (exam / examTotal) * 60 + 40;
                txtPWritExamAve.Text = PExamAve.ToString("F2");


                // PRELIM GRADE COMPUTATION
                double prelim =
                    (PClassPerfAve * 0.10) +
                    (PLExerAve * 0.10) +
                    (PQuizAve * 0.20) +
                    (PLExamAve * 0.20) +
                    (PExamAve * 0.40);

                txtPrelimGrade.Text = prelim.ToString("F2");

                Midterm_Computation();

            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers.");
            }
            catch (DivideByZeroException)
            {
                MessageBox.Show("Total score cannot be zero.");
            }




        }



        private void Midterm_Computation()
        {
            // MIDTERM COMPUTATION

            double MClassPerfAve = 0;
            double MLExerAve = 0;
            double MQuizAve = 0;
            double MLExamAve = 0;
            double MExamAve = 0;

            //==Class Performance==
            try
            {
                double[] scores = {
                double.Parse(txtMA1.Text),
                double.Parse(txtMA2.Text),
                double.Parse(txtMS1.Text),
                double.Parse(txtMS2.Text),
                double.Parse(txtMR1.Text),
                double.Parse(txtMR2.Text)
            };

                double[] totals = {
                double.Parse(txtMA1Tot.Text),
                double.Parse(txtMA2Tot.Text),
                double.Parse(txtMS1Tot.Text),
                double.Parse(txtMS2Tot.Text),
                double.Parse(txtMR1Tot.Text),
                double.Parse(txtMR2Tot.Text)
            };

                for (int i = 0; i < scores.Length; i++)
                {
                    if (scores[i] > totals[i])
                    {
                        MessageBox.Show("Score cannot be greater than total.");
                        return;
                    }
                    if (scores[i] < 0 || totals[i] <= 0)
                    {
                        MessageBox.Show("Invalid values detected.");
                        return;
                    }

                    scores[i] = (scores[i] / totals[i]) * 60 + 40;
                }

                double sum = 0;
                for (int i = 0; i < scores.Length; i++)
                {
                    sum += scores[i];
                }

                MClassPerfAve = sum / scores.Length;
                txtMClassPerfAve.Text = MClassPerfAve.ToString("F2");

                //==Lab Exer==
                double[] exerScores = {
                double.Parse(txtMLExer1.Text),
                double.Parse(txtMLExer2.Text),
                double.Parse(txtMLExer3.Text),
                double.Parse(txtMLExer4.Text)
            };

                double[] exerTotals = {
                double.Parse(txtMLExer1Tot.Text),
                double.Parse(txtMLExer2Tot.Text),
                double.Parse(txtMLExer3Tot.Text),
                double.Parse(txtMLExer4Tot.Text)
            };

                double exerSum = 0;

                for (int i = 0; i < exerScores.Length; i++)
                {
                    if (exerScores[i] > exerTotals[i])
                    {
                        MessageBox.Show("Score cannot be greater than total.");
                        return;
                    }
                    if (exerScores[i] < 0 || exerTotals[i] <= 0)
                    {
                        MessageBox.Show("Invalid values detected.");
                        return;
                    }

                    exerScores[i] = (exerScores[i] / exerTotals[i]) * 60 + 40;
                    exerSum += exerScores[i];
                }

                MLExerAve = exerSum / exerScores.Length;
                txtMLabExerAve.Text = MLExerAve.ToString("F2");

                //==Quiz==
                double[] quizScores = {
                double.Parse(txtMQ1.Text),
                double.Parse(txtMQ2.Text),
                double.Parse(txtMQ3.Text)
            };

                double[] quizTotals = {
                double.Parse(txtMQ1Tot.Text),
                double.Parse(txtMQ2Tot.Text),
                double.Parse(txtMQ3Tot.Text)
    };

                double quizSum = 0;

                for (int i = 0; i < quizScores.Length; i++)
                {
                    if (quizScores[i] > quizTotals[i])
                    {
                        MessageBox.Show("Score cannot be greater than total.");
                        return;
                    }
                    if (quizScores[i] < 0 || quizTotals[i] <= 0)
                    {
                        MessageBox.Show("Invalid values detected.");
                        return;
                    }

                    quizScores[i] = (quizScores[i] / quizTotals[i]) * 60 + 40;
                    quizSum += quizScores[i];
                }

                MQuizAve = quizSum / quizScores.Length;
                txtMQuizAve.Text = MQuizAve.ToString("F2");

                //==Lab Exam==
                double[] examScores = {
                double.Parse(txtMLExam1.Text),
                double.Parse(txtMLExam2.Text)
            };

                double[] examTotals = {
                double.Parse(txtMLExam1Tot.Text),
                double.Parse(txtMLExam2Tot.Text)
    };

                double examSum = 0;

                for (int i = 0; i < examScores.Length; i++)
                {
                    if (examScores[i] > examTotals[i])
                    {
                        MessageBox.Show("Score cannot be greater than total.");
                        return;
                    }
                    if (examScores[i] < 0 || examTotals[i] <= 0)
                    {
                        MessageBox.Show("Invalid values detected.");
                        return;
                    }

                    examScores[i] = (examScores[i] / examTotals[i]) * 60 + 40;
                    examSum += examScores[i];
                }

                MLExamAve = examSum / examScores.Length;
                txtMLabExamAve.Text = MLExamAve.ToString("F2");

                //==Written Exam==
                double exam = double.Parse(txtMExam.Text);
                double examTotal = double.Parse(txtMExamTot.Text);

                if (exam > examTotal)
                {
                    MessageBox.Show("Score cannot be greater than total.");
                    return;
                }
                if (exam < 0 || examTotal <= 0)
                {
                    MessageBox.Show("Invalid values detected.");
                    return;
                }

                MExamAve = (exam / examTotal) * 60 + 40;
                txtMWritExamAve.Text = MExamAve.ToString("F2");

                // MIDTERM GRADE COMPUTATION
                double prelim =
                    (MClassPerfAve * 0.10) +
                    (MLExerAve * 0.10) +
                    (MQuizAve * 0.20) +
                    (MLExamAve * 0.20) +
                    (MExamAve * 0.40);

                txtMidtermGrade.Text = prelim.ToString("F2");

                Finals_Computation();
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers.");
            }
            catch (DivideByZeroException)
            {
                MessageBox.Show("Total score cannot be zero.");
            }



        }

        private void Finals_Computation()
        {

            // FINALS COMPUTATION

            double FClassPerfAve = 0;
            double FLExerAve = 0;
            double FQuizAve = 0;
            double FFinalProjectAve = 0;
            double FExamAve = 0;

            //==Class Performance==
            try
            {
                double[] scores = {
                double.Parse(txtFA1.Text),
                double.Parse(txtFA2.Text),
                double.Parse(txtFS1.Text),
                double.Parse(txtFS2.Text),
                double.Parse(txtFR1.Text),
                double.Parse(txtFR2.Text)
            };

                double[] totals = {
                double.Parse(txtFA1Tot.Text),
                double.Parse(txtFA2Tot.Text),
                double.Parse(txtFS1Tot.Text),
                double.Parse(txtFS2Tot.Text),
                double.Parse(txtFR1Tot.Text),
                double.Parse(txtFR2Tot.Text)
            };

                for (int i = 0; i < scores.Length; i++)
                {
                    if (scores[i] > totals[i])
                    {
                        MessageBox.Show("Score cannot be greater than total.");
                        return;
                    }
                    if (scores[i] < 0 || totals[i] <= 0)
                    {
                        MessageBox.Show("Invalid values detected.");
                        return;
                    }

                    scores[i] = (scores[i] / totals[i]) * 60 + 40;
                }

                double sum = 0;
                for (int i = 0; i < scores.Length; i++)
                {
                    sum += scores[i];
                }

                FClassPerfAve = sum / scores.Length;
                txtFClassPerfAve.Text = FClassPerfAve.ToString("F2");

                //==Lab Exercises==
                double[] exerScores = {
                double.Parse(txtFLExer1.Text),
                double.Parse(txtFLExer2.Text),
                double.Parse(txtFLExer3.Text),
                double.Parse(txtFLExer4.Text)
                };

                double[] exerTotals = {
                double.Parse(txtFLExer1Tot.Text),
                double.Parse(txtFLExer2Tot.Text),
                double.Parse(txtFLExer3Tot.Text),
                double.Parse(txtFLExer4Tot.Text)
                };

                double exerSum = 0;

                for (int i = 0; i < exerScores.Length; i++)
                {
                    if (exerScores[i] > exerTotals[i])
                    {
                        MessageBox.Show("Score cannot be greater than total.");
                        return;
                    }
                    if (exerScores[i] < 0 || exerTotals[i] <= 0)
                    {
                        MessageBox.Show("Invalid values detected.");
                        return;
                    }

                    exerScores[i] = (exerScores[i] / exerTotals[i]) * 60 + 40;
                    exerSum += exerScores[i];
                }

                FLExerAve = exerSum / exerScores.Length;
                txtFLabExerAve.Text = FLExerAve.ToString("F2");

                //==Quiz==
                double[] quizScores = {
                double.Parse(txtFQ1.Text),
                double.Parse(txtFQ2.Text),
                double.Parse(txtFQ3.Text)
            };

                double[] quizTotals = {
                double.Parse(txtFQ1Tot.Text),
                double.Parse(txtFQ2Tot.Text),
                double.Parse(txtFQ3Tot.Text)
            };

                double quizSum = 0;

                for (int i = 0; i < quizScores.Length; i++)
                {
                    if (quizScores[i] > quizTotals[i])
                    {
                        MessageBox.Show("Score cannot be greater than total.");
                        return;
                    }
                    if (quizScores[i] < 0 || quizTotals[i] <= 0)
                    {
                        MessageBox.Show("Invalid values detected.");
                        return;
                    }

                    quizScores[i] = (quizScores[i] / quizTotals[i]) * 60 + 40;
                    quizSum += quizScores[i];
                }

                FQuizAve = quizSum / quizScores.Length;
                txtFQuizAve.Text = FQuizAve.ToString("F2");

                //==Final Project==

                double[] projScore = {
                    double.Parse(txtFProjManu.Text),
                    double.Parse(txtFProjPresent.Text)
                };

                double[] projTotal = {
                    double.Parse(txtFProjManuTot.Text),
                    double.Parse(txtFProjPresentTot.Text)
                };

                double projSum = 0;

                for (int i = 0; i < projScore.Length; i++)
                {
                    if (projScore[i] > projTotal[i])
                    {
                        MessageBox.Show("Score cannot be greater than total.");
                        return;
                    }
                    if (projScore[i] < 0 || projTotal[i] <= 0)
                    {
                        MessageBox.Show("Invalid values detected.");
                        return;
                    }
                    projScore[i] = (projScore[i] / projTotal[i]) * 60 + 40;
                    projSum += projScore[i];
                }

                FFinalProjectAve = projSum / projScore.Length;
                txtFProjAve.Text = FFinalProjectAve.ToString("F2");

                //==Written Exam==
                double exam = double.Parse(txtFExam.Text);
                double examTotal = double.Parse(txtFExamTot.Text);

                if (exam > examTotal)
                {
                    MessageBox.Show("Score cannot be greater than total.");
                    return;
                }
                if (exam < 0 || examTotal <= 0)
                {
                    MessageBox.Show("Invalid values detected.");
                    return;
                }

                FExamAve = (exam / examTotal) * 60 + 40;
                txtFWritExamAve.Text = FExamAve.ToString("F2");

                // FINALS GRADE COMPUTATION
                double finals =
                    (FClassPerfAve * 0.05) +
                    (FLExerAve * 0.10) +
                    (FQuizAve * 0.20) +
                    (FFinalProjectAve * 0.25) +
                    (FExamAve * 0.40);

                txtFinalGrade.Text = finals.ToString("F2");
            }

            

            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers.");
            }

            catch (DivideByZeroException)
            {
                MessageBox.Show("Total score cannot be zero.");
            }


        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAllTextBoxes(this);
        }

        private void ClearAllTextBoxes(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is TextBox)
                    c.Text = "";

                if (c.HasChildren)
                    ClearAllTextBoxes(c);
            }
        }


        private void Disable_textboxes() { 
            txtPWritExamAve.Enabled = false;
            txtPLabExamAve.Enabled = false;
            txtPQuizAve.Enabled = false;
            txtPLabExerAve.Enabled = false;
            txtPClassPerfAve.Enabled = false;
    
            txtMWritExamAve.Enabled = false;
            txtMLabExamAve.Enabled = false;
            txtMQuizAve.Enabled = false;
            txtMLabExerAve.Enabled = false;
            txtMClassPerfAve.Enabled = false;
    
            txtFWritExamAve.Enabled = false;
            txtFLabExerAve.Enabled = false;
            txtFQuizAve.Enabled = false;
            txtFLabExerAve.Enabled = false;
            txtFClassPerfAve.Enabled = false;

            txtPrelimGrade.Enabled = false;
            txtMidtermGrade.Enabled = false;
            txtFinalGrade.Enabled = false;
            txtGWA.Enabled = false;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
    }