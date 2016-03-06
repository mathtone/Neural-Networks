using Mathtone.Terminal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestConsole {
	class Program : UserInteractiveApplication {
		static void Main(string[] args) {
			new Program().Run(args);
		}

		[Command("go")]
		void Go() {

		}

		[Command("q", "quit")]
		void Quit() {
			base.Exit();
		}
	}



	//public class NeuronInput {
	//	public double Weight { get; set; }
	//	public double Value { get; set; }
	//}

	//public abstract class Neuron {

	//	protected static Random random = new Random();

	//	public double[] InputWeights { get; protected set; }
	//	public double Output { get; private set; }

	//	public Neuron(int inputs) {
	//		this.InputWeights = new double[inputs];
	//		Scramble();
	//	}

	//	public double Compute(double[] inputs) {
	//		return Output = OnCompute(inputs);
	//	}

	//	protected abstract double OnCompute(double[] inputs);

	//	public void Scramble() {
	//		var l = InputWeights.Length;
	//		for (var i = 0; i < l; i++) {
	//			InputWeights[i] = random.NextDouble() * l;
	//		}
	//	}
	//}
}