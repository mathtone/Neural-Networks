using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuralNetworks.Training {
	public class MapTrainer {

		int width;
		int height;
		NeuralNetwork network;

		public double LearningRate { get; set; } = 0.1;
		public double LearningRadius { get; set; } = 7;

		public MapTrainer(int width, int height, NeuralNetwork network) {
			this.width = width;
			this.height = height;
			this.network = network;
		}

		public int GetWinner(double[] output) {

			var min = output[0];
			var minIndex = 0;

			for (int i = 1, n = output.Length; i < n; i++) {
				if (output[i] < min) {
					min = output[i];
					minIndex = i;
				}
			}

			return minIndex;
		}

		public double Run(double[] input) {
			var err = 0.0;
			var learningDiameter2 = 2 * LearningRadius * LearningRadius;
			var winner = GetWinner(network.Compute(input));
			var layer = network.Layers[0];

			if (LearningRadius == 0) {
				var neuron = layer.Neurons[winner];
				// update weight of the winner only
				for (int i = 0, n = neuron.InputWeights.Length; i < n; i++) {
					neuron.InputWeights[i] += (input[i] - neuron.InputWeights[i]) * LearningRate;
				}
			}
			else {
				var x = winner % width;
				var y = winner / height;
				var l = layer.Neurons.Length;

				for (int j = 0; j < l; j++) {

					var dx = (j % width) - x;
					var dy = (j / height) - y;
					var neuron = layer.Neurons[j];
					var factor = Math.Exp(-(double)(dx * dx + dy * dy) / learningDiameter2);

					for (int i = 0, n = neuron.InputWeights.Length; i < n; i++) {
						var e = (input[i] - neuron.InputWeights[i]) * factor;
						err += Math.Abs(e);
						neuron.InputWeights[i] += e * LearningRate;
					}
				}
			}
			return err;
		}

		public double Run(IEnumerable<double[]> input) {
			var err = 0.0;
			foreach (var i in input) {
				err += Run(i);
			}
			return err;
		}
	}
}
