//לאה וורמסר
//הסברים מפורטים על התרגילים בקובץ המצורף

#region ex1
static int[] GetMaxSubArray(int[] arr)
{
    if (arr == null || arr.Length == 0) return new int[0];
    int maxSoFar = arr[0];
    int currentSum = arr[0];
    int start = 0;
    int end = 0;
    int tempStart = 0;
    for (int i = 1; i < arr.Length; i++)
    {
        if (arr[i] > currentSum + arr[i])
        {
            currentSum = arr[i];
            tempStart = i;
        }
        else
        {
            currentSum += arr[i];
        }
        if (currentSum > maxSoFar)
        {
            maxSoFar = currentSum;
            start = tempStart;
            end = i;
        }
    }
    int length = end - start + 1;
    int[] result = new int[length];
    Array.Copy(arr, start, result, 0, length);
    return result;
}

#endregion

#region ex2

//התשובה בקובץ המצורף

#endregion

#region ex3
static int BinarySearch(int[] arr, int curLen, int x)
{
    int start = 0, end = curLen - 1, ans = -1;
    while (start <= end)
    {
        int mid = start + (end - start) / 2;
        if (arr[mid] > x)
        {
            end = mid - 1;
            ans = mid;
        }
        else
            start = mid + 1;
    }
    return ans;
}

static List<int> Ex3(LinkedList<int> list)
{
    if (list.Count == 0) return new List<int>();
    int[] arr = list.ToArray();
    int n = arr.Length;
    int[] tailsIndices = new int[n];
    int[] pre = new int[n];
    int len = 0;
    for (int i = 0; i < n; i++)
    {
        int start = 0, end = len - 1, pos = -1;
        while (start <= end)
        {
            int mid = (start + end) / 2;
            if (arr[tailsIndices[mid]] > arr[i]) { pos = mid; end = mid - 1; }
            else start = mid + 1;
        }
        if (pos != -1)
        {
            tailsIndices[pos] = i;
            if (pos > 0) pre[i] = tailsIndices[pos - 1];
            else pre[i] = -1;
        }
        else
        {
            if (len > 0) pre[i] = tailsIndices[len - 1];
            else pre[i] = -1;
            tailsIndices[len] = i;
            len++;
        }
    }
    List<int> result = new List<int>();
    int curr = tailsIndices[len - 1];
    while (curr != -1)
    {
        result.Add(arr[curr]);
        curr = pre[curr];
    }
    result.Reverse();
    return result;
}

#endregion

#region ex4
static int CountSubarraysWithSum(int[] arr, int X)
{
    Dictionary<int, int> prefixSums = new Dictionary<int, int>();
    int currentSum = 0;
    int count = 0;
    prefixSums[0] = 1;
    foreach (int num in arr)
    {
        currentSum += num;
        int target = currentSum - X;
        if (prefixSums.ContainsKey(target))
        {
            count += prefixSums[target];
        }
        if (prefixSums.ContainsKey(currentSum))
        {
            prefixSums[currentSum]++;
        }
        else
        {
            prefixSums[currentSum] = 1;
        }
    }
    return count;
}

#endregion

#region ex5
// התשובה בקובץ המצורף
#endregion