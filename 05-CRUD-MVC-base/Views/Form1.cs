using _05_CRUD_MVC_base.Controllers;
using _05_CRUD_MVC_base.Models;


namespace _05_CRUD_MVC_base
{
    public partial class Form1 : Form
    {
        private readonly EmployeeController controladorEmp = new EmployeeController();
        public Form1()
        {
            InitializeComponent();
        }

        private void CargarDatos()
        {
            dgvEmployees.DataSource = null;
            dgvEmployees.DataSource = controladorEmp.GetAll();
            //mostrar en los campos el primer registro
            if (dgvEmployees.Rows.Count > 0)
                dgv2form(0);

        }
        private void btnCargar_Click(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void dgv2form(int indice)
        {
            if (indice >= 0 && indice < dgvEmployees.Rows.Count)
            {
                var row = dgvEmployees.Rows[indice];
                //insertar los datos del dgv en los campos (textox)
                txtID.Text = row.Cells["EmployeeID"].Value.ToString();
                txtName.Text = row.Cells["FirstName"].Value.ToString();
                txtLastName.Text = row.Cells["LastName"].Value.ToString();
                dtpBirthDate.Value = Convert.ToDateTime(row.Cells["BirthDate"].Value);
            }
        }

        private void dgvEmployees_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            dgv2form(e.RowIndex);
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            //borramos en base a lo que hay en el campo txtID
            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                MessageBox.Show("ID no válido");
                return;
            }

            int id = int.Parse(txtID.Text);
            if (controladorEmp.Delete(id))
                MessageBox.Show("Borrado correctamente");
            else
                MessageBox.Show("No se pudo borrar");

            //mostramos al usuario los datos actualizados
            CargarDatos();
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            Employee emp = new Employee
            {
                FirstName = txtName.Text,
                LastName = txtLastName.Text,
                BirthDate = dtpBirthDate.Value
            };
            if (controladorEmp.Insertar(emp))
                MessageBox.Show("Insertado correctamente");
            else
                MessageBox.Show("No se pudo insertar");

            //mostramos al usuario los datos actualizados
            CargarDatos();


        }

        private void btnModificar_Click(object sender, EventArgs e)
        {

            Employee emp = new Employee
            {
                EmployeeID = int.Parse(txtID.Text),
                FirstName = txtName.Text,
                LastName = txtLastName.Text,
                BirthDate = dtpBirthDate.Value
            };

            if (controladorEmp.Update(emp))
                MessageBox.Show("Empleado modificado");
            else
                MessageBox.Show("No se pudo modificar");

            //mostramos al usuario los datos actualizados
            CargarDatos();
        }
    }
}
