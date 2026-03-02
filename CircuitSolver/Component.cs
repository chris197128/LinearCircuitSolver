using System;

public abstract class Component
{
	public int Node1 { get; }
	public int Node2 { get; }
	protected Component(int node1, int node2)
	{
		Node1 = node1;
		Node2 = node2;
	}

	public abstract void Stamp(double[,] G, double[] b, int NodeCount = 0);
	


	
}
