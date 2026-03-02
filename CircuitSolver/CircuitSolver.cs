using System;

public class CircuitSolver
{
	private Circuit circuit;	
	public CircuitSolver(Circuit circuit)
	{
		this.circuit = circuit;
	}

	public double[] Solve()
	{
		//subtract 1 for the ground node
		int nodeCount = circuit.NodeCount - 1;
		int voltageSourceCount = circuit.Components.OfType<VoltageSource>().Count();

		
		int size = nodeCount + voltageSourceCount;


		double [,] A = new double[size, size];
		double[] z = new double[size];

		foreach(Component c in circuit.Components)
		{
			if(c is VoltageSource vs)
			{
				vs.Stamp(A, z, nodeCount);
			}
			else
			{
				c.Stamp(A, z);
			}
		}

		MatrixSolver solver = new MatrixSolver();

		solver.Solve(A, z);

		return z;
		
	}
}
