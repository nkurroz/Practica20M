//Crear una aplicacion que guarde los registros de notas de 25 estudiantes
/*Debe presentar un menu:
1.Agregar
2. Mostrar
3. Mostrar los 3 primeros lugares
4. Mostrar las notas en orden descendente
5. Salir*/

int[] notas = new int[25];

/*Agregar*/

//Mostrar

//3 primeros lugares
for (int i =0; i < notas.Length; i++)
{
    for (int j = 0; j < notas.Length - 1; j++)
    {
        if (notas[j] < notas[j + 1])
        {
            int temp = notas[j];
            notas[j] = notas[j + 1];
            notas[j + 1] = temp;
        }
    }
}
//Mostrar descendenete