
int n = Convert.ToInt32(Console.ReadLine());
int[] arr = new int[n];

for (int i = 0; i < n; i++)
{
    arr[i] = Convert.ToInt32(Console.ReadLine());
}

int max = arr[0];
int index = 0;

for (int i = 1; i < n; i++)
{
    if (arr[i] > max)
    {
        max = arr[i];
        index = i;
    }
}

Console.WriteLine(index);