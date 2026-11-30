# CRUD BASE EN UN DataGridView con modelo MVC
1. Interfaz: insertar controles y poner nombre y text
1. Crear carpetas Models, Views y Controllers
1. Arrastrar el formulario (Form1.cs) a la carpeta Views
1. Crear una clase que mapee la tabla Employees (get, set) en Models
1. En el controller (crear EmployeeController.cs) incluir el model (using)
1. Instalar (NuGet+using) MySql.Data.MySqlClient
1. Crear la cadena de conexión
1. Crear el método GetAll que devuelve una lista con todos los empleados
1. Incluir en el form los using (Modelo y controlador)
1. En el view (form) insertar como propiedad una instancia del EmployeeController
1. En el view (form) crear el método CargarDatos y asociar el handler del click de Cargar con ese método
1. En la vista crear el manejador del clic en el dgv par que cargue los datos en los campos
1. Creamos en el controlador el método Delete (int) "borrar usand la PK"
1. En loa vista asociar el botón "borrar" al manejador y usar "Delete" del controlador
1. En el método CargarDatos() hacer que se muestre en el formulario (textbox...) el primer registro
1. Creo el método insert en el controlador pasándole un Employee
1. En la vista asigno el botón insertar al manejador que lo invoca
1. Lo mismo con modificar en el controlador y la vista
1. Pequeños retoques diseño: 
    * textbox de id enable false
    * dgv: anchor top left right, autosizecolumnsmode = fill, multiselect = false
    * podríamos retocar el evento "selectionchange"
    * Resaltar la tupla completa (selectionmode->Fullrowselect)al seleccionar hacer click en el dgv
    * Queda por corregir error al hacer click en una celda y desplazar a otra tupla sin soltar ratón??