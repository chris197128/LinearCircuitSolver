using System;

class Resistor : Component
{
	public double Resistance { get; }
	
	public Resistor(int node1, int node2, double resistance)
        : base(node1, node2)
	{
		Resistance = resistance;
		
	}

    public override void Stamp(double[,] G, double[] b, int NodeCount)
    {

		double g = 1.0 / Resistance;


		if (Node1 != 0) G[Node1 - 1, Node1 - 1] += g;
		if (Node2 != 0) G[Node2 - 1, Node2 - 1] += g;

		if (Node1 != 0 && Node2 != 0)
		{
			G[Node1 - 1, Node2 - 1] -= g;
			G[Node2 -1, Node1 - 1] -= g;
		}

    }
	
}
