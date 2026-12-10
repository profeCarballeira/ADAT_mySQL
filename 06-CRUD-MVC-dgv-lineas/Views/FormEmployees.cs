using _06_CRUD_MVC_dgv_lineas.Controllers;
using _06_CRUD_MVC_dgv_lineas.Resources;
using _06_CRUD_MVC_dgv_lineas.Models;
using _06_CRUD_MVC_dgv_lineas.Views;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Resources;
using System.Text;
using System.Windows.Forms;

namespace _06_CRUD_MVC_dgv_lineas.Views
{
    public partial class FormEmployees : Form
    {
        private readonly EmployeeController empCtl = new EmployeeController();
        public FormEmployees()
        {
            InitializeComponent();
        }


        // establecer las columnas del dgv
        private void ConfigurarGrid()
        {
            dgvEmployees.AutoGenerateColumns = false;
            dgvEmployees.Columns.Clear();

            // columna de botón editar
            var colEdit = new DataGridViewImageColumn();
            colEdit.Name = "btnModify";
            colEdit.HeaderText = "Modificar";
            colEdit.Image = Resource1.edit24;
            colEdit.Width = 50;
            dgvEmployees.Columns.Add(colEdit);

            // columna de botón borrar
            var colDelete = new DataGridViewImageColumn();
            colDelete.Name = "btnDelete";
            colDelete.HeaderText = "Borrar";
            colDelete.Image = Resource1.delete24;
            colDelete.Width = 50;
            dgvEmployees.Columns.Add(colDelete);

            // Columna oculta ID
            var colId = new DataGridViewTextBoxColumn();
            colId.DataPropertyName = "EmployeeID";
            colId.Name = "EmployeeID";
            colId.Visible = false;
            dgvEmployees.Columns.Add(colId);

            // Nombre
            var colFirstName = new DataGridViewTextBoxColumn();
            colFirstName.DataPropertyName = "FirstName";
            colFirstName.HeaderText = "Nombre";
            dgvEmployees.Columns.Add(colFirstName);

            // Apellidos
            var colLastName = new DataGridViewTextBoxColumn();
            colLastName.DataPropertyName = "LastName";
            colLastName.HeaderText = "Apellidos";
            dgvEmployees.Columns.Add(colLastName);

            // Fecha nacimiento
            var colBirth = new DataGridViewTextBoxColumn();
            colBirth.DataPropertyName = "BirthDate";
            colBirth.HeaderText = "Fecha nacimiento";
            dgvEmployees.Columns.Add(colBirth);

        }

        private void CargarDatos()
        {
            dgvEmployees.DataSource = null;
            dgvEmployees.DataSource = empCtl.GetAll();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var frm = new FormEditEmployee())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    empCtl.Insertar(frm.empResult);
                    CargarDatos();
                }
            }
        }

        private void FormEmployees_Load(object sender, EventArgs e)
        {
            ConfigurarGrid();
            CargarDatos();
        }

        private void dgvEmployees_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex <1)
                return;
            var fila = dgvEmployees.Rows[e.RowIndex];
            int id = Convert.ToInt32(fila.Cells["EmployeeID"].Value);

            //Borrar
            if (dgvEmployees.Columns[e.ColumnIndex].Name == "btnDelete") {
                if (MessageBox.Show("¿Desear borrar este empleado?", "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes) {
                    empCtl.Delete(id);
                    CargarDatos();
                }
                return;
            }

            //Editar
            if (dgvEmployees.Columns[e.ColumnIndex].Name == "btnModify"){
                var emp = empCtl.GetById(id);
                if (emp == null) return;
                using (var frm = new FormEditEmployee(emp))
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        empCtl.Update(frm.empResult);
                        CargarDatos();
                    }
                }
                return;
            }
        }
    }
}
