using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using _06_CRUD_MVC_dgv_lineas.Models;

namespace _06_CRUD_MVC_dgv_lineas.Views
{

    public partial class FormEditEmployee : Form
    {
        public Employee empResult { get; private set; }

        // Constructor para MODIFICAR (y tb AÑADIR sin parámetros)
        public FormEditEmployee(Employee? emp = null)
        {
            InitializeComponent();

            if (emp == null)
            {
                empResult = new Employee();
            }
            else
            {
                empResult = emp;
                txtFirstName.Text = emp.FirstName;
                txtLastName.Text = emp.LastName;
                dtpBirthDate.Value = emp.BirthDate;
            }



        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            empResult.FirstName = txtFirstName.Text;
            empResult.LastName = txtLastName.Text;
            empResult.BirthDate = dtpBirthDate.Value;
            
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult= DialogResult.Cancel;
            this.Close();
        }
    }
}
