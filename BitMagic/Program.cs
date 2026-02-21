using System.Diagnostics.Metrics;
using System.Runtime.ConstrainedExecution;
using static System.Runtime.InteropServices.JavaScript.JSType;

class BitMagic
{
    //Set K-th Bit - Left shift 1 by 'k' positions and use OR operator
    //Given two positive integer n and  k, set kth index bit of n.
    //Note: A bit is called set if it is 1.
    //Input: n = 4, k = 0; Output: 5
    //Input: n = 4, k = 2; Output: 4
    //This is same as left shifting 1 to kth position and perform a 'OR'; n | (1 << k)
    static int SetKthBit(int n, int k)
    {
        //to check if kth bit is set or not, we would do a AND(&) of n and 2^k.
        //2^k = 1 * 2^k = 1<<k (a << b = a * 2^b)

        return n | (1 << k);
    }

    //Unset K-th Bit - Left shift 1 by 'k' positions and use ~ operator
    //Given two positive integer n and  k, unset kth index bit of n.
    //Note: A bit is called unset if it is 0.
    //Input: n = 7, k = 1; Output: 5
    //This is same as left shifting 1 to kth position, doing a NOT, ~,  and perform a 'AND'; n & (~(1 << k))
    static int UnsetKthBit(int n, int k)
    {
        return n & (~(1 << k));
    }

    //Toggle K-th Bit - Left shift 1 by 'k' positions and use ^, XOR operator
    //Given two positive integer n and  k, Toggle kth index bit of n.
    //Input: n = 4, k = 1; Output: 6
    static int ToggleKthBit(int n, int k)
    {
        return n ^ (1 << k);
    }


    //Check K-th Bit - Left shift 1 by 'k' positions and use AND operator
    //Given two positive integer n and  k, check if the kth index bit of n is set or not.
    //Note: A bit is called set if it is 1.
    //Input: n = 4, k = 0; Output: false
    //Input: n = 4, k = 2; Output: true
    //Input: n = 500, k = 3; Output: false
    static bool CheckKthBit(int n, int k)
    {
        //to check if kth bit is set or not, we would do a AND(&) of n and 2^k.
        //2^k = 1 * 2^k = 1<<k (a << b = a * 2^b)

        return ((n & (1 << k)) != 0);

    }

    //Multiply a number by 2 using the left shift operator
    //Left shift by 1 position to get a number multipied by 2
    static int multiplyBy2(int n)
    {
        return n << 1;
    }

    //Divide a number by 2 using the right shift operator
    //Right shift by 1 position to get a number divided by 2
    static int dividedBy2(int n)
    {
        return n >> 1;
    }

    //Compute XOR from 1 to n (direct method)
    //The problem Compute XOR from 1 to n can be solved based on the following observations: n%4==0->n, 1->1, 2->n+1, 3-0.
    //Say x = n % 4.The XOR value depends on the value if x.
    //If, x = 0, then the answer is n.
    //x = 1, then answer is 1.
    //x = 2, then answer is n+1.
    //x = 3, then answer is 0.
    static int computeXOR(int n)
    {
        if (n % 4 == 0) return n;
        if (n % 4 == 1) return 1;
        if (n % 4 == 2) return n + 1;
        return 0;
    }

    //count no.of set bits
    static int countSetBits(int n)
    {
        //***Method 1.1: Brute Force : Perform a right shift on the given number to drop each bit.
        //Check if LSB is 1 by doing a & with 1, if yes, add to count.
        //TC: Time Complexity: O(k); Where k = number of bits in n
        //TC: Time Complexity: O(log n); because Number of bits=⌊log2​(n)⌋+1 (4 iterations)
        //When n = 12 (1100 in binary) take 4 iterations.
        //n & (n - 1) - removes the lowest (rightmost) set bit of n

        //int ans = 0;

        //while (n > 0)
        //{
        //    //n & 1 checks whether the last(rightmost) bit is 1

        //    if ((n & 1) == 1)
        //    {
        //        ans++;
        //    }

        //    //n >> 1 shifts all bits right (drops the last bit)
        //    n = n >> 1;
        //}

        //return ans;

        //***Method 1.1: Using Power of 2
        //Iterate from k to 0 , where k is the largest power of 2 such that pow(2, k) <= num .
        //And check if the Bitwise AND of num and pow(2, i) is greater than zero or not.
        //If it is greater than zero , Then i-th bit is set ,then increase the count by 1.

        int count = 0;
        int k = FindK(n);
        int val, x;

        // Iterating from largest power to 2 such that
        // pow(2,k) to 0
        for (int i = k; i >= 0; i--)
        {
            val = (int)Math.Pow(2, i);
            x = val & n;
            //x will store Bitwise AND of N & val

            if (x > 0)
            {
                count++;
            }
        }

        //return count of set bits
        return count;


        //**Method 2: Brian Kernighan’s algorithm: Optimal Method: n & (n-1);
        ///By performing n & (n-1), you will remove the right most set bit from number n;
        //The number of times you would have to perform this operation is the number of set bits the number has. 
        //TC = O(k)  → k = number of set bits in n
        //Best case: n is 0 → O(0) = O(1)
        //Worst case: n has all bits set → O(log n)

        //        | Method | Iterations / TC |
        //| ------------------------ | --------------------------- |
        //| `n >> 1` (classic shift) | 1 per bit → log₂(n) |
        //| `n & (n - 1)` (Kernighan) | 1 per set bit → k ≤ log₂(n) |


        //int ans = 0;

        //while (n > 0)
        //{
        //    n = n & (n - 1);
        //    ans++;

        //}

        //return ans;

    }

    // Function to find largest power of 2 such that; pow(2,k) <= N
    static int FindK(int n)
    {
        int k = 0;
        int i = 0;
        int val = (int)Math.Pow(2, i);

        while (val <= n)
        {
            k = i;
            i++;
            val = (int)Math.Pow(2, i);
        }
        return k;
    }

    //Power of 2
    //Given a non-negative integer n. You have to check if it is a power of 2 or not.
    //Input: n = 8; Output: true; Explanation: 8 is equal to 2 raised to 3 (23 = 8).
    static bool isPowerofTwo(int n)
    {
        //***Method 1: Power of 2 - will always have a single 1 in its binary representation.

        //bool ans = false;

        //if (countSetBits(n) == 1)
        //{
        //    return true;
        //}

        //return ans;

        //***Method 2: You can also find it by doing a n & (n-1); if its a power 2; its equal to 0
        //But this formula does not work for 0;

        return (n & (n - 1)) == 0;

    }

    // Position of rightmost set bit
    //The idea is to unset the rightmost bit of number n and XOR the result with n. Then the rightmost set bit in n will be the position of the only set bit in the result.
    //Note that if n is odd, we can directly return 1 as the first bit is always set for odd numbers.
    //Example: The number 20 in binary is 00010100, and the position of the rightmost set bit is 3.

    //00010100    &               (n = 20)
    //00010011                     (n-1 = 19)
    //-------------------
    //00010000    ^                (XOR result number with n)
    //00010100
    //-------------------
    //00000100 ------->  rightmost set bit will tell us the position

    static int positionOfRightmostSetBit(int n)
    {
        if (n == 0) return 0;

        // if the number is odd, return 1 (odd number always has a 1 in the end)

        if ((n & 1) != 0) return 1;

        //unset the rightmost bit of number n by &'ing n with (n-1); XOR the result with n
        //Then the rightmost set bit in n will be the position of the only set bit in the result.
        //Remember,  n & (n - 1) - removes the lowest (rightmost) set bit of n

        n = n ^ (n & (n - 1));

        int pos = 0;

        while (n > 0)
        {

            n = n >> 1;
            pos++;
        }

        return pos;

    }

    //Unique Number II - This is an extension of Single Number Question.
    //Given an array arr[] containing 2*n + 2 positive numbers, out of which 2*n numbers exist in pairs whereas only two number occur exactly once and are distinct.
    //Find the other two numbers. Return the answer in increasing order.
    //Input: arr[] = [1, 2, 3, 2, 1, 4]; Output: [3, 4]; Explanation: 3 and 4 occur exactly once.

    static int[] singleNum(List<int> arr)
    {
        int[] ans = new int[2];

        int n = arr.Count, s1 = 0, s2 = 0;

        int x = 0, y = 0;

        for (int i = 0; i < n; i++)
        {
            x ^= arr[i];
        }

        y = x & (-x);

        for (int i = 0; i < n; i++)
        {

            if ((arr[i] & y) == y)
            {
                s1 ^= arr[i];
            }

            else

                s2 ^= arr[i];
        }

        if (s1 <= s2)
        {
            ans[0] = s1;
            ans[1] = s2;
        }

        else
        {
            ans[0] = s2;
            ans[1] = s1;
        }

        return ans;
    }

    //Toggle bits in the given range
    //Given a non-negative number n and two values l and r.
    //The problem is to toggle the bits in the range l to r in the binary representation of n, i.e., to toggle bits from the lth least significant bit to the rth least significant bit (the rightmost bit as counted as the first bit).
    //https://www.geeksforgeeks.org/problems/toggle-bits-given-range0952/1
    //Input:n = 17 , l = 2 , r = 3; Output:23
    //Explanation:(17)10 = (10001)2.  After toggling all the bits from 2nd to 3rd position we get (10111)2 = (23)10
    static int toggleBits(int n, int l, int r)
    {
        //To toggle bits from l to r, we have to compute xor of n and a binary value x that has all bits set from l to r.
        //Because xor of any binary number N, with all 1s would toggle that number N.
        //To find out x, that has all bits set from l to r, we would do a; x = 2^r - 2^(l-1);
        //2^r = (1 << r) and 2^(l-1) = (1<<(l-1))
        //ans = n ^ (1 << r - 1<<(l-1));

        int ans = 0;

        ans = n ^ ((1 << r) - (1 << (l - 1)));

        return ans;
    }

    //Maximum AND Value
    //https://www.geeksforgeeks.org/problems/maximum-and-value2637/1
    //You are given an array arr[] of positive integers.
    //Your task is to find the maximum value that can be obtained by performing a bitwise AND operation on any two different elements in the array.
    //Input: arr[] = [4, 8, 12, 16]; Output: 8; Explanation: The pair {8, 12} has the maximum AND value of 8.

    static int findMaxAnd(List<int> arr)
    {
        int res = 0;

        //[4, 8, 12, 16];
        //[10, 12, 6, 2];

        //for (int bit = 3; bit >= 0; bit--)
        for (int bit = 31; bit >= 0; bit--)
        {
            //if we only send (1 << bit), the algo will forget the previous result we stored,
            //so we are sending, res | (1 << bit)

            int count = checkBit(arr, bit, res | (1 << bit));

            //if we see that there are atleast 2 elements with that bit set, we will set that bit in the result.
            if (count >= 2)
            {
                res = res | (1 << bit);
            }
        }

        return res;
    }

    //This function checks how many numbers in the array have a specific bit set
    static int checkBit(List<int> arr, int bit, int pattern)
    {
        int n = arr.Count;
        int count = 0;

        for (int i = 0; i < n; i++)
        {
            //Check if the array element has 1s at the exact same places as this pattern
            if ((arr[i] & pattern) == pattern)
            {
                count++;
            }
        }

        return count;
    }

    //Bit Difference
    //You are given two numbers a and b. The task is to count the number of bits needed to be flipped to convert a to b.
    static int countBitsFlip(int a, int b)
    {

        int xorValue = a ^ b;
        int count = countSetBits_V1(xorValue);
        return count;

    }

    static int countSetBits_V1(int n)
    {
        int ans = 0;

        while (n > 0)
        {
            n = n & (n - 1);
            ans++;
        }

        return ans;
    }
    static void Main(string[] args)
    {
        //int n = 4; int k = 1;
        //SetKthBit(n, k);

        //int n = 7; int k = 1;
        //UnsetKthBit(n, k);

        //int n = 4; int k = 1;
        //ToggleKthBit(n,k);

        //int n = 12;
        //multiplyBy2(n);

        //int n = 12;
        //dividedBy2(n);

        //int n = 5;
        //computeXOR(n);

        //int n = 4; int k = 0;
        //int n = 4; int k = 2;
        //int n = 500; int k = 3;
        //int n = 6; int k = 2;
        //bool set = CheckKthBit(n, k);

        //int n = 12;

        //int n = 9;
        //countSetBits(n);

        //int n = 20;
        //positionOfRightmostSetBit(n);

        //int n = 8;
        //int n = 10;
        //isPowerofTwo(n);

        //List<int> arr = [1, 2, 3, 2, 1, 4];
        //singleNum(arr);

        //List<int> arr = [4, 8, 12, 16];
        //List<int> arr = [4, 8, 16, 2];
        //List<int> arr = [10, 12, 6, 2];
        //findMaxAnd(arr);

        int a = 10, b = 20;
        countBitsFlip(a, b);

    }
}
