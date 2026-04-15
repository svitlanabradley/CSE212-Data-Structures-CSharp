public static class Arrays
{
    /// <summary>
    /// This function will produce an array of size 'length' starting with 'number' followed by multiples of 'number'.  For 
    /// example, MultiplesOf(7, 5) will result in: {7, 14, 21, 28, 35}.  Assume that length is a positive
    /// integer greater than 0.
    /// </summary>
    /// <returns>array of doubles that are the multiples of the supplied number</returns>
    /// 
    
    public static double[] MultiplesOf(double number, int length)
    {

        /// Step-by-step plan:
        /// 
        /// 1. Create new double array with 'length' size
        /// 2. Loop from i = 0 to i = 'length' - 1
        /// 3. For each [i] index compute the 'number' multiple of (i + 1)
        ///     multiple = number * (i + 1)
        ///         i = 0 => 1st multiple => number * 1
        ///         i = 1 => 2nd multiple => number * 2 .....
        /// 4. Add the computed multiple in the array at index [i]
        /// 5. Return the new array


        var result = new double[length];    // 1. Create new array
        for (int i = 0; i < length; i++)    // 2. Loop [i]
        {
            result[i] = number * (i + 1);   // 3. + 4. Compute + add result to array
        }
        return result;                      // 5. Return new array
    
    }

    /// <summary>
    /// Rotate the 'data' to the right by the 'amount'.  For example, if the data is 
    /// List<int>{1, 2, 3, 4, 5, 6, 7, 8, 9} and an amount is 3 then the list after the function runs should be 
    /// List<int>{7, 8, 9, 1, 2, 3, 4, 5, 6}.  The value of amount will be in the range of 1 to data.Count, inclusive.
    ///
    /// Because a list is dynamic, this function will modify the existing data list rather than returning a new list.
    /// </summary>
    public static void RotateListRight(List<int> data, int amount)
    {
        /// Step-by-step plan:
        /// 1. Determine the size of the list 
        /// 2. If amount == n, result is the same list => early return 
        /// 3. Compute the starting index of the section that will move to the front:  
        /// startIndex = n - amount
        ///    example:
        ///         data = {1,2,3,4,5,6,7,8,9}
        ///         amount = 3
        ///         startIndex = 9 - 3 = 6
        ///         elements at index 6,7,8 => {7,8,9}
        /// 4. Copy the last 'amount' elements by using GetRange(startIndex, amount)
        /// 5. Remove those elements from the data list by using RemoveRange(startIndex, amount).
        /// 6. Add them at the beginning by using InsertRange(0, movedPart).
        /// 7. The original list is now modified

        int n = data.Count;    // 1.

        if (amount == n)       // 2.
            return;

        int startIndex = n - amount;   // 3.

        List<int> movedPart = data.GetRange(startIndex, amount);  // 4.

        data.RemoveRange(startIndex, amount);   // 5.

        data.InsertRange(0, movedPart);     // 6.

    }
}
