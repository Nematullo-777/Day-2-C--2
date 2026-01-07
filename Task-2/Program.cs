
int n = Convert.ToInt32(Console.ReadLine());
int[] arr = new int[n];


for (int i = 0; i < n; i++)
{
    arr[i] = Convert.ToInt32(Console.ReadLine());
}

int product = 1;

for (int i = 0; i < n; i++)
{
    product *= arr[i];

    if (arr[i] < 0){
        Console.Write("(" + arr[i] + ")");
    }
    else
    {
        Console.Write(arr[i]);
    }

    if (i != n - 1){
        Console.Write("*");
    }
}

Console.Write("=" + product);