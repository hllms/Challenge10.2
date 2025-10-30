using System.Diagnostics.Metrics;

namespace Challenge10._2
{
    public class Program
    {
        public static int[] MergeOnSort(int[] nums1, int[] nums2)
        {
            int counter = 0;
            for (int i = 0; i < nums1.Length && counter < nums2.Length; i++)
            {
                if (nums1[i] != 0)
                {
                    continue;
                }
                else
                {
                    nums1[i] = nums2[counter];
                    counter++;
                }
            }
            Array.Sort(nums1);
            return nums1;
        }

        static void Main(string[] args)
        {
            int[] nums1 = new int[] { 1, 2, 3, 0, 0, 0 };
            int[] nums2 = new int[] { 2, 5, 6 };

            int[] merged = MergeOnSort(nums1, nums2);

            Console.WriteLine("[" + string.Join(", ", merged) + "]");
        }
    }
}
