using System;
using System.Diagnostics;
using System.Net.Sockets;

public class MatrixSolver
{


	public MatrixSolver()
	{
	}

	//adds m * row at index r2 to row at index r1
	private void AddOp(double[,] A, double[] b, double m, int r1, int r2)
	{
		int size = A.GetLength(1);
		for(int i = 0; i < size; ++i)
		{
			A[r1, i] += (m * A[r2, i]);
		}

		b[r1] += (m * b[r2]);

	}

	//multiples row r by m
	private void MultOp(double[,] A, double[] b, double m, int r)
	{
		int size = A.GetLength(1);

        for (int i = 0; i < size; ++i)
		{
			A[r, i] *= m;
		}
		b[r] *= m;
	}

	public void Solve(double[,] A, double[] b)
	{

		int size = b.Length;
		for(int i = 0; i < size; ++i)
		{
			MultOp(A, b, (1.0 / A[i, i]), i);

			for(int j = 0; j < size; ++j)
			{
				if(i != j)
				{
					AddOp(A, b, -A[j, i], j, i);
				}
			}

		}
		
		
	}
}
