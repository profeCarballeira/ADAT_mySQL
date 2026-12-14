# CRUD MVC Navegación
1. Crear carpetas Models, Controllers (con el contenido del proyecto anterios, cambiando NameSpace) y Views
1. Incluir (NuGet) librería MySql
1. En el Designer del formulario (cambio acceso NameSpace) introducir campos y botones (primero, último, siguiente...)
	> Buen momento para ver las propiedades TabIndex y TabStop de los campos. También el AcceptButton... del fromulario
1. Crear Lista de employees e indice como propiedades del formulario (y objeto Controlador)
1. Crear método ShowCurrentEmployee y CleraControls
1. En el formulario cargamos los empleados (loadEmployees) al inicio FormLoad
1. Poner con TODO donde tengo que actualizar el navegador (4 sitios)
1. Crear el navegador "UpdateNavigator"
1. Crear los eventos de los botones del navegador (Siguiente....)
1. Por último programa el botón "Ir a"

Para completar este CRUD se podría añadir un botón "insertar" y un botón "borrar" en linea con lo hecho en los proyectos anteriores (en el controlador ya tenemos programadas las operaciones)
También sería interesante contemplar la Ventana (número de registros en memoria) en el desplazamiento del navegador (al estilo de los scroll del móvil)
