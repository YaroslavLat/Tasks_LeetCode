/*
Given two integer arrays nums1 and nums2, return an array of their intersection. Each element in the result must appear as many 
times as it shows in both arrays and you may return the result in any order.

 

Example 1:

Input: nums1 = [1,2,2,1], nums2 = [2,2]
Output: [2,2]
Example 2:

Input: nums1 = [4,9,5], nums2 = [9,4,9,8,4]
Output: [4,9]
Explanation: [9,4] is also accepted.
*/



public class Solution 
{
     static List<int> BubbleSort(int[] arr)
  {
      List<int> retArr = new List<int>();

      for (int i = 0; i < arr.Length - 1; i++)
      {
          for (int j = 0; j < arr.Length - i - 1; j++)
          {
              if (arr[j] > arr[j + 1])
              {
                  int temp = arr[j];
                  arr[j] = arr[j + 1];
                  arr[j + 1] = temp;
              }
          }
      }

      for (int i = 0; i < arr.Length; i++)
      {
          retArr.Add(arr[i]);
      }


      return retArr;
      
  }


    public int[] Intersect(int[] nums1, int[] nums2) {
       //  int[] nums1 = { 4,9,5};
 //int[] nums2 = { 9,4,9,8,4};

 List<int> _n1 = BubbleSort(nums1);
 List<int> _n2 = BubbleSort(nums2);

 List<int> result =new List<int>();

 for (int i = 0; i < _n1.Count; i++)
 {
     Console.Write($"{i+1} = {_n1[i]} ");
 }
 Console.WriteLine();
 for (int i = 0; i < _n2.Count; i++)
 {
     Console.Write($"{i+1} = {_n2[i]} ");
 }


 if(_n1.Count < _n2.Count)
 {
     int startNum =0;
     for (int i = 0; i < _n1.Count; i++)
     {
         startNum = _n1[i];
         for (int j = 0; j < _n2.Count; j++)
         {
             if(startNum == _n2[j])
             {
                 result.Add(_n2[j]);
                 _n1.RemoveAt(i);
                 _n2.RemoveAt(j);
                 i--;
                 j--;
                 break;
             }
         }
     }
 }
 else
 {
     int startNum = 0;
     for (int i = 0; i < _n2.Count; i++)
     {
         startNum = _n2[i];
         for (int j = 0; j < _n1.Count; j++)
         {
             if (startNum == _n1[j])
             {
                 result.Add(_n1[j]);
                 _n2.RemoveAt(i);
                 _n1.RemoveAt(j);
                 i--;
                 j--;
                 break;
             }
         }
     }
 }


 Console.WriteLine("Final arr");
 for (int i = 0; i < result.Count; i++)
 {
     Console.Write($"{i + 1} = {result[i]} ");
 }




 int[] rA = new int[result.Count];
 result.CopyTo(rA);
 return rA;
    }
}
