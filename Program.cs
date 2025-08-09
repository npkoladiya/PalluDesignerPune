
using System;
using System.Windows.Forms;




namespace GithubDEvelopedCode
{

    static class Program
    {
        public const string SoftwareName = "Pallu Computer Sarri Designer ";

        [STAThread]
       
        static void Main()
        {

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
             Application.Run(new Form6());

        }
        public static DialogResult ShowError(Exception ex)
        {
            return ShowError(ex.Message);
        }


        internal static DialogResult ShowError(string text)
        {
            DialogResult result = MessageBox.Show(text, SoftwareName,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return result;
        }

        public static void ShowMessage(string text)
        {
            MessageBox.Show(text, SoftwareName,
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        public static DialogResult ShowQuestion(string text)
        {
            DialogResult result = MessageBox.Show(text, SoftwareName,
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Question);
            return result;
        }
    }
}

/*public class RightClickMenuExample : Form
{
   

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        //Application.Run(new RightClickMenuExample());
        Application.Run(new CalculatorForm());
    }
}*/




