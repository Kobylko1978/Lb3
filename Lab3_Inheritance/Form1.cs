namespace Lab3_Inheritance
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnParallelepiped_Click(object sender, EventArgs e)
        {
            double length = Convert.ToDouble(txtLength.Text);
            double width = Convert.ToDouble(txtWidth.Text);
            double height = Convert.ToDouble(txtHeight.Text);

            Body parallelepiped = new Parallelepiped(length, width, height);

            lblResultParallelepiped.Text = $"Площа: {parallelepiped.SurfaceArea():F2}\n" +
                                           $"Об'єм: {parallelepiped.Volume():F2}";
        }

        private void btnBall_Click(object sender, EventArgs e)
        {
            double radius = Convert.ToDouble(txtRadius.Text);

            Body ball = new Ball(radius);

            lblResultBall.Text = $"Площа: {ball.SurfaceArea():F2}\n" +
                                 $"Об'єм: {ball.Volume():F2}";
        }
    }
}
