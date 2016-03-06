using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuralNetworks {

	public class Layer {

		public Neuron[] Neurons { get; protected set; }

		public double[] Output { get; set; }

		public Layer(Neuron[] neurons) {
			this.Neurons = neurons;
			this.Output = new double[neurons.Length];
		}

		public virtual double[] Compute(double[] inputs) {

			// compute each neuron's output
			for (int i = 0; i < Neurons.Length; i++) {
				Output[i] = Neurons[i].Compute(inputs);
			}

			return Output;
		}

		public void Scramble(double min = 0, double max = 1) {
			foreach (var n in Neurons) {
				n.Scramble(min, max);
			}
		}
	}
}