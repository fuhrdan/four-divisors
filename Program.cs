//*****************************************************************************
//** 1390. Four Divisors                                            leetcode **
//*****************************************************************************
//** Factors quietly gathered, counted with care                             **
//** Only four may stand in the divisor’s glare                              **
//** Until roots are checked and excess is barred                            **
//** Returning their sum, swift, precise, and hard                           **
//*****************************************************************************

int sumFourDivisors(int* nums, int numsSize) {
    int retnum = 0;
    int idx = 0;

    for(idx = 0; idx < numsSize; idx++)
    {
        int num = nums[idx];
        int divisorCount = 0;
        int divisorSum = 0;
        int limit = (int)sqrt((double)num);
        int i = 0;

        for(i = 1; i <= limit; i++)
        {
            if(num % i == 0)
            {
                int other = num / i;

                if(i == other)
                {
                    divisorCount += 1;
                    divisorSum += i;
                }
                else
                {
                    divisorCount += 2;
                    divisorSum += i + other;
                }

                if(divisorCount > 4)
                {
                    break;
                }
            }
        }

        if(divisorCount == 4)
        {
            retnum += divisorSum;
        }
    }

    return retnum;
}