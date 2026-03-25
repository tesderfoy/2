namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
          
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
        
            double x = e.X;
            double y = e.Y;

           
            valueX.Text = x.ToString();
            valueY.Text = y.ToString();
            double a, b, w, result;

            try
            {
                a = string.IsNullOrEmpty(textBoxA.Text) ? double.NaN : double.Parse(textBoxA.Text);
            }
            catch { a = double.NaN; }

            try
            {
                b = string.IsNullOrEmpty(textBoxB.Text) ? double.NaN : double.Parse(textBoxB.Text);
            }
            catch { b = double.NaN; }

            try
            {
                w = string.IsNullOrEmpty(textBoxW.Text) ? double.NaN : double.Parse(textBoxW.Text);
            }
            catch { w = double.NaN; }

            try
            {
                a = Convert.ToDouble(textBoxA.Text);
                b = Convert.ToDouble(textBoxB.Text);
                w = Convert.ToDouble(textBoxW.Text);

                if (w == 0) 
                    throw new Exception("ERROR");

                result = Math.Sqrt(Math.Abs((a * x) / (Math.Pow(w, a)))) - Math.Sqrt(Math.Abs(b)) - Math.Abs(x + Math.Cos(y));

                // Выводим результат в заголовок окна
                this.Text = "Ответ:  " + result.ToString("F4");
            }
            catch
            {
                this.Text = "ERROR";
            }
        }
    }
}
