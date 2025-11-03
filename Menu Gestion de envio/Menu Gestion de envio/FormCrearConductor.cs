using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Menu_Gestion_de_envio
{
    public partial class FormCrearConductor : Form
    {
        public FormCrearConductor()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Boton para crear usuario Conductor.
            bool salir = false;

            while (salir == false)
            {
                //Pido el dni.
                string dnitexto = DniConductor.Text;
                int dni;

                if (string.IsNullOrEmpty(dnitexto))
                {
                    MessageBox.Show("El campo DNI no puede estar vacio.");
                    return;
                }
                else
                {
                    //vemos si el dni es un numero
                    if (!int.TryParse(dnitexto, out dni))
                    {
                        MessageBox.Show("El DNI debe ser un numero valido.");
                        return;
                    }
                    else
                    {

                        if (dnitexto.Length != 8)
                        {
                            MessageBox.Show("El DNI debe tener 8 digitos.");
                            return;
                        }
                        else
                        {
                            //vemos si el dni ya existe
                            var conductor = DniConductorRepository.ConsultarConductor(dnitexto);
                            if (conductor != null)
                            {
                                MessageBox.Show("El DNI ya existe, en la base de datos.");
                            }
                            else
                            {
                                dni = int.Parse(dnitexto);
                            }
                        }
                    }
                }

                //Pido el nombre.
                string nombre = NombreConductor.Text;
                if (string.IsNullOrEmpty(nombre))
                {
                    MessageBox.Show("El campo Nombre no puede estar vacio.");
                    return;
                }

                //Pido el apellido.
                string apellido = ApellidoConductor.Text;
                if (string.IsNullOrEmpty(apellido))
                {
                    MessageBox.Show("El campo Apellido no puede estar vacio.");
                    return;
                }
                //


            }
        }
    }
}
