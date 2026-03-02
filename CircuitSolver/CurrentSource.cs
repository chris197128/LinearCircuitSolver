using System;

class CurrentSource : Component
{
	public double Current { get; }
	
	//current is defined as positive entering Node1, leaving Node2
	public CurrentSource(int node1, int node2, double current)
		:base(node1, node2)
	{
		Current = current;
	}



    public override void Stamp(double[,] G, double[] b, int NodeCount)
    {
		if (Node1 != 0) b[Node1 - 1] -= Current;
		if(Node2 != 0) b[Node2 - 1] += Current;


    }
}
