//Crear una aplicacion que guarde los registros de notas de 25 estudiantes
/*Debe presentar un menu:
1.Agregar
2. Mostrar
3. Mostrar los 3 primeros lugares
4. Mostrar las notas en orden descendente
5. Salir*/

using System.Runtime.InteropServices;

int[] notas = new int[25];

/*Agregar*/
int opcion = 0;
while (opcion != 5)
{
    Console.WriteLine("Menu:");
    Console.WriteLine("1. Agregar");
    Console.WriteLine("2. Mostrar");
    Console.WriteLine("3. Mostrar los 3 primeros lugares");
    Console.WriteLine("4. Mostrar las notas en orden descendente");
    Console.WriteLine("5. Salir");
    Console.Write("seleccione una opcion del menu:");
    opcion = int.Parse(Console.ReadLine()!);
}
//Mostrar

//3 primeros lugares

//Mostrar descendenete