// UN PROGRAMA QUE PIDE N NÚMEROS AL USUARIO Y LOS ALMACENA EN UN ARREGLO
//CALCULA INDICADORES


//Para poder ingresar todos los números N 
Console.Write("Cuántos números vas a ingresar?> ");
int cantidad = int.Parse(Console.ReadLine());

int[] nums = new int[cantidad];

for(int i=0; i < nums.Length; i++)
{
    Console.Write("Ingresa el valor" + (i + 1) + "> ");
        nums[i] = int.Parse(Console.ReadLine());
}


//Para hacer los cálculos
int cantidadPares = 0;
int cantidadImpares = 0;
int cantidadPositivos = 0;
int cantidadNegativos = 0;

double sumaNumeros = 0;


// CÁLCULOS
for(int k = 0; k<nums.Length; k++)
{
    //PAR / IMPAR
    if (nums[k] % 2 == 0)
    {
        cantidadPares++;
    }else
    {
        cantidadImpares++;
    }

    // POSITIVOS / NEGATIVOS

    if (nums[k] < 0)
    {
        cantidadNegativos++;
    }
    else
    {
        cantidadPositivos++;
    }

    // PROMEDIO 
    sumaNumeros = sumaNumeros + nums[k];
}

double promedio = sumaNumeros / nums.Length;
int mayoresPromedio = 0;
int menoresPromedio = 0;

for(int m = 0; m < nums.Length; m++)
{
    if(nums[m] >= promedio)
    {
        mayoresPromedio++;
    }else
    {
        menoresPromedio++;
    }
}

Console.WriteLine("Números positivos: " + cantidadPositivos);
Console.WriteLine("Números negativos: " + cantidadNegativos);
Console.WriteLine("Números Pares: " + cantidadPares);
Console.WriteLine("Números Impares: " + cantidadImpares);
Console.WriteLine("");
Console.WriteLine("Promedio: " + promedio);
Console.WriteLine("Mayores al promedio: " + mayoresPromedio);
Console.WriteLine("Menores al promedio: " + menoresPromedio);




