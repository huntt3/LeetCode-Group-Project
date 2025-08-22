/*****************************************************************************************************************************************
 * Name: Trevor Hunt, Anna Moorhead, Leonie Troeger, Ben Klein                                                                           *
 * email: huntt3@mail.uc.edu, moorheaa@mail.uc.edu, troegele@mail.uc.edu, kleinbw@mail.uc.edu                                            *
 * Assignment: Final Project                                                                                                             *
 * Course: IS 3050                                                                                                                       *
 * Semester/Year: Fall 2023                                                                                                              *
 * Brief Description: Choose a leetcode problem and provides a test case and solution.                                                   *
 * Citations: https://stackoverflow.com/questions/18033938/system-int32-displaying-instead-of-array-elements, https://openai.com/chatgpt *                                                                                                 *
 *****************************************************************************************************************************************/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Group10_FinalProject
{
    public partial class index : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)    //On load hide all solutions
        {
            divHardSolution.Visible = false;
            divMedium1Solution.Visible = false;
            divMedium2Solution.Visible = false;
            divEasySolution.Visible = false;

        }

        protected void cmdChooseProblem_Click(object sender, EventArgs e)
        {
            if (ddlChooseProblem.SelectedValue == "1")                      //If easy problem is picked
            {
                divEasySolution.Visible = true;                             //unhide
                string[] easyInputArray = { "flower", "flow", "flight" };   //Leetcode inputs
                lblEasyResult.Text = LongestCommonPrefix1(easyInputArray);  //Call method and make texts

            }
            else if (ddlChooseProblem.SelectedValue == "2")     //if medium problem 1 is picked
            {
                divMedium1Solution.Visible = true;
                int[] medium1Nums = {5, 7, 7, 8, 8, 10};
                int medium1Target = 8;
                lblMedium1Result.Text = string.Join(",", SearchRange(medium1Nums, medium1Target));  //Call method and turn resultant array into a string with commas inbetween
            }
            else if (ddlChooseProblem.SelectedValue == "3")     //if medium problem 2 is picked
            {
                divMedium2Solution.Visible = true;
                int n = 12;
                int k = 3;
                lblMedium2Result.Text =  KthFactor(n, k).ToString();
            }
            else if (ddlChooseProblem.SelectedValue == "4")     //if hard problem is picked
            {
                divHardSolution.Visible = true;
                int[] hardInputArray1 = { 1, 3 };
                int[] hardInputArray2 = { 2 };
                lblHardResult.Text = FindMedianSortedArrays(hardInputArray1, hardInputArray2).ToString();
            }
        }

        //Easy Problem

        /// <summary>
        /// This code will determine if there are any common prefixes between words and will display the results if any.
        /// </summary>
        /// <param name="strs"> is the parameter is determine if there is any common prefixed between the words </param>
        /// <returns> It will return the any identical prefixes and state what it is</returns>
        public static string LongestCommonPrefix1(string[] strs)
        {
            int minLength = strs.Min(e => e.Length);
            string res = strs.First(e => e.Length == minLength);

            foreach (string str in strs)
            {
                for (int j = 0; j < minLength; j++)
                {
                    if (str[j] != res[j])
                    {
                        minLength = j; break;
                        //if (minLength == 0) return "";
                    }
                }
            }

            return res.Substring(0, minLength);
        }


        //Medium Problem 1

        /// <summary>
        /// This code will find first and last position of element in sorted array.
        /// </summary>
        /// <param name="nums"> array of integers sorted in non-decreasing order</param>
        /// <param name="target"> target value and if it is not found in the array, it will return [-1,-1]</param>
        /// <returns> starting and ending position of a target value</returns>
        private static int[] SearchRange(int[] nums, int target)
        {
            int[] result = new int[2] { -1, -1 };

            if (nums.Length == 0)
            {
                return result;
            }

            int leftIndex = FindLeftIndex(nums, target);
            int rightIndex = FindRightIndex(nums, target);

            result[0] = leftIndex;
            result[1] = rightIndex;

            return result;
        }

        /// <summary>
        /// Find rightmost target
        /// </summary>
        /// <param name="nums"></param>
        /// <param name="target"></param>
        /// <returns>ending position of target value</returns>
        private static int FindRightIndex(int[] nums, int target)
        {
            int left = 0;
            int right = nums.Length - 1;
            int index = -1;

            while (left <= right)
            {
                int mid = left + (right - left) / 2;

                if (nums[mid] <= target)
                {
                    left = mid + 1;
                }
                else
                {
                    right = mid - 1;
                }

                if (nums[mid] == target)
                {
                    index = mid;
                }
            }

            return index;
        }

        /// <summary>
        /// Find leftmost target
        /// </summary>
        /// <param name="nums"></param>
        /// <param name="target"></param>
        /// <returns>starting position of target value</returns>
        private static int FindLeftIndex(int[] nums, int target)
        {
            int left = 0;
            int right = nums.Length - 1;
            int index = -1;

            while (left <= right)
            {
                int mid = left + (right - left) / 2;

                if (nums[mid] >= target)
                {
                    right = mid - 1;
                }
                else
                {
                    left = mid + 1;
                }

                if (nums[mid] == target)
                {
                    index = mid;
                }
            }

            return index;
        }

        //Medium Problem 2

        /// <summary>
        /// Find the kth factor of n
        /// </summary>
        /// <param name="n"></param>
        /// <param name="k"></param>
        /// <returns>kth factor of n or -1 if n does not have k factors</returns>
        public int KthFactor(int n, int k)
        {
            int count = 0;

            // Iterate through all numbers from 1 to n
            for (int i = 1; i <= n; i++)
            {
                // Check if i is a factor of n
                if (n % i == 0)
                {
                    count++;

                    // If the count reaches k, return the current factor
                    if (count == k)
                    {
                        return i;
                    }
                }
            }

            // If we reach here, it means n has less than k factors
            return -1;
        }

        //Hard Problem

        /// <summary>
        /// Given two sorted arrays nums1 and nums2 of size m and n respectively, return the median of the two sorted arrays.
        /// </summary>
        /// <param name="nums1"></param>
        /// <param name="nums2"></param>
        /// <returns>Median of two sorted arrays</returns>
        public double FindMedianSortedArrays(int[] nums1, int[] nums2)
        {
            int totalLength = nums1.Length + nums2.Length;      //determine total length
            double half = totalLength / 2;
            int[] nums3 = nums1.Concat(nums2).ToArray();        //combine inputs into new array
            Array.Sort(nums3);                                  //sort new array
            if (totalLength % 2 == 1)                           //If odd number of integers, just return the middle one
            {
                return nums3[(int)Math.Ceiling(half)];
            }
            else                                                //If even number of integers, return the average of the two in the middle
            {
                int lower = (int)Math.Floor(half) - 1;
                int upper = lower + 1;
                double value = (double)nums3[upper] / 2 + (double)nums3[lower] / 2;
                return value;
            }
        }
    }
}


