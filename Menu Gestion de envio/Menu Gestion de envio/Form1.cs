namespace Menu_Gestion_de_envio
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Moverse al menu de creacion.
            Form formularioCreacion = new FormOpcionCreacion();
            formularioCreacion.Show();
            this.Hide();
        }
    }
}
