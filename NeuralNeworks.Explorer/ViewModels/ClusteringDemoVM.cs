using Mathtone.MVVM;
using NeuralNetworks;
using NeuralNetworks.Training;
using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace NeuralNeworks.Explorer.ViewModels {

	public class ClusteringDemoVM : Screen {

		NeuralNetwork network;
		object locker = new object();
		double learningRate = 0.1;
		int currentIteration;
		double iterations = 1000;
		int clusterRadius = 7;
		int mapWidth = 100;
		bool readyToTrain = false;
		bool training = false;
		string status;
		WriteableBitmap bitMap;
		bool running;
		bool showRed = true;
		bool showGreen = true;
		bool showBlue = true;
		bool showgrayScale = false;

		public string Status {
			get { return status; }
			set { SetProperty(ref status, value); }
		}

		public WriteableBitmap BitMap {
			get { return bitMap; }
			set { SetProperty(ref bitMap, value); }
		}

		public int MapWidth{
			get { return mapWidth; }
			set { SetProperty(ref mapWidth, value); }
		}

		public double Iterations {
			get { return iterations; }
			set { SetProperty(ref iterations, value); }
		}

		public double LearningRate {
			get { return learningRate; }
			set { SetProperty(ref learningRate, value); }
		}

		public int ClusterRadius {
			get { return clusterRadius; }
			set { SetProperty(ref clusterRadius, value); }
		}

		public int CurrentIteration {
			get { return currentIteration; }
			set { SetProperty(ref currentIteration, value); }
		}

		public bool ReadyToTrain {
			get { return readyToTrain; }
			set { SetProperty(ref readyToTrain, value); }
		}

		public bool Training {
			get { return training; }
			set { SetProperty(ref training, value);}
		}

		public bool ShowRed {
			get { return showRed; }
			set {
				SetProperty(ref showRed, value);
				UpdateMap();
			}
		}

		public bool ShowGreen {
			get {return showGreen;}
			set {
				SetProperty(ref showGreen, value);
				UpdateMap();
			}
		}

		public bool ShowBlue {
			get { return showBlue; }
			set { SetProperty(ref showBlue, value);
				UpdateMap();
			}
		}

		public bool ShowGrayscale{
			get { return showgrayScale; }
			set {
				SetProperty(ref showgrayScale, value);
				UpdateMap();
			}
		}

		public DelegateCommand TrainCommand { get; protected set; }
		public DelegateCommand ResetCommand { get; protected set; }
		public DelegateCommand StopCommand { get; protected set; }
		
		public ClusteringDemoVM() {
			
			TrainCommand = new DelegateCommand(TrainNetwork);
			ResetCommand = new DelegateCommand(Reset);
			StopCommand = new DelegateCommand(() => { running = false; });
		}

		void TrainNetwork() {
			Task.Factory.StartNew(() => {
				lock (locker) {
					ReadyToTrain = false;
					Training = true;
					Status = "Training";
					var i = 0;
					var rand = new Random();
					var width = (int)Math.Sqrt(network.Layers[0].Neurons.Length);
					var learning = new MapTrainer(width, width, network);
					var input = new double[3];
					var fixedLearningRate = learningRate / 10.0;
					var driftingLearningRate = fixedLearningRate * 9.0;
					var maxIterations = Iterations + currentIteration;
					
					running = true;

					while (CurrentIteration < maxIterations && running) {

						learning.LearningRate = driftingLearningRate * (iterations - i) / iterations + this.learningRate;
						learning.LearningRadius = (double)ClusterRadius * (iterations - i) / iterations;

						input[0] = rand.Next(256);
						input[1] = rand.Next(256);
						input[2] = rand.Next(256);

						learning.Run(input);

						if ((CurrentIteration % 10) == 0) {
							bitMap.Dispatcher.Invoke(UpdateMap);
						}
						CurrentIteration++;
						i++;
					}
					bitMap.Dispatcher.Invoke(UpdateMap);
					Status = "Ready";
					Training = false;
					ReadyToTrain = true;
				}
			});
		}

		void Reset() {
			Task.Factory.StartNew(Initialize);
		}

		void UpdateMap() {
			var rand = new Random();
			bitMap.Lock();
			unsafe
			{
				byte* pbuff = (byte*)bitMap.BackBuffer.ToPointer();
				var bpp = bitMap.Format.BitsPerPixel / 8;
				var h = bitMap.Height;
				var w = bitMap.Width;
				var s = bitMap.BackBufferStride;

				var neurons = network.Layers[0].Neurons;
				var i = 0;
				for (var y = 0; y < h; y++) {
					for (var x = 0; x < w; x++, i++) {
						var loc = y * s + x * bpp;
						var weights = neurons[i].InputWeights;
						var r = ShowRed ? weights[0] : 0;
						var g = ShowGreen ? weights[1] : 0;
						var b = ShowBlue ? weights[2] : 0;
						if (showgrayScale) {
							var f = 1d/(Convert.ToInt32(showRed) + Convert.ToInt32(showGreen) + Convert.ToInt32(showBlue));
							var gray = (byte)(f * r + f * g + f * b);
							pbuff[loc] = gray;
							pbuff[loc + 1] = gray;
							pbuff[loc + 2] = gray;
						}
						else {
							pbuff[loc] = (byte)r;
							pbuff[loc + 1] = (byte)g;
							pbuff[loc + 2] = (byte)b;
						}
					}
				}
			}

			bitMap.AddDirtyRect(new Int32Rect(0, 0, (int)bitMap.Width, (int)bitMap.Height));
			bitMap.Unlock();
		}

		void Initialize() {
			lock (locker) {
				Status = "Initializing";
				CurrentIteration = 0;
				ReadyToTrain = false;
				network = new NeuralNetwork();
				var l1 = new Layer(new DeltaNeuron[MapWidth * MapWidth]);

				for (var i = 0; i < l1.Neurons.Length; i++) {
					l1.Neurons[i] = new DeltaNeuron(3);
				}
				l1.Scramble(0, 255);

				network.Layers.Add(l1);
				var width = (int)Math.Sqrt(network.Layers[0].Neurons.Length);
				Application.Current.Dispatcher.Invoke(() => {
					BitMap = new WriteableBitmap(width, width, 96, 96, PixelFormats.Rgb24, null);
					UpdateMap();
				});
				Status = "Ready";
				ReadyToTrain = true;
			}
		}

		protected override void OnOpen() {
			base.OnOpen();
			Task.Factory.StartNew(Initialize);
		}

		protected override void OnClose() {
			base.OnClose();
		}
	}
}