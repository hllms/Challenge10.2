using System.Diagnostics.Metrics;

namespace Challenge10._2
{
    public class Program
    {
        public static void MergeOnSort(int[] nums1, int m, int[] nums2, int n)
        {
            for (int i = 0; i < n; i++)
            {
                nums1[m + i] = nums2[i];
            }
            Array.Sort(nums1);
        }

        static void Main(string[] args)
        {
            int[] nums1 = new int[] { 1, 2, 3, 0, 0, 0 };
            int m = 3;
            int[] nums2 = new int[] { 2, 5, 6 };
            int n = 3;
            MergeOnSort(nums1, m, nums2, n);

            Console.WriteLine("[" + string.Join(", ", nums1) + "]");
        }
    }
}
