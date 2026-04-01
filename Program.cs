int option;
double calificacion;
double calificacion2;
double calificacion3;
double result;
int num;
int num2;
int suboption;
List<int> numbers = new List<int>();
List<string> tasks = new List<string>();
List<string> cities = new List<string>() { "Medellin", "Barranquilla", "Bogota", "Cartagena", "Cucuta" };
List<Students> students = new List<Students>();


while (true)
{
    Console.Write(@"
-- Centro de Entrenamiento Técnico ---
1.Nivel 1: Suma y validación numérica
2.Nivel 2: Cálculo y condicionales
3.Nivel 3: Manipulación de Cadenas
4.Nivel 4: Operaciones Lógicas (Calculadora)
5.Nivel 5: Análisis Numérico (Listas de enteros)
6.Nivel 6: Gestión de Tareas (Listas de cadenas)
7.Nivel 7: Arreglos y Búsqueda
8.Nivel 8: CRUD de Objetos (Listas de objetos)
9.Salir
INGRESE UNA OPCION PARA CONTINUAR 1/9: ");

    if (!int.TryParse(Console.ReadLine(), out option))
    {
        Console.WriteLine("Ingrese un valor valido");
    }

    switch (option)
    {
        case 1:
            Console.Write(@"
----BIENVENIDO AL NIVEL 1 ----
DAME UN NUMERO ENTERO: ");
            int number;
            int.TryParse(Console.ReadLine(), out number);
            Console.Write(@"
--------
DAME UN NUMERO ENTERO: ");
            int number2;
            int.TryParse(Console.ReadLine(), out number2);
            int resultado = number+number2;
            Console.WriteLine($"El resultado de tus numeros es: {resultado}");
            
            Console.WriteLine("FELICIDADES HAZ PASADO EL NIVEL 1!!");
            break;

        case 2:
            Console.Write(@"
----BIENVENIDO AL NIVEL 2 ----
DAME UNA CALIFICACION DEL 1 AL 5 (1/3):
");
            double.TryParse(Console.ReadLine(), out  calificacion);
            Console.WriteLine("DAME UNA CALIFICACION DEL 1 AL 5 (2/3):");
            double.TryParse(Console.ReadLine(), out calificacion2);
            Console.WriteLine("DAME UNA CALIFICACION DEL 1 AL 5 (3/3):");
            double.TryParse(Console.ReadLine(), out calificacion3);
            
            result = calificacion + calificacion2 + calificacion3;
            double avg = result / 3;
            if (avg <= 2.9)
            {
                Console.WriteLine($"TU PROMEDIO ES {avg} BAJO ESTAS REPROBADO");
            }else if (avg > 2.9 && avg <= 4 )
            {
                Console.WriteLine($"TU PROMEDIO ES {avg} MEDIO ESTAS APROBADO");
            }
            else
            {
                Console.WriteLine($"TU PROMEDIO ES {avg} SOBRESALIENTE");
            }

            Console.WriteLine("FELICIDADES HAZ PASADO EL NIVEL 2!!");
            break;
        case 3:
            
            Console.WriteLine("Escribe tu nombre:");
            string name = Console.ReadLine() ?? "";
            
            Console.WriteLine("Escribe tu apellido:");
            string lastName = Console.ReadLine() ?? "";
            
            Console.Write(@$"
BIENVENIDO {name} {lastName} HAZ PASADO EL NIVEL 3!!");
            break;
        case 4:
            Console.WriteLine("Escribe un numero que quieras operar:");
            int.TryParse(Console.ReadLine(), out num);
            
            Console.WriteLine(@$"Dame el operador por el cual deseas operar( * - + / ): ");
            char caracter = Console.ReadKey().KeyChar;
            Console.WriteLine();
            
            Console.WriteLine("Escribe un numero que quieras operar:");
            
            
            int.TryParse(Console.ReadLine(), out num2);

            if (caracter == '+')
            {
                result =  num + num2;
                Console.Write($@"
El resultado de tus numeros es:   {result}
FELICIDADES HAZ PASADO EL NIVEL 4!!");

            }else if (caracter == '-')
            {
                result =  num - num2;
                Console.Write($@"
El resultado de tus numeros es:  {result}
FELICIDADES  HAZ PASADO EL NIVEL 4!!");
            }else if (caracter == '*')
            {
                result =  num * num2;
                Console.Write($@"
El resultado de tus numeros es:  {result}
FELICIDADES HAZ PASADO EL NIVEL 4!!");
            }else if (caracter == '/')
            {
                result =  num / num2;
                Console.Write($@"
El resultado de tus numeros es:  {result}
FELICIDADES HAZ PASADO EL NIVEL 4!!");
            }
            break;
        case 5:
            numbers.Clear();
            
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine($"Escribe el número entero {i}:");
                if (int.TryParse(Console.ReadLine(), out num))
                {
                    numbers.Add(num);
                }
            }

            int acumulador = 0;
            int mayor = numbers[0];
            int menor  = numbers[0];
            foreach (int n in numbers)
            {
                acumulador += n;
                
                    if(n > mayor)
                    {
                        mayor = n;
                    }
                    if(n < menor)
                    {
                        menor = n;
                    }
            }
            
            Console.Write($@"
La suma total de tus numeros es: {acumulador} || NUMERO MENOR: {menor} || NUMERO MAYOR: {mayor}
FELICIDADES PASASTE EL NIVEL 5!!");
            break;
        case 6:
            Console.Clear();
            while (true)
            {
                Console.Write(@"
------------BIENVENIDO AL NIVEL 6---------------
1. Agregar Tareas
2. Ver Tareas
3. Eliminar Tareas
4. Salir
INGRESE UN NUMERO PARA CONTINUAR 1/4: ");
                int idCounter = 1;
                
                int.TryParse(Console.ReadLine(), out suboption);
                
                if (suboption == 1)
                {
                    Console.Write("Ingrese el nombre de la tarea que deseas añadir: ");
                    string task = Console.ReadLine() ?? "";
                    tasks.Add(task);
                    Console.WriteLine($"Tarea añadida correctamente: {task}");
                }else if (suboption == 2)
                {
                    if (tasks.Count == 0)
                    {
                        Console.WriteLine(@"------------NO HAY TAREAS PARA MOSTRAR----------");
                        continue;
                    }
                    
                    foreach ( string t in tasks)
                    {
                        Console.Write(@$"
------TAREAS AÑADIDAS--------
ID: {idCounter++} TAREA: {t}
");
                    }
                }else if (suboption == 3)
                {
                    Console.Clear();
                    if (tasks.Count == 0)
                    {
                        Console.WriteLine(@"------------NO HAY TAREAS PARA MOSTRAR----------");
                        continue;
                    }
                    foreach ( string t in tasks)
                    {
                        Console.Write(@$"
------TAREAS AÑADIDAS--------
ID: {idCounter++} TAREA: {t}
");
                    }
                    
                    Console.Write($"Seleccione el numero del ID de la tarea que desea borrar: ");
                    int.TryParse(Console.ReadLine(), out idCounter);
                    tasks.RemoveAt(idCounter - 1);

                    foreach (string t in tasks)
                    {
                        Console.Write(@$"
------TAREAS ACTUALIZADAS--------
ID: {idCounter--} TAREA: {t}
");
                    }
                }else if (suboption == 4)
                {
                    Console.Clear();
                    break;
                }
            
            }
                
            break;
        case 7:
            Console.Write(@"Ingresa una ciudad que desees buscar: ");
            string buscar = Console.ReadLine() ?? "";
            if (buscar == "")
            {
                Console.WriteLine(@"Digite una ciudad porfavor!! NO DEJAR VACIO ");
            }else if (!cities.Contains(buscar))
            {
                Console.WriteLine(@"La ciudad que buscas no se ha encontrado...");
            }else if (cities.Contains(buscar))
            {
                Console.WriteLine(@$"Ciudad Encontrada: {buscar}");
            }
            Console.Write(@"FELICIDADES HAZ PASADO EL NIVEL 7!!");
            break;
        case 8:
            while (true)
            {
                Console.Write(@"
============= BIENVENIDO AL NIVEL 8 =================
1. Registrar Alumnos
2. Ver Alumnos
3. Eliminar Alumnos
4. Salir
INGRESE UNA OPCION PARA CONTINUAR 1/4: ");
                int idCounter = 1;
                
                int.TryParse(Console.ReadLine(), out suboption);

                if (suboption == 1)
                {
                    Console.Clear();
                    Console.Write(@"Digite el nombre del estudiante que deseas registrar: ");
                    string student = Console.ReadLine() ?? "";

                    int age;
                    Console.Write(@"Digite la edad del estudiante que deseas registrar: ");
                    int.TryParse(Console.ReadLine(), out age);

                    
                    Console.Write(@"Digite el email del estudiante que deseas registrar: ");
                    string email = Console.ReadLine() ?? "";

                    students.Add(new Students(
                        idCounter++,
                        name: student,
                        age: age,
                        email: email
                        ));
                    Console.WriteLine($"El estudiante {student} ha sido registrado correctamente.");
                }else if (suboption == 2)
                {
                    Console.Clear();
                    foreach ( Students s in students)
                    {
                        Console.WriteLine(@$"
=========== ESTUDIANTES REGISTRADOS ==========
ID: {s.Id} NAME: {s.Name} AGE: {s.Age} EMAIL: {s.Email}
=================================
");
                        if (students.Count == 0)
                        {
                            Console.WriteLine(@$"
=========== ESTUDIANTES REGISTRADOS ==========
NO HAY ESTUDIANTES PARA MOSTRAR
=================================
");
                            continue;
                        }
                    }
                }else if (suboption == 3)
                {
                    Console.Clear();
                    foreach ( Students s in students)
                    {
                        Console.WriteLine(@$"
=========== ESTUDIANTES REGISTRADOS ==========
ID: {s.Id} NAME: {s.Name} AGE: {s.Age} EMAIL: {s.Email}
=================================
");
                    }
                        Console.Write("Seleccione el ID del estudiante que deseas borrar: ");
                        students.RemoveAt(idCounter - 1);
                        Console.Write("El estudiante se ha borrado correctamente.");
                        if (students.Count == 0)
                        {
                            Console.WriteLine(@$"
=========== ESTUDIANTES REGISTRADOS ==========
NO HAY ESTUDIANTES PARA MOSTRAR
=================================
");
                            continue;
                        }
                }else if (suboption == 4)
                {
                    Console.WriteLine("Saliendo del sistema.......");
                    Console.WriteLine("FELICIDADES HAZ PASADO EL NIVEL 9!!!!");
                    break;
                    
                }
            }
            break;
        case 9:
            Console.WriteLine("Saliendo del sistema....");
            return; 
        
        
    }
};

public class Students
{
    public int Id { get; set; }
    public string Name { get; set; }
    
    public int Age { get; set; }
    public string Email { get; set; }

    public Students(int id, string name, int age, string email)
    {
        Id = id;
        Name = name;
        Age = age;
        Email =  email;
    }
}

