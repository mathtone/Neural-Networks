using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuralNetworks {

	public abstract class ActivatorNeuron : Neuron {

		public double Threshold { get; set; }

		public ActivatorNeuron(int inputCount = 1) :
			base(inputCount) {
		}

		protected override double ComputeOutput(double[] input) {

			var sum = 0.0;
			var l = this.InputWeights.Length;

			//// check for corrent input vector
			//if (input.Length != l)
			//	throw new ArgumentException("Input length does not equal length of input weights");

			// compute weighted sum of inputs
			for (var i = 0; i < l; i++) {
				sum += InputWeights[i] * input[i];
			}
			sum += Threshold;

			return Activate(sum);
		}

		protected abstract double Activate(double input);
	}

	public class SigmoidActivatorNeuron : ActivatorNeuron {

		public double Alpha { get; set; } = 2;

		public SigmoidActivatorNeuron(int inputCount = 1) :
			base(inputCount) {
		}

		protected override double Activate(double input) {
			return (1 / (Math.Exp(-Alpha * input) + 1));
		}
	}
}