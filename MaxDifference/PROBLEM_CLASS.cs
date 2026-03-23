using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Problem
{
	// *****************************************
	// DON'T CHANGE CLASS OR FUNCTION NAME
	// YOU CAN ADD FUNCTIONS IF YOU NEED TO
	// *****************************************
	public static class PROBLEM_CLASS
	{
		#region YOUR CODE IS HERE 

		//Your Code is Here:
		//==================
		/// <summary>
		/// Find max dissrence between two elements (A[i], A[j]) where j > i 
		/// If not found, return 0
		/// </summary>
		/// <param name="N">Array size</param>
		/// <param name="A">Array of +ve integers</param>
		/// <returns>max difference (A[j] - A[i]) where j > i. If not found, return 0 </returns>
		static public int RequiredFunction(int N, int[] A)
		{
			//REMOVE THIS LINE BEFORE START CODING
			//throw new NotImplementedException();
			int S = 0;
			int E = N - 1;
			if (N <= 1) return 0;
			if (N == 2 && A[0] > A[1]) return 0;
			if (N == 2 && A[0] < A[1]) return A[1] - A[0];
			int M = (S + E) / 2;
            //int min, max;
            //(min, max) =maxDiff(A, S, E, M);
            //if (min <1 || max <1) return 0;


            //(int min, int max, int maxDiff) = maxDiff2(A, 0, N - 1);

            //if (maxDiff < 0) return 0;
            //return maxDiff;
            //int min, max, dif;
            //(min, max, dif) = maxDiff3(A, S, E);
            //return dif;
            int min, max, dif;
            (min,max,dif) = maxDiff4(A, S, E);
            return dif;
        }

        static (int, int, int) maxDiff4(int[] A, int S, int E)
        {
            if (S == E)
            {
                return (A[S], A[S], 0);
            }
            int m = (S + E) / 2;
            int minL, maxL, diffL;
            (minL, maxL, diffL) = maxDiff4(A, S, m);
            int minR, maxR, diffR;
            (minR, maxR, diffR) = maxDiff4(A, m + 1, E);
            int globalDif = maxR - minL;

            int globalMax, globalMin;
            if (minL < minR) globalMin = minL;
            else globalMin = minR;
            if (maxL > maxR) globalMax = maxL;
            else globalMax = maxR;
            if (diffL >= diffR && diffL >= globalDif)
            {
                return (globalMin, globalMax, diffL);
            }
            if (diffR >= diffL && diffR >= globalDif)
            {
                return (globalMin, globalMax, diffR);
            }
            if (globalDif >= diffL && globalDif >= diffR) { return (globalMin, globalMax, globalDif); }


            return (0, 0, 0);

        }

        static (int , int , int ) maxDiff3(int[] A, int S, int E)
        {
            if (S == E)
            {
                return (A[S], A[S], 0);
            }
            int m = (S + E) / 2;
            int minL, maxL, diffL;
            (minL,maxL,diffL)= maxDiff3(A, S, m);
            int minR, maxR, diffR;
            (minR, maxR, diffR) = maxDiff3(A, m + 1, E);
            int globalDif = maxR - minL;
            if (diffL >= diffR && diffL >= globalDif)
            {
                if (diffL == diffR)
                {
                    if (minL <= minR && maxL >= maxR)
                        return (minL, maxL, diffL);
                    else if (minR <= minL && maxL >= maxR)
                        return (minR, maxL, diffL);
                    if (maxR > maxL) return (minL, maxR, diffL);

                }
                else
                    return (minL, maxL, diffL);

            }
            if (diffR >= diffL && diffR >= globalDif)
            {
                

                return (minR, maxR, diffR);

            }
            if (globalDif >= diffL && globalDif >= diffR)
            {
                //if(minL > maxL)
                    //return (minL, maxR, globalDif);

                return (minL, maxR, globalDif);

            }


            return (0,0,0);
        }


        
        #endregion
    }


}

