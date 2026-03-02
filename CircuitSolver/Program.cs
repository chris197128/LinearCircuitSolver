using System;
using System.Runtime.InteropServices.Marshalling;


class Program
{
    static void Main(String[] args)
    {

        Console.WriteLine("Label nodes with incrementing integers, starting with 0 for the ground node.");
       
        Console.WriteLine("Enter the Number of Nodes: ");
        int NumNodes;
        while (!int.TryParse(Console.ReadLine(), out NumNodes))
        {
            Console.Write("Invalid. Try again: ");
        }

        Circuit circuit = new Circuit(NumNodes);

        Console.WriteLine("Enter the Number of Components: ");

        int NumComps;
        while (!int.TryParse(Console.ReadLine(), out NumComps))
        {
            Console.Write("Invalid. Try again: ");
        }

        int vsIndex = 0;


        for(int i = 0; i < NumComps; ++i)
        {
            Console.WriteLine("Component " + (i + 1) + ": Current Source (0), Voltage Source(1), Resistor(2): ");

            int type;
            while (!int.TryParse(Console.ReadLine(), out type))
            {
                Console.Write("Invalid. Try again: ");
            }



            if (type == 0)
            {
                
                Console.WriteLine("Enter Positive Current: ");
                double current;
                while (!double.TryParse(Console.ReadLine(), out current))
                {
                    Console.Write("Invalid. Try again: ");
                }

                Console.WriteLine("Enter Node 1 (Positive Current Flows From Node 1 to Node 2): ");
                int node1;
                while (!int.TryParse(Console.ReadLine(), out node1))
                {
                    Console.Write("Invalid. Try again: ");
                }


                Console.WriteLine("Enter Node 2 (Positive Current Flows From Node 1 to Node 2): ");
                int node2;
                while (!int.TryParse(Console.ReadLine(), out node2))
                {
                    Console.Write("Invalid. Try again: ");
                }



                CurrentSource c = new CurrentSource(node1, node2, current);
                circuit.AddComponent(c);

            }
            else if(type == 1)
            {
                
                Console.WriteLine("Enter Positive Voltage: ");
                double voltage;
                while (!double.TryParse(Console.ReadLine(), out voltage))
                {
                    Console.Write("Invalid. Try again: ");
                }

                Console.WriteLine("Enter Node 1 (Negative Terminal of Positive Voltage Source): ");
                int node1;
                while (!int.TryParse(Console.ReadLine(), out node1))
                {
                    Console.Write("Invalid. Try again: ");
                }

                Console.WriteLine("Enter Node 2 (Positive Terminal of Positive Voltage Source): ");
                int node2;
                while (!int.TryParse(Console.ReadLine(), out node2))
                {
                    Console.Write("Invalid. Try again: ");
                }

                VoltageSource c = new VoltageSource(node1, node2, voltage, vsIndex);
                circuit.AddComponent(c);
                ++vsIndex;

            }
            else if(type == 2)
            {
                Console.WriteLine("Enter Positive Resistance: ");
                double resistance;
                while (!double.TryParse(Console.ReadLine(), out resistance))
                {
                    Console.Write("Invalid. Try again: ");
                }

                Console.WriteLine("Enter Node 1: ");
                int node1;
                while (!int.TryParse(Console.ReadLine(), out node1))
                {
                    Console.Write("Invalid. Try again: ");
                }

                Console.WriteLine("Enter Node 2: ");
                int node2;
                while (!int.TryParse(Console.ReadLine(), out node2))
                {
                    Console.Write("Invalid. Try again: ");
                }

                Resistor c = new Resistor(node1, node2, resistance);
                circuit.AddComponent(c);

            }
            else
            {
                Console.WriteLine("Pick a Valid Component Type");
            }



        }

        CircuitSolver solver = new CircuitSolver(circuit);
        double[] ans = solver.Solve();

        for(int i = 0; i < NumNodes - 1; ++i)
        {
            Console.WriteLine("V" + (i + 1) + ": " + ans[i]);
        }



    }
}
