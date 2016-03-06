using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mathtone.MVVM {

	public class Screen<T> : Screen {
		public T Item { get; set; }

		public Screen() { }

		public Screen(T item) {
			this.Item = item;
		}

		protected override void OnClose() {

		}
	}

	public abstract class Screen : ViewModel {

		string title;
		bool isActive;
		bool isOpen;

		public string Title {
			get { return title; }
			set { SetProperty(ref title, value); }
		}
		public bool IsOpen {
			get { return isOpen; }
			set { SetProperty(ref isOpen, value); }
		}

		public bool IsActive {
			get { return isActive; }
			set {
				if (isActive != value) {
					SetProperty(ref isActive, value);
					if (Activated != null) {
						if (isActive) {
							OnActivate();
							if (Activated != null) {
								Activated(this);
							}
						}
						else {
							OnDeactivate();
							if (Deactivated != null) {
								Deactivated(this);
							}
						}
					}
				}
			}
		}

		public DelegateCommand CloseCommand {
			get;
			protected set;
		}

		public DelegateCommand OpenCommand {
			get;
			protected set;
		}

		public Screen() {

			OpenCommand = new DelegateCommand(
				() => {
					OnOpen();
					if (Opened != null) {
						Opened(this);
					}
				},
				() => true
			);

			CloseCommand = new DelegateCommand(
				() => {
					OnClose();
					if (Closed != null && !IsOpen) {
						Closed(this);
					}
				},
				() => true
			);
		}

		protected virtual void OnActivate() {

		}

		protected virtual void OnDeactivate() {

		}

		protected virtual void OnOpen() {
			IsOpen = true;
		}

		protected virtual void OnClose() {
			IsOpen = false;
		}

		public event Action<Screen> Activated;
		public event Action<Screen> Deactivated;
		public event Action<Screen> Opened;
		public event Action<Screen> Closed;
		
	}
}
