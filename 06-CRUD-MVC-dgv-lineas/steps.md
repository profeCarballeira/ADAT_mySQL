# CRUD MVC en DataGridView con Edit y Delete en linea
1. Crear las carpetas (modelo-vista-controlador). Puedo copiar y pegar del proyecto anterior
1. Me quedo con el código fuente de "Controllers" y "Models" (cambiando los Workspaces)
1. Insertar la librería (NuGET) MySql al proyecto
1. Crear un formulario en la carpeta Views (FormEmployees) y hacer su namespace _xxxxx.Views
1. Enlazar el comienzo del programa a este formulario
1. Borrar Form1 (ya no lo uso)
1. Añadimos un dgv y un Botón "Añadir" al FormEmployees
1. Añadimos en ese Form los using de Model y Controller y creamos un objeto controlador
1. Crearmos un método ConfigurarGrid() para formatear el DataGridView
1. Lanzar el ConfigurarGrid en el evento de Cargar "Load" el formulario
1. Crear un método CargarDatos y lanzarlo también desde el "Load"
1. Crear Formulario Edición/Alta Empleado (FormEditEmployee)
	* 3 label 2 textbox 1 DateTimePicker (format: Short) 2 botones
1. Unir el botón Añadir del formulario principal con FormEditEmployee
	* Acordarse de hacer un using del Model para acceder al FromEditEmplooyee
1. Crar una carpeta Resources
	* Meter los dos iconos: delete24.png y edit24.png
	* Crear un nuevo elemento Recursos (Resources1.cs) en la misma carpeta
		* Cambiar el namespaces _06_CRUD.....Resources
	* Crear dos elementos tipo imagen en el diseñador
	* Añadir "Resources" al namespace del fichero Resoources.Designer.cs
	* Crear un recurso de tipo "Image" con nombre delete24 y asociarlo a su fichero .png
	* Lo mismo con edit24....
	* Descomentar la parte correspondiente en el datagridview en ConfigurarGrid()
	* Acordarse de hacer el using de este Resources.
1. Crear un método en el controlador para obtener los datos de un empleado (GetById)
1. Programar el evento click del dataGridView
1. Controlar cuando se hace click en la columna de edición e invocar al formulario, pasándole los datos
1. Hacer lo mismo con el borrado
1. En el commit "diseño" añadidas algunas propiedades del dataGridView