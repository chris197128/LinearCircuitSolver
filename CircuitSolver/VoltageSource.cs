using System;

class VoltageSource : Component
{
	public double Voltage { get; }
	public int SourceIndex { get; }
	//Node2 is the positive terminal, Node1 is negative

	//sourceIndex = 0 for the first element, making the index in the overall array (# of nodes + sourceIndex)
	public VoltageSource(int node1, int node2, double voltage, int sourceIndex)
		:base (node1, node2)
	{
		Voltage = voltage;
		SourceIndex = sourceIndex;
	}

    public override void Stamp(double[,] G, double[] b, int NodeCount)
    {
		int row = NodeCount + SourceIndex;
		

		if(Node1 != 0)
		{
			//add the current due to the voltage source from the equation used for Node1
			G[Node1 - 1, row] += 1;
			//add the voltage of Node1 to the equation used for the current (this equation is just used to relate the voltages of Node1 and Node2)
			
			//thiink this should be -
			G[row, Node1 - 1] -= 1;
		}

		if(Node2 != 0)
		{
			//subtract the current due to the voltage source from the equation used for Node2
			G[Node2 - 1, row] -= 1;
            //subtract the voltage of Node2 to the equation used for the current (this equation is just used to relate the voltages of Node1 and Node2)
            
			//think this should be +
			G[row, Node2 - 1] += 1;
		}

		b[row] = Voltage;

    }
}
