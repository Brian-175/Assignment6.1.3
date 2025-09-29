class Program
{
    static void Main(string[]args)
    {
        int[] nums = {0, 1, 0, 3, 12};
        for (int i = 0; i < nums.Length; i++)
        {
            Console.Write(nums[i] + " ");
            
        }
        Console.WriteLine();

        int currentNums = 0;

        for (int i = 0; i < nums.Length; i++)
        {
            if (nums[i] != 0)
            {
                nums[currentNums] = nums[i];
                currentNums++;
            }
        }

        while (currentNums < nums.Length)
        {
            nums[currentNums] = 0;
            currentNums++;
        }

        for (int i = 0; i < nums.Length; i++)
        {
            Console.Write(nums[i] + " ");
            
        }


    }
}
