using System;

public class Circuit
{	
	public int NodeCount { get; }
	public List<Component> Components { get; }

	public Circuit(int nodeCount)
	{
		NodeCount = nodeCount;
		Components = new List<Component>();
	}

	public void AddComponent(Component component)
	{
		Components.Add(component);
	}

}
