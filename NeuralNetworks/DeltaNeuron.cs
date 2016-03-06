using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuralNetworks {
	public class DeltaNeuron : Neuron {
		public DeltaNeuron(int inputs) : base(inputs) {
		}

		protected override double ComputeOutput(double[] inputs) {
			var rtn = 0.0;

			// compute difference between inputs and weights
			for (int i = 0; i < InputWeights.Length; i++) {
				rtn += Math.Abs(InputWeights[i] - inputs[i]);
			}
			return rtn;
		}
	}
}