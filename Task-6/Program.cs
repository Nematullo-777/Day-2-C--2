
int n = Convert.ToInt32(Console.ReadLine());
int[] arr = new int[n];

for (int i = 0; i < n; i++)
{
    arr[i] = Convert.ToInt32(Console.ReadLine());
}

int count = 0;

for (int i = 1; i < n - 1; i++)
{
    if (arr[i] > arr[i - 1] && arr[i] > arr[i + 1])
    {
        count++;
    }
}

Console.WriteLine(count);