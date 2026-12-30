/*
Given a 2D integer array nums where nums[i] is a non-empty array of distinct positive integers, return the list of 
integers that are present in each array of nums sorted in ascending order.
 

Example 1:

Input: nums = [[3,1,2,4,5],[1,2,3,4],[3,4,5,6]]
Output: [3,4]
Explanation: 
The only integers present in each of nums[0] = [3,1,2,4,5], nums[1] = [1,2,3,4], 
and nums[2] = [3,4,5,6] are 3 and 4, so we return [3,4].
Example 2:

Input: nums = [[1,2,3],[4,5,6]]
 nums = [[1,2,3],[4,5,6]]
Output: []
Explanation: 
There does not exist any integer present both in nums[0] and nums[1], so we return an empty list [].
*/

public class Solution 
{
    public struct Number
{
    public int element { get; set; }
    public int countPovtor { get; set; }
}

static List<int> DecompeleteArray(int[][] arr)
{
    List<int> decomplArr = new List<int>();
    for (int i = 0; i < arr.Length; i++)
    {
        for (int j = 0; j < arr[i].Length; j++)
        {
            decomplArr.Add(arr[i][j]);
        }
    }
    return decomplArr;
}








    public IList<int> Intersection(int[][] nums) {
           //int[][] nums = new int[][] {
   //    new int[] { 3,1,2,4,5},
   //    new int[] { 1,2,3,4},
   //    new int[] { 3,4,5,6}
   //};


  // int[][] nums = new int[][] {
  //     new int[] { 1,2,3},
   //    new int[] { 4,5,6},
    //s   new int[] { 3,4,5,6}
   //};



   int countArray = nums.Length;
   int countNumsInArray = nums[0].Length;
//   Console.WriteLine(countNumsInArray);

   List<int> arr = DecompeleteArray(nums);
   arr.Sort();

   //for (int i = 0; i < arr.Count; i++)
   //{
   //    Console.WriteLine($"{i + 1} = {arr[i]} ");
   //}

   List<Number> numsRedacted = new List<Number>();

   int indexEuqel = 0;
   int elementToEuqel = arr[indexEuqel];
   int countPovtor = 0;

   for (int i = 0; i < arr.Count; i++)
   {
       if (elementToEuqel == arr[i])
       {
           countPovtor++;
         //  Console.WriteLine($"Element sovpal! {i}: {elementToEuqel} = {arr[i]}");
       }
       else
       {
           Number tempNum = new Number();
           tempNum.element = elementToEuqel;
           tempNum.countPovtor = countPovtor;
           numsRedacted.Add(tempNum);

          
           indexEuqel = i;

           countPovtor = 0;
           elementToEuqel = arr[indexEuqel];
           i--;
       }
   }

 
   Number lastNum = new Number();
   lastNum.element = elementToEuqel;
   lastNum.countPovtor = countPovtor;
   numsRedacted.Add(lastNum);

   //for (int i = 0; i < numsRedacted.Count; i++)
   //{
   //    Console.WriteLine($"Number = {numsRedacted[i].element}, countPovtor = {numsRedacted[i].countPovtor}");
   //}

   List<int> resultArr = new List<int>();
   for (int i = 0; i < numsRedacted.Count; i++)
   {
       if (numsRedacted[i].countPovtor == countArray)
       {
           resultArr.Add(numsRedacted[i].element);
       }
   }

   //for (int i = 0; i < resultArr.Count; i++)
   //{
   //    Console.WriteLine(resultArr[i]);
   //}

   return resultArr;
    }
}
