using System;

class Program
{
    static string alumnoCarnet = "";
    static string alumnoNombre = "";
    static string alumnoCarrera = "";
    static int alumnoCiclo = 0;
    static int alumnoEdad = 0;
    static bool alumnoRegistrado = false;

    static string profCodigo = "";
    static string profNombre = "";
    static string profFacultad = "";
    static string profEspecialidad = "";
    static int profMaterias = 0;
    static bool profRegistrado = false;

    static int capEstudiantes = 0, ocupEstudiantes = 0;
    static int capDocentes = 0, ocupDocentes = 0;
    static int capAdmin = 0, ocupAdmin = 0;
    static bool parqueosRegistrados = false;

    static string aulaCodigo = "";
    static string aulaEdificio = "";
    static int aulaCapacidad = 0;
    static int aulaEstudiantes = 0;
    static string aulaProyector = "";
    static string aulaAire = "";
    static bool aulaRegistrada = false;

    static string edifNombre = "";
    static int edifPisos = 0;
    static int edifAulas = 0;
    static string edifResponsable = "";
    static bool edifRegistrado = false;

    static void Main(string[] args)
    {
        int opcion = 0;
        do
        {
            Console.Clear();
            Console.WriteLine("UNIVERSIDAD CATÓLICA DE EL SALVADOR");
            Console.WriteLine("         Sistema Administrativo     ");
            Console.WriteLine("=========================================");
            Console.WriteLine("1. Administración de Alumnos");
            Console.WriteLine("2. Administración de Profesores");
            Console.WriteLine("3. Administración de Parqueos");
            Console.WriteLine("4. Administración de Aulas");
            Console.WriteLine("5. Administración de Edificios");
            Console.WriteLine("6. Salir");
            Console.WriteLine("=========================================");
            Console.Write("Seleccione una opción: ");

            if (int.TryParse(Console.ReadLine(), out opcion))
            {
                switch (opcion)
                {
                    case 1: MenuAlumnos(); break;
                    case 2: MenuProfesores(); break;
                    case 3: MenuParqueos(); break;
                    case 4: MenuAulas(); break;
                    case 5: MenuEdificios(); break;
                    case 6:
                        Console.WriteLine("Saliendo del sistema...");
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Intente de nuevo.");
                        Console.ReadKey();
                        break;
                }
            }
            else
            {
                Console.WriteLine("Debe ingresar un número válido.");
                Console.ReadKey();
            }
        } while (opcion != 6);
    }

    static void MenuAlumnos()
    {
        int op = 0;
        do
        {
            Console.Clear();
            Console.WriteLine("--- MÓDULO DE ALUMNOS ---");
            Console.WriteLine("1. Registrar alumno");
            Console.WriteLine("2. Consultar alumno");
            Console.WriteLine("3. Mostrar información registrada");
            Console.WriteLine("4. Regresar");
            Console.Write("Seleccione opción: ");

            if (int.TryParse(Console.ReadLine(), out op))
            {
                if (op == 1)
                {
                    Console.Clear();
                    Console.WriteLine("--- Registrar Alumno ---");

                    string nom = "";
                    while (nom == "")
                    {
                        Console.Write("Nombre completo: ");
                        string entrada = Console.ReadLine().Trim();
                        int pruebaNumero;

                        if (entrada == "")
                        {
                            Console.WriteLine("Error: El nombre no puede quedar vacío.");
                        }
                        else if (int.TryParse(entrada, out pruebaNumero))
                        {
                            Console.WriteLine("Error: El nombre no puede ser solo números.");
                        }
                        else
                        {
                            nom = entrada;
                        }
                    }

                    string car = "";
                    while (car == "")
                    {
                        Console.Write("Carnet: ");
                        car = Console.ReadLine()!.Trim();
                        if (car == "") Console.WriteLine("Error: El carnet no puede quedar vacío.");
                    }

                    string carre = "";
                    while (carre == "")
                    {
                        Console.Write("Carrera: ");
                        string entrada = Console.ReadLine().Trim();
                        int pruebaNumero;

                        if (entrada == "")
                        {
                            Console.WriteLine("Error: La carrera no puede quedar vacía.");
                        }
                        else if (int.TryParse(entrada, out pruebaNumero))
                        {
                            Console.WriteLine("Error: La carrera no puede ser solo números.");
                        }
                        else
                        {
                            carre = entrada;
                        }
                    }

                    int cic = 0;
                    while (cic < 1 || cic > 10)
                    {
                        Console.Write("Ciclo (1 a 10): ");
                        int.TryParse(Console.ReadLine(), out cic);
                        if (cic < 1 || cic > 10) Console.WriteLine("Error: El ciclo debe estar entre 1 y 10.");
                    }

                    int ed = 0;
                    while (ed <= 15)
                    {
                        Console.Write("Edad (mayor a 15): ");
                        int.TryParse(Console.ReadLine(), out ed);
                        if (ed <= 15) Console.WriteLine("Error: La edad debe ser mayor de 15 años.");
                    }

                    alumnoNombre = nom;
                    alumnoCarnet = car;
                    alumnoCarrera = carre;
                    alumnoCiclo = cic;
                    alumnoEdad = ed;
                    alumnoRegistrado = true;

                    Console.WriteLine("\n¡Alumno registrado con éxito!");
                    Console.ReadKey();
                }
                else if (op == 2)
                {
                    Console.Clear();
                    Console.WriteLine("--- Consultar Alumno ---");
                    if (alumnoRegistrado)
                    {
                        Console.WriteLine("No hay ningún alumno registrado aún.");
                    }
                    else
                    {
                        Console.Write("Ingrese carnet a buscar: ");
                        string busqueda = Console.ReadLine().Trim();
                        if (busqueda.ToLower() == alumnoCarnet.ToLower())
                        {
                            Console.WriteLine($"\nAlumno Encontrado:\nNombre: {alumnoNombre}\nCarrera: {alumnoCarrera}");
                        }
                        else
                        {
                            Console.WriteLine("Alumno no encontrado.");
                        }
                    }
                    Console.ReadKey();
                }
                else if (op == 3)
                {
                    Console.Clear();
                    Console.WriteLine("--- Información Registrada ---");
                    if (alumnoRegistrado)
                    {
                        Console.WriteLine($"Carnet: {alumnoCarnet}");
                        Console.WriteLine($"Nombre: {alumnoNombre}");
                        Console.WriteLine($"Carrera: {alumnoCarrera}");
                        Console.WriteLine($"Ciclo: {alumnoCiclo}");
                        Console.WriteLine($"Edad: {alumnoEdad}");
                    }
                    else
                    {
                        Console.WriteLine("No hay información registrada.");
                    }
                    Console.ReadKey();
                }
            }
        } while (op != 4);
    }

    static void MenuProfesores()
    {
        int op = 0;
        do
        {
            Console.Clear();
            Console.WriteLine("--- MÓDULO DE PROFESORES ---");
            Console.WriteLine("1. Registrar profesor");
            Console.WriteLine("2. Consultar profesor");
            Console.WriteLine("3. Mostrar información registrada");
            Console.WriteLine("4. Regresar");
            Console.Write("Seleccione opción: ");

            if (int.TryParse(Console.ReadLine(), out op))
            {
                if (op == 1)
                {
                    Console.Clear();
                    Console.WriteLine("--- Registrar Profesor ---");

                    string nom = "";
                    while (nom == "")
                    {
                        Console.Write("Nombre completo: ");
                        string entrada = Console.ReadLine().Trim();
                        int pruebaNumero;

                        if (entrada == "")
                        {
                            Console.WriteLine("Error: El nombre no puede quedar vacío.");
                        }
                        else if (int.TryParse(entrada, out pruebaNumero))
                        {
                            Console.WriteLine("Error: El nombre no puede ser solo números.");
                        }
                        else
                        {
                            nom = entrada;
                        }
                    }

                    Console.Write("Código: ");
                    string cod = Console.ReadLine().Trim();
                    Console.Write("Facultad: ");
                    string fac = Console.ReadLine().Trim();
                    Console.Write("Especialidad: ");
                    string esp = Console.ReadLine().Trim();

                    Console.Write("Cantidad de materias: ");
                    int mats = 0;
                    int.TryParse(Console.ReadLine(), out mats);

                    profNombre = nom;
                    profCodigo = cod;
                    profFacultad = fac;
                    profEspecialidad = esp;
                    profMaterias = mats;
                    profRegistrado = true;

                    Console.WriteLine("\n¡Profesor registrado con éxito!");
                    Console.ReadKey();
                }
                else if (op == 2)
                {
                    Console.Clear();
                    Console.WriteLine("--- Consultar Profesor ---");
                    if (!profRegistrado)
                    {
                        Console.WriteLine("No hay ningún profesor registrado.");
                    }
                    else
                    {
                        Console.Write("Ingrese código de profesor: ");
                        string busqueda = Console.ReadLine().Trim();
                        if (busqueda.ToLower() == profCodigo.ToLower())
                        {
                            Console.WriteLine($"\nProfesor Encontrado:\nNombre: {profNombre}\nEspecialidad: {profEspecialidad}");
                        }
                        else
                        {
                            Console.WriteLine("Profesor no encontrado.");
                        }
                    }
                    Console.ReadKey();
                }
                else if (op == 3)
                {
                    Console.Clear();
                    Console.WriteLine("--- Información Registrada ---");
                    if (profRegistrado)
                    {
                        Console.WriteLine($"Código: {profCodigo}");
                        Console.WriteLine($"Nombre: {profNombre}");
                        Console.WriteLine($"Facultad: {profFacultad}");
                        Console.WriteLine($"Especialidad: {profEspecialidad}");
                        Console.WriteLine($"Materias asignadas: {profMaterias}");
                    }
                    else
                    {
                        Console.WriteLine("No hay información registrada.");
                    }
                    Console.ReadKey();
                }
            }
        } while (op != 4);
    }

    static void MenuParqueos()
    {
        int op = 0;
        do
        {
            Console.Clear();
            Console.WriteLine("--- MÓDULO DE PARQUEOS ---");
            Console.WriteLine("1. Parqueo Estudiantes");
            Console.WriteLine("2. Parqueo Docentes");
            Console.WriteLine("3. Parqueo Administrativo");
            Console.WriteLine("4. Consultar disponibilidad");
            Console.WriteLine("5. Regresar");
            Console.Write("Seleccione opción: ");

            if (int.TryParse(Console.ReadLine(), out op))
            {
                if (op >= 1 && op <= 3)
                {
                    Console.Clear();
                    Console.WriteLine($"--- Configurar Parqueo Tipo {op} ---");

                    int cap = 0;
                    while (cap <= 0)
                    {
                        Console.Write("Capacidad total (mayor a 0): ");
                        int.TryParse(Console.ReadLine(), out cap);
                        if (cap <= 0) Console.WriteLine("La capacidad debe ser mayor que cero.");
                    }

                    int ocup = -1;
                    while (ocup < 0 || ocup > cap)
                    {
                        Console.Write($"Espacios ocupados (0 a {cap}): ");
                        int.TryParse(Console.ReadLine(), out ocup);
                        if (ocup < 0 || ocup > cap) Console.WriteLine("Los espacios ocupados no pueden ser negativos ni superar la capacidad.");
                    }

                    if (op == 1) { capEstudiantes = cap; ocupEstudiantes = ocup; }
                    else if (op == 2) { capDocentes = cap; ocupDocentes = ocup; }
                    else { capAdmin = cap; ocupAdmin = ocup; }

                    parqueosRegistrados = true;
                    Console.WriteLine("\n¡Datos del parqueo guardados!");
                    Console.ReadKey();
                }
                else if (op == 4)
                {
                    Console.Clear();
                    Console.WriteLine("--- Disponibilidad de Parqueos ---");
                    if (!parqueosRegistrados)
                    {
                        Console.WriteLine("Aún no se han configurado los parqueos.");
                    }
                    else
                    {
                        int dispEst = capEstudiantes - ocupEstudiantes;
                        Console.WriteLine($"\n[Parqueo Estudiantes] Ocupados: {ocupEstudiantes}/{capEstudiantes} | Disponibles: {dispEst}");
                        if (dispEst == 0) Console.WriteLine("--> ALERTA: ¡El Parqueo de Estudiantes está LLENO!");

                        int dispDoc = capDocentes - ocupDocentes;
                        Console.WriteLine($"[Parqueo Docentes] Ocupados: {ocupDocentes}/{capDocentes} | Disponibles: {dispDoc}");
                        if (dispDoc == 0) Console.WriteLine("--> ALERTA: ¡El Parqueo de Docentes está LLENO!");

                        int dispAdm = capAdmin - ocupAdmin;
                        Console.WriteLine($"[Parqueo Administrativo] Ocupados: {ocupAdmin}/{capAdmin} | Disponibles: {dispAdm}");
                        if (dispAdm == 0) Console.WriteLine("--> ALERTA: ¡El Parqueo Administrativo está LLENO!");
                    }
                    Console.ReadKey();
                }
            }
        } while (op != 5);
    }

    static void MenuAulas()
    {
        int op = 0;
        do
        {
            Console.Clear();
            Console.WriteLine("--- MÓDULO DE AULAS ---");
            Console.WriteLine("1. Registrar y Ver Aula");
            Console.WriteLine("2. Regresar");
            Console.Write("Seleccione opción: ");

            if (int.TryParse(Console.ReadLine(), out op))
            {
                if (op == 1)
                {
                    Console.Clear();
                    Console.WriteLine("--- Registrar Aula ---");
                    Console.Write("Código del Aula: ");
                    aulaCodigo = Console.ReadLine().Trim();
                    Console.Write("Edificio: ");
                    aulaEdificio = Console.ReadLine().Trim();

                    int cap = 0;
                    while (cap <= 0)
                    {
                        Console.Write("Capacidad del aula (mayor a 0): ");
                        int.TryParse(Console.ReadLine(), out cap);
                        if (cap <= 0) Console.WriteLine("La capacidad debe ser mayor que cero.");
                    }
                    aulaCapacidad = cap;

                    Console.Write("Cantidad de estudiantes asignados: ");
                    int.TryParse(Console.ReadLine(), out aulaEstudiantes);

                    string proy = "";
                    while (proy.ToLower() != "si" && proy.ToLower() != "no")
                    {
                        Console.Write("¿Tiene proyector? (Sí/No): ");
                        proy = Console.ReadLine().Trim();
                        if (proy.ToLower() != "si" && proy.ToLower() != "no")
                        {
                            Console.WriteLine("Error: Debe responder únicamente con 'Sí' o 'No'.");
                        }
                    }
                    aulaProyector = proy;

                    string aire = "";
                    while (aire.ToLower() != "si" && aire.ToLower() != "no")
                    {
                        Console.Write("¿Tiene Aire Acondicionado? (Sí/No): ");
                        aire = Console.ReadLine().Trim();
                        if (aire.ToLower() != "si" && aire.ToLower() != "no")
                        {
                            Console.WriteLine("Error: Debe responder únicamente con 'Sí' o 'No'.");
                        }
                    }
                    aulaAire = aire;

                    aulaRegistrada = true;

                    Console.Clear();
                    Console.WriteLine("--- Información del Aula Registrada ---");
                    Console.WriteLine($"Código: {aulaCodigo}");
                    Console.WriteLine($"Edificio: {aulaEdificio}");
                    Console.WriteLine($"Capacidad: {aulaCapacidad}");
                    Console.WriteLine($"Estudiantes Asignados: {aulaEstudiantes}");
                    Console.WriteLine($"Proyector: {aulaProyector}");
                    Console.WriteLine($"Aire Acondicionado: {aulaAire}");

                    int disponibles = aulaCapacidad - aulaEstudiantes;
                    if (disponibles < 0)
                    {
                        Console.WriteLine("\n¡ADVERTENCIA! La cantidad de estudiantes supera la capacidad del aula.");
                        Console.WriteLine($"Exceso de estudiantes: {Math.Abs(disponibles)}");
                    }
                    else
                    {
                        Console.WriteLine($"\nEspacios disponibles: {disponibles}");
                    }
                    Console.ReadKey();
                }
            }
        } while (op != 2);
    }

    static void MenuEdificios()
    {
        int op = 0;
        do
        {
            Console.Clear();
            Console.WriteLine("--- MÓDULO DE EDIFICIOS ---");
            Console.WriteLine("1. Registrar y Ver Edificio");
            Console.WriteLine("2. Regresar");
            Console.Write("Seleccione opción: ");

            if (int.TryParse(Console.ReadLine(), out op))
            {
                if (op == 1)
                {
                    Console.Clear();
                    Console.WriteLine("--- Registrar Edificio ---");

                    string nom = "";
                    while (nom == "")
                    {
                        Console.Write("Nombre del edificio: ");
                        string entrada = Console.ReadLine().Trim();
                        int pruebaNumero;

                        if (entrada == "")
                        {
                            Console.WriteLine("Error: El nombre no puede quedar vacío.");
                        }
                        else if (int.TryParse(entrada, out pruebaNumero))
                        {
                            Console.WriteLine("Error: El nombre no puede ser solo números.");
                        }
                        else
                        {
                            nom = entrada;
                        }
                    }
                    edifNombre = nom;

                    Console.Write("Número de pisos: ");
                    int.TryParse(Console.ReadLine(), out edifPisos);

                    Console.Write("Cantidad de aulas: ");
                    int.TryParse(Console.ReadLine(), out edifAulas);

                    Console.Write("Responsable del edificio: ");
                    edifResponsable = Console.ReadLine().Trim();

                    edifRegistrado = true;

                    Console.Clear();
                    Console.WriteLine("--- Información del Edificio ---");
                    Console.WriteLine($"Edificio: {edifNombre}");
                    Console.WriteLine($"Número de Pisos: {edifPisos}");
                    Console.WriteLine($"Cantidad de Aulas: {edifAulas}");
                    Console.WriteLine($"Responsable: {edifResponsable}");
                    Console.ReadKey();
                }
            }
        } while (op != 2);
    }
}