using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuralNetworks {

	public abstract class Neuron {

		protected static Random random = new Random();
		//protected static Range<double> randRange = new Range<double>(0.0, 1.0);
		public double[] InputWeights;

		public double Output { get; protected set; }

		public Neuron(int inputs = 1) {
			InputWeights = new double[inputs];
			Scramble();
		}

		public virtual void Scramble(double min = 0, double max = 1) {
			var l = max - min;
			for (var i = 0; i < InputWeights.Length; i++) {
				InputWeights[i] = random.NextDouble() * l + min;
			}
		}

		public double Compute(double[] input) {
			return Output = ComputeOutput(input);
		}

		protected abstract double ComputeOutput(double[] input);
	}
}