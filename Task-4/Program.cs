
int n = Convert.ToInt32(Console.ReadLine());
int[] arr = new int[n];

for (int i = 0; i < n; i++)
{
    arr[i] = Convert.ToInt32(Console.ReadLine());
}

for (int i = 0; i < n; i++)
{
    int a = 0;

    for (int j = 0; j < n; j++)
    {
        if (arr[i] == arr[j])
        {
            a++;
        }
    }

    if (a == 1)
    {
        Console.Write(arr[i] + " ");
    }
}